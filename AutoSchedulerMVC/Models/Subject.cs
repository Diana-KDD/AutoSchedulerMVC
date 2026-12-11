namespace AutoSchedulerMVC.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int TotalHours { get; set; }
        public int? PreviousSubjectId { get; set; }

        public Subject? PreviousSubject { get; set; }
        public ICollection<Subject> Subjects = new List<Subject>();
        public ICollection<Curriculum> Curriculums = new List<Curriculum>();
        public ICollection<TeacherSubject> TeacherSubjects = new List<TeacherSubject>();
        public ICollection<SubjectEquipments> SubjectEquipments = new List<SubjectEquipments>();
        public ICollection<ScheduleEntry> ScheduleEntries { get; set; } = new List<ScheduleEntry>();
    }
}
