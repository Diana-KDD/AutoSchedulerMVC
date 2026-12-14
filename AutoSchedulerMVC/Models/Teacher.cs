using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        [Required,MaxLength(50)]
        public string FirstName { get; set; } = null!;
        [Required, MaxLength(50)]
        public string LastName { get; set; } = null!;
        [MaxLength(50)]
        public string MiddleName { get; set; } = null!;
        public int NumberMinLessonsWeek { get; set; }
        public int NumberMaxLessonsWeek { get; set; }

        public ICollection<TeacherSubject> TeacherSubjects = new List<TeacherSubject>();
        public ICollection<ScheduleEntry> ScheduleEntries { get; set; } = new List<ScheduleEntry>();
    }
}
