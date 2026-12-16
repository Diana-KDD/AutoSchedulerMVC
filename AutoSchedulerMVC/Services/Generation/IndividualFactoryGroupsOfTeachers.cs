using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.Services.Generation.Genes;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AutoSchedulerMVC.Services.Generation
{
    public class IndividualFactoryGroupsOfTeachers
    {
        private GenerationData _data;
        private Random random = new Random();
        private int populationCount = 100;
        //Список(словарь) текущих накопленных часов преподавателей при создании особи <(ид преподавателя, семестр, часть семестра), накопленные часы>
        private Dictionary<(int teacherId, int semester, int part), int>? accumulatedHoursDictionary;

        public IndividualFactoryGroupsOfTeachers(GenerationData data)
        {
            _data = data;
        }

        public List<List<GeneDistributionOfTeachers>> CreatePopulation()
        {
            List<List<GeneDistributionOfTeachers>> population = new();

            for (int i = 0; i < populationCount; i++)
            {
                population.Add(CreateIndividual());
            }
            return population;
        }

        //Создает особь
        private List<GeneDistributionOfTeachers> CreateIndividual()
        {
            var parts = new (int HalfYear, int Part)[]
            {
                (1, 1), (1, 2), (2, 1), (2, 2)
            };

            //Список генов
            List<GeneDistributionOfTeachers> individual = new();
            accumulatedHoursDictionary = new();

            //Формируем "заглушки" для предметов [?, Id-Группы, Id-Предмета, Семестр, Часть семестра, Часы в неделю ]
            foreach (var group in _data.Groups)
            {
                for (int halfYear = 1; halfYear <= 2; halfYear++)
                {
                    for (int part = 1; part <= 2; part++)
                    {
                        var listCurriculumForTheGroup = _data.Curriculums
                            .Where(c => c.CourseId == group.CourseId
                                     && c.SpecialtyId == group.SpecialtyId
                                     && c.HalfYear == halfYear
                                     && c.Part == part)
                            .ToList();

                        foreach (var curriculum in listCurriculumForTheGroup)
                        {
                            // Находим индекс текущей части в последовательности
                            int startIndex = Array.FindIndex(parts, p => p.HalfYear == halfYear && p.Part == part);

                            int accumulated = 0;
                            int idx = startIndex;

                            while (accumulated < curriculum.Subject.TotalHours && idx < parts.Length)
                            {
                                var (hy, pt) = parts[idx];

                                individual.Add(new GeneDistributionOfTeachers()
                                {
                                    GroupId = group.Id,
                                    SubjectId = curriculum.SubjectId,
                                    HoursAkademPerWeek = curriculum.HoursAkademPerWeek,
                                    HalfYear = hy,
                                    Part = pt
                                });

                                accumulated += curriculum.HoursAkademPerWeek * 8;
                                idx++;
                            }

                            if (accumulated < curriculum.Subject.TotalHours)
                            {
                                Console.WriteLine($"Нужен перенос на следующий курс: {curriculum.Subject.Name} " +
                                                  $"{curriculum.Subject.TotalHours} ч, набрано {accumulated} ч");
                            }
                        }
                    }
                }
            }
            //Расставляем преподавателей и теперь имеем вид: [Id-Преподавателя, Id-Группы, Id-Предмета, Семестр, Часть семестра, Часы в неделю ]
            foreach (var gene in individual)
            {
                gene.TeacherId = GetRandomTeacher(gene.SubjectId, gene.HalfYear, gene.Part, gene.HoursAkademPerWeek);
            }

            return individual;
        }

        //Возвращает рандомного преподавателя
        private int GetRandomTeacher(int subjectId, int halfYear, int part, int hoursAkademPerWeek)
        {
            List<int> listTeacher = _data.TeacherSubjects
                                    .Where(ts => ts.SubjectId == subjectId)
                                    .Select(ts => ts.TeacherId).ToList();
            if (listTeacher.Count > 0)
            {
                int attempts = 0;
                while (attempts < 50)
                {
                    //Выбираем рандомно
                    int selectedTeacherId = listTeacher[random.Next(listTeacher.Count)];
                    int teacherMaxHours = _data.Teachers.FirstOrDefault(t => t.Id == selectedTeacherId).HoursAkademMaxInWeek;

                    //Если у нас нет записи и часы предмета не превышают часов преподавателя
                    if (!accumulatedHoursDictionary.ContainsKey((selectedTeacherId, halfYear, part)) &&
                        hoursAkademPerWeek <= teacherMaxHours)
                    {
                        accumulatedHoursDictionary[(selectedTeacherId, halfYear, part)] = hoursAkademPerWeek;
                        return selectedTeacherId;
                    }
                    else
                    {
                        //Если накопленные часы преподавателя + часы предмета, который мы хотим ему дать не превышают
                        //его рабочие часы, тогда выбираем его
                        if (accumulatedHoursDictionary.ContainsKey((selectedTeacherId, halfYear, part))
                            && accumulatedHoursDictionary[(selectedTeacherId, halfYear, part)] + hoursAkademPerWeek
                            <= teacherMaxHours)
                        {
                            accumulatedHoursDictionary[(selectedTeacherId, halfYear, part)] += hoursAkademPerWeek;
                            return selectedTeacherId;
                        }
                        //Если предыдущий преподаватель оказался загруженным, то проверяем всех выбранных преподавателей
                        //по дисциплине, если все загружены, то отдаем предмет текущему
                        listTeacher = GetAvailableTeachers(listTeacher, halfYear, part, hoursAkademPerWeek);
                        if (listTeacher.Count == 0)
                        {
                            accumulatedHoursDictionary[(selectedTeacherId, halfYear, part)] += hoursAkademPerWeek;
                            return selectedTeacherId;
                        }
                    }
                    attempts++;
                }
                return (listTeacher.Count > 0) ? listTeacher[0] : 0;
            }
            else
                return 0;
        }

        //Возвращает преподавателей со свободными часами и при этом, у которго есть возможность вести текущий предмет по часам
        private List<int> GetAvailableTeachers(List<int> listTeacher, int halfYear, int part, int hoursAkademPerWeek)
        {

            List<int> NewListTeacher = new();
            foreach (int teacherId in listTeacher)
            {
                if (accumulatedHoursDictionary.ContainsKey((teacherId, halfYear, part)))
                {
                    if (accumulatedHoursDictionary[(teacherId, halfYear, part)] + hoursAkademPerWeek
                        <= _data.Teachers.FirstOrDefault(t => t.Id == teacherId).HoursAkademMaxInWeek)
                        NewListTeacher.Add(teacherId);
                }
                else
                {
                    if (hoursAkademPerWeek <= _data.Teachers.FirstOrDefault(t => t.Id == teacherId)
                                            .HoursAkademMaxInWeek)
                        NewListTeacher.Add(teacherId);
                }
            }
            return NewListTeacher;
        }
    }
}
