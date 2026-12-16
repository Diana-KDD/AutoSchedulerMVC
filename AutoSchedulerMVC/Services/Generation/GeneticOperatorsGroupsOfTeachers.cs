using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.Services.Generation.Genes;
using System;
using System.Linq;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AutoSchedulerMVC.Services.Generation
{
    public class GeneticOperatorsGroupsOfTeachers
    {
        private Random random = new Random();
        GenerationData _data;
        public GeneticOperatorsGroupsOfTeachers(GenerationData data)
        {
            _data = data;
        }
        public List<List<GeneDistributionOfTeachers>> ChooseAnElite(List<int> fitnessScore, List<List<GeneDistributionOfTeachers>> population, 
            int percentElite = 5)
        {
            List<List<GeneDistributionOfTeachers>> results = new();
            //Вычисляем x% популяции для элитизма
            var percentBest = (population.Count / 100.0f) * percentElite;
            List<List<GeneDistributionOfTeachers>> currentPopulation = new(population);
            List<int> currentFitnessScores = new(fitnessScore);

            //Переносим в список родителей элиту
            for (var i = 0; i < (int)percentBest; i++)
            {
                var indexBestIndividual = currentFitnessScores.IndexOf(currentFitnessScores.Max());
                results.Add(currentPopulation[indexBestIndividual]);
                currentPopulation.RemoveAt(indexBestIndividual);
                currentFitnessScores.RemoveAt(indexBestIndividual);

            }
            return results;
        }

        public List<List<GeneDistributionOfTeachers>> Selection(List<int> fitnessScore, List<List<GeneDistributionOfTeachers>> population,
            int percentElite = 5)
        {
            List<List<GeneDistributionOfTeachers>> parents = new();
            List<List<GeneDistributionOfTeachers>> currentPopulation = new(population);
            List<int> currentFitnessScores = new(fitnessScore);

            var numberParents = currentPopulation.Count - (population.Count / 100.0f) * percentElite;
            int sizeTour = 4;

            //Для остальных запускаем турниры
            for (int x = 0; x < numberParents; x++)
            {
                List<List<GeneDistributionOfTeachers>> tournamentParticipants = new();
                List<int> fitnessScoresParticipants = new();
                for (int i = 0; i < sizeTour; i++)
                {
                    var num = random.Next(0, currentPopulation.Count);
                    tournamentParticipants.Add(currentPopulation[num]);
                    fitnessScoresParticipants.Add(currentFitnessScores[num]);
                }

                int indexWinner = 0;
                int maxScore = fitnessScoresParticipants[0];
                for (int indxScore = 0; indxScore < fitnessScoresParticipants.Count; indxScore++)
                {
                    if (fitnessScoresParticipants[indxScore] > maxScore)
                    {
                        maxScore = fitnessScoresParticipants[indxScore];
                        indexWinner = indxScore;
                    }
                }

                parents.Add(tournamentParticipants[indexWinner]);
            }
            return parents;
        }

        public List<List<GeneDistributionOfTeachers>> Crossover(List<List<GeneDistributionOfTeachers>> parents, double crossoverRate = 0.7)
        {
            List<List<GeneDistributionOfTeachers>> children = new();

            for (int i = 0; i + 1 < parents.Count; i += 2)
            {
                var parent1 = parents[i];
                var parent2 = parents[i + 1];

                if (random.NextDouble() < crossoverRate)
                {
                    // Точка скрещивания — по количеству генов (у родителей одинаковое количество)
                    int point = random.Next(1, parent1.Count);

                    var child1 = new List<GeneDistributionOfTeachers>();
                    var child2 = new List<GeneDistributionOfTeachers>();

                    // Ребёнок 1: первые point генов от parent1, остальные от parent2
                    for (int g = 0; g < parent1.Count; g++)
                    {
                        child1.Add(g < point ? CloneGene(parent1[g]) : CloneGene(parent2[g]));
                    }

                    // Ребёнок 2: первые point генов от parent2, остальные от parent1
                    for (int g = 0; g < parent1.Count; g++)
                    {
                        child2.Add(g < point ? CloneGene(parent2[g]) : CloneGene(parent1[g]));
                    }

                    children.Add(child1);
                    children.Add(child2);
                }
                else
                {
                    // Без скрещивания — просто копируем родителей
                    children.Add(parent1.Select(CloneGene).ToList());
                    children.Add(parent2.Select(CloneGene).ToList());
                }
            }

            // Если родителей нечётное количество — последний просто копируется
            if (parents.Count % 2 == 1)
            {
                children.Add(parents[^1].Select(CloneGene).ToList());
            }

            return children;
        }

        private GeneDistributionOfTeachers CloneGene(GeneDistributionOfTeachers g)
        {
            return new GeneDistributionOfTeachers
            {
                TeacherId = g.TeacherId,
                GroupId = g.GroupId,
                SubjectId = g.SubjectId,
                HalfYear = g.HalfYear,
                Part = g.Part,
                HoursAkademPerWeek = g.HoursAkademPerWeek
            };
        }

        public List<List<GeneDistributionOfTeachers>> Mutation(List<List<GeneDistributionOfTeachers>> population,
        double percentMutation = 0.1)
        {
            List<List<GeneDistributionOfTeachers>> result = new();

            foreach (var individual in population)
            {
                var mutated = individual.Select(g => new GeneDistributionOfTeachers
                {
                    GroupId = g.GroupId,
                    SubjectId = g.SubjectId,
                    TeacherId = g.TeacherId,
                    HoursAkademPerWeek = g.HoursAkademPerWeek,
                    HalfYear = g.HalfYear,
                    Part = g.Part
                }).ToList();

                // Мутируем каждый ген с вероятностью percentMutation
                foreach (var gene in mutated)
                {
                    if (random.NextDouble() < percentMutation)
                    {
                        // Находим всех преподавателей, которые могут вести этот предмет
                        var possibleTeachers = _data.TeacherSubjects
                            .Where(ts => ts.SubjectId == gene.SubjectId)
                            .Select(ts => ts.TeacherId)
                            .ToList();

                        if (possibleTeachers.Count > 0)
                        {
                            // Выбираем случайного, отличного от текущего (если возможно)
                            var candidates = possibleTeachers.Where(t => t != gene.TeacherId).ToList();
                            if (candidates.Count > 0)
                            {
                                gene.TeacherId = candidates[random.Next(candidates.Count)];
                            }
                        }
                    }
                }

                result.Add(mutated);
            }

            return result;
        }

    }
}
