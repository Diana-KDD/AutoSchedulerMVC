namespace AutoSchedulerMVC.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int TotalHours { get; set; }
        public int PreviousSubjectId { get; set; }

        public ICollection<Curriculum> Curriculums = new List<Curriculum>();
        public ICollection<TeacherSubject> TeacherSubjects = new List<TeacherSubject>();
    }
}
