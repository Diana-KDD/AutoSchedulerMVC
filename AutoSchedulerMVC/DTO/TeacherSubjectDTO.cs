using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class TeacherSubjectDTO
    {
        [Required]
        public int TeacherId { get; set; }
        [Required]
        public int SubjectId { get; set; }
    }
}
