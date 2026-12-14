using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class SubjectDTO
    {
        public int Id { get; set; }
        [Required, MaxLength(255)]
        public string Name { get; set; } = null!;
        [Required]
        public int TotalHours { get; set; }
        public int? PreviousSubjectId { get; set; }
    }
}
