using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.Services.Generation.Genes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AutoSchedulerMVC.Services.Generation
{
    public class FitnessCalculatorGroupsOfTeachers
    {
        private GenerationData _data;
        public FitnessCalculatorGroupsOfTeachers(GenerationData data)
        {
            _data = data;
        }

        public int CalculateFitness(List<GeneDistributionOfTeachers> individual)
        {
            int score = 1000;
            int s1 = CheckSubjectHasTeacher(individual);
            int s2 = CheckTeacherConductsHisSubject(individual);
            int s3 = CheckComplianceWithTheMinimumLoad(individual);
            int s4 = CheckComplianceWithTheMaxLoad(individual);
            int s5 = CheckLoadBetweenTeachers(individual);
            int s6 = CheckTwoSemesterManagement(individual);

            //Console.WriteLine($"subjecthasteacher: {s1} (×100000 = {s1 * 100000})");
            //Console.WriteLine($"teacherconductshissubject: {s2} (×50000 = {s2 * 50000})");
            //Console.WriteLine($"minload: {s3} (×200 = {s3 * 200})");
            //Console.WriteLine($"maxload: {s4} (×300 = {s4 * 300})");
            //Console.WriteLine($"loadbetweenteachers: {s5} (×200 = {s5 * 200})");
            //Console.WriteLine($"twosemestermanagement: {s6} (×500 = {s6 * 500})");

            score -= s1 * 100000;
            score -= s2 * 50000;
            score -= s3 * 200;
            score -= s4 * 300;
            score -= s5 * 200;
            score -= s6 * 500;
            return score;
        }

        // Проверка "Каждый предмет в учебном плане ДОЛЖЕН иметь преподавателя"
        private int CheckSubjectHasTeacher(List<GeneDistributionOfTeachers> individual)
        {
            int conflicts = 0;
            for (int i = 0; i < individual.Count; i++)
            {
                //Преподаватель с ид 0 - "НЕ_НАЙДЕНО"
                if (individual[i].TeacherId == 0)
                {
                    conflicts++;
                }
            }
            return conflicts;
        }
        // Проверка "Преподаватель должен вести ТОЛЬКО предметы из своих"
        private int CheckTeacherConductsHisSubject(List<GeneDistributionOfTeachers> individual)
        {
            int conflicts = 0;
            foreach (var gene in individual)
            {
                List<int> listSubjectTeacher = _data.TeacherSubjects
                                                   .Where(ts => ts.TeacherId == gene.TeacherId)
                                                   .Select(ts => ts.SubjectId).ToList();
                if (!listSubjectTeacher.Contains(gene.SubjectId)) conflicts++;
            }
            return conflicts;
        }

        // Проверка "Соблюдение МИНИМАЛЬНОЙ гарантированной нагрузки"
        private int CheckComplianceWithTheMinimumLoad(List<GeneDistributionOfTeachers> individual)
        {
            int conflicts = 0;

            Dictionary<(int teacherId, int semester, int part), int> busyHourTeachers = GetBusyHourTeachers(individual);

            foreach (var teacher in busyHourTeachers)
            {
                var minHourWeek = _data.Teachers.FirstOrDefault(t => t.Id == teacher.Key.teacherId).HoursAkademMinInWeek;
                if (minHourWeek > teacher.Value) conflicts += minHourWeek - teacher.Value;
            }

            return conflicts;
        }

        // Проверка "Соблюдение МАКСИМАЛЬНОЙ нагрузки"
        private int CheckComplianceWithTheMaxLoad(List<GeneDistributionOfTeachers> individual)
        {
            int conflicts = 0;

            Dictionary<(int teacherId, int semester, int part), int> busyHourTeachers = GetBusyHourTeachers(individual);

            foreach (var teacher in busyHourTeachers)
            {
                var maxHourWeek = _data.Teachers.FirstOrDefault(t => t.Id == teacher.Key.teacherId).HoursAkademMaxInWeek;
                if (maxHourWeek < teacher.Value) conflicts += teacher.Value - maxHourWeek;
            }

            return conflicts;
        }

        //Возвращает всю нагрузку преподавателя
        private Dictionary<(int teacherId, int semester, int part), int> GetBusyHourTeachers(List<GeneDistributionOfTeachers> individual)
        {
            Dictionary<(int teacherId, int semester, int part), int> busyHourTeachers = new();

            foreach (var gene in individual)
            {
                var key = (gene.TeacherId, gene.HalfYear, gene.Part);

                if (busyHourTeachers.ContainsKey(key))
                {
                    busyHourTeachers[key] += gene.HoursAkademPerWeek;
                }
                else
                {
                    busyHourTeachers[key] = gene.HoursAkademPerWeek;
                }
            }
            return busyHourTeachers;
        }

        // Проверка загруженности между преподавателями
        private int CheckLoadBetweenTeachers(List<GeneDistributionOfTeachers> individual)
        {
            int conflicts = 0;

            //Проверенные предметы по семестрам и частям, чтобы не повторяться
            List<(int subjectId, int semester, int part)> listExaminedItems = new();

            foreach (var gene in individual)
            {
                var teacherId = gene.TeacherId;
                var currentSemester = gene.HalfYear;
                var currentPart = gene.Part;

                //Выбираем все ид предметов, что ведет текущий преподаватель
                var listSubjectId = individual.Where(i => i.TeacherId == teacherId
                                                        && i.HalfYear == currentSemester
                                                        && i.Part == currentPart)
                                              .Select(i => i.SubjectId).Distinct().ToList();
                //Идем по каждому предмету
                foreach (var subjectId in listSubjectId)
                {
                    var value = (subjectId, currentSemester, currentPart);

                    //Если его еще не рассматривали
                    if (!listExaminedItems.Contains(value))
                    {
                        //Выбрали всех преподавателей, которые ведут текущий предмет в текущем семестре и части
                        var listTeacherId = individual.Where(i => i.SubjectId == value.subjectId
                                                                && i.HalfYear == value.currentSemester
                                                                && i.Part == currentPart)
                                                      .Select(i => i.TeacherId).Distinct().ToList();
                        //Собираем информацию о каждом преподавателе
                        List<(int teacherId, int countHour, List<int> countSubject)> infoTeachers = new();
                        foreach (var tId in listTeacherId)
                        {
                            //Выбираем все гены со всеми предметами, что ведет текущий преподаватель в текущем семестре и части
                            var listGeneTeacher = individual.Where(i => i.TeacherId == tId
                                                                    && i.HalfYear == currentSemester
                                                                    && i.Part == currentPart).ToList();

                            int countHour = 0;
                            List<int> countSubject = new();
                            //Считаем все рабочие часы преподавателя
                            foreach (var geneTeacher in listGeneTeacher)
                            {
                                countHour += geneTeacher.HoursAkademPerWeek;
                                if (!countSubject.Contains(geneTeacher.SubjectId))
                                {
                                    countSubject.Add(geneTeacher.SubjectId);
                                }
                            }

                            var valueTecher = (tId, countHour, countSubject);
                            infoTeachers.Add(valueTecher);
                        }
                        //Средняя нагрузка
                        var averageLoad = (infoTeachers.Select(it => it.countHour).ToList().Sum() * 1.0f) / infoTeachers.Count;

                        foreach (var infoTecher in infoTeachers)
                        {
                            int loadTeacher = (int)(((infoTecher.countHour - averageLoad) / averageLoad) * 100);

                            //Если преподаватель ведет более 3 предметов, то за каждый доп предмет накидываем 10% загруженности
                            if (infoTecher.countSubject.Count > 3)
                            {
                                loadTeacher += 10 * (infoTecher.countSubject.Count - 3);
                            }

                            if (loadTeacher >= 25)
                                conflicts++; //Если перегружен на или более 25% - конфликт
                            if (loadTeacher <= -25)
                                conflicts++; //Если недогружен на или более 25% - конфликт
                        }
                        listExaminedItems.Add(value);

                    }
                }
            }

            return conflicts;
        }

        // Проверка на двухсеместровое (и на двух частях семестра) преподавание группе
        private int CheckTwoSemesterManagement(List<GeneDistributionOfTeachers> individual)
        {
            int conflicts = 0;

            // Группируем назначения по группе и предмету
            var grouped = individual
                .GroupBy(a => new { a.GroupId, a.SubjectId });

            foreach (var g in grouped)
            {
                // Смотрим, в каких семестрах предмет есть у этой группы
                var halfYears = g.Select(a => a.HalfYear).Distinct().ToList();

                // Предмет "годовой", если встречается и в 1-м, и во 2-м семестре
                if (halfYears.Contains(1) && halfYears.Contains(2))
                {
                    // Проверяем, что преподаватель один на все части (и семестры)
                    var teachers = g.Select(a => a.TeacherId).Distinct().ToList();

                    if (teachers.Count > 1)
                    {
                        conflicts++;
                    }
                }
            }

            return conflicts;
        }


    }
}
