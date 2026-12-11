namespace AutoSchedulerMVC.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string MiddleName { get; set; } = null!;
        public int NumberMinLessonsWeek { get; set; }
        public int NumberMaxLessonsWeek { get; set; }

        public ICollection<TeacherSubject> TeacherSubjects = new List<TeacherSubject>();
        public ICollection<ScheduleEntry> ScheduleEntries { get; set; } = new List<ScheduleEntry>();
    }
}
