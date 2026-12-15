using AutoSchedulerMVC.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class CurriculumGetDTO
    {
        public int Id { get; set; }
        public int? Course { get; set; }
        public string? Specialty { get; set; }
        public string? Subject { get; set; }
        public int HoursAkademPerWeek { get; set; }
        public int HalfYear { get; set; }
        public int Part { get; set; }
    }
}
