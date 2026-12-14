using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class GroupDTO
    {
        public int Id { get; set; }
        [Required]
        public int CourseId { get; set; }
        [Required]
        public int SpecialtyId { get; set; }
        [Required, MaxLength(20)]
        public string Name { get; set; } = null!;
        [Required]
        public int StudentNumber { get; set; }
    }
}
