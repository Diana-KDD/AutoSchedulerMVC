using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.DTO;
using AutoSchedulerMVC.Services.Generation;
using AutoSchedulerMVC.Services.Generation.Genes;
using System.Collections.Generic;

namespace AutoSchedulerMVC.Services
{
    public class GenerationService : IGenerationService
    {
        private readonly TaskStateStore _stateStore;
        private readonly IDataLoader _dataLoader;
        private readonly GenerationCancellationStore _cancellationStore;
        private GenerationData data;

        private int generationCount = 1000;
        private int percentElite = 5;
        private int numberOptions = 10;
        private List<(List<GeneDistributionOfTeachers> individual, int fitness, string soob)> BestGenerations = new();

        public GenerationService(TaskStateStore stateStore, IDataLoader dataLoader, GenerationCancellationStore cancellationStore)
        {
            _stateStore = stateStore;
            _dataLoader = dataLoader;
            _cancellationStore = cancellationStore;
        }

        public async Task RunAsync(Guid taskId, CancellationToken ct)
        {
            // Статус: Running
            _stateStore.SetRunning(taskId);
            //Регистрация токена. чтобы была возможность отменить генерацию
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            _cancellationStore.Register(taskId, cts);

            try
            {
                data = await _dataLoader.LoadAsync(ct);
                if (!_dataLoader.TablesNoEmpty(data))
                {
                    _stateStore.SetFailed(taskId, "Есть пустые таблицы. Не хватает данных для генерации");
                    return;
                }
                FitnessCalculatorGroupsOfTeachers fitnessCalculator = new(data);
                GeneticOperatorsGroupsOfTeachers geneticOperators = new(data);
                IndividualFactoryGroupsOfTeachers individualFactory = new(data);


                int progress = 0;
                int stepProgress = 100 / numberOptions;
                for(int x = 0; x< numberOptions; x++)
                {
                    // проверка отмены между запусками
                    cts.Token.ThrowIfCancellationRequested();

                    // Инициализация популяции
                    List<List<GeneDistributionOfTeachers>> population = individualFactory.CreatePopulation();
                    List<GeneDistributionOfTeachers> bestIndividual = new();
                    int bestFitnessIndividual = 0;
                    for (int generation = 0; generation < generationCount; generation++)
                    {
                        //Подсчет очков каждой особи в популяции
                        List<int> fitnessScore = population.Select(fitnessCalculator.CalculateFitness).ToList();

                        int bestFitness = fitnessScore[0];
                        int ind = 0;
                        for (int i = 0; i < fitnessScore.Count; i++)
                        {
                            if (fitnessScore[i] > bestFitness)
                            {
                                bestFitness = fitnessScore[i];
                                ind = i;
                            }
                        }
                        if(generation == generationCount - 1)
                        {
                            bestIndividual = population[ind];
                            bestFitnessIndividual = bestFitness;
                        }

                        //Console.WriteLine($"Поколение #{generation + 1}: total={bestFitness}");

                        // Отбор элиты
                        var elite = geneticOperators.ChooseAnElite(fitnessScore, population, percentElite);

                        // Отбор
                        var parents = geneticOperators.Selection(fitnessScore, population, percentElite);

                        // Скрещивание
                        var children = geneticOperators.Crossover(parents);

                        //Мутируем
                        var resultMutation = geneticOperators.Mutation(children);

                        // Заменяем старое поколение новым
                        resultMutation.AddRange(elite);
                        population = resultMutation;
                    }
                    BestGenerations.Add((bestIndividual, bestFitnessIndividual, $"Генерация {x + 1}"));
                    progress += stepProgress;
                    _stateStore.SetProgress(taskId, progress);
                }

                
                int f = BestGenerations[0].fitness;
                int indB = 0;
                for (int i = 0; i < BestGenerations.Count; i++)
                {
                    var v = BestGenerations[i];
                    Console.WriteLine($"{v.soob} {v.fitness}");
                    if(v.fitness > f)
                    {
                        f = v.fitness;
                        indB = i;
                    }
                }
                var bestGeneration = new { data = TransformationInDTO(BestGenerations[indB].individual), fitness = f };

                // Результат (пока заглушка)
                var result = new { message = $"Генерация завершена", result = bestGeneration, timestamp = DateTime.UtcNow };

                _stateStore.SetCompleted(taskId, result);
            }
            catch (OperationCanceledException)
            {
                _stateStore.SetCancelled(taskId);
            }
            catch (Exception ex)
            {
                _stateStore.SetFailed(taskId, ex.Message);
            }
            finally
            {
                _cancellationStore.Remove(taskId);
            }
        }
    
    
        private List<DistributionOfTeachersDTO> TransformationInDTO(List<GeneDistributionOfTeachers> individual)
        {
            return individual
            .OrderBy(i => data.Teachers.FirstOrDefault(t => t.Id == i.TeacherId)?.LastName ?? "")
            .ThenBy(i => data.Teachers.FirstOrDefault(t => t.Id == i.TeacherId)?.FirstName ?? "")
            .ThenBy(i => data.Subjects.FirstOrDefault(s => s.Id == i.SubjectId)?.Name ?? "")
            .ThenBy(i => data.Groups.FirstOrDefault(g => g.Id == i.GroupId)?.Name ?? "")
            .ThenBy(i => i.HalfYear)
            .ThenBy(i => i.Part)
            .Select(i => new DistributionOfTeachersDTO()
            {
                Teacher = new DistributionTeacher()
                {
                    Id = i.TeacherId,
                    LastName = data.Teachers.FirstOrDefault(t => t.Id == i.TeacherId).LastName,
                    FirstName = data.Teachers.FirstOrDefault(t => t.Id == i.TeacherId).FirstName,
                    MiddleName = data.Teachers.FirstOrDefault(t => t.Id == i.TeacherId).MiddleName,
                },
                Subject = new()
                {
                    Id = i.SubjectId,
                    Name = data.Subjects.FirstOrDefault(s => s.Id == i.SubjectId).Name
                },
                Group = new()
                {
                    Id = i.GroupId,
                    Name = data.Groups.FirstOrDefault(g => g.Id == i.GroupId).Name
                },
                HalfYear = i.HalfYear,
                Part = i.Part
            })
            .ToList();
        }
    }
}
