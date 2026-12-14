using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class TeacherGetDTO
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string FirstName { get; set; } = null!;
        [Required, MaxLength(50)]
        public string LastName { get; set; } = null!;
        [MaxLength(50)]
        public string MiddleName { get; set; } = null!;
        public int NumberMinLessonsWeek { get; set; }
        public int NumberMaxLessonsWeek { get; set; }
        public List<SubjectDTO> subjects { get; set; } = new List<SubjectDTO>();
    }
}
