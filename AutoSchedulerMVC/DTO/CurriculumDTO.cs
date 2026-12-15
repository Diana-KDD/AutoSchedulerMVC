using AutoSchedulerMVC.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class CurriculumDTO
    {
        public int Id { get; set; }
        [Required]
        public int CourseId { get; set; }
        [Required]
        public int SpecialtyId { get; set; }
        [Required]
        public int SubjectId { get; set; }
        [Required]
        public int HoursAkademPerWeek { get; set; }
        [Required]
        public int HalfYear { get; set; }
        [Required]
        public int Part { get; set; }
    }
}
