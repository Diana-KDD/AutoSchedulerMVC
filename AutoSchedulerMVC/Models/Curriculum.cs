using AutoSchedulerMVC.Models.Enums;

namespace AutoSchedulerMVC.Models
{
    public class Curriculum
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int SpecialtyId { get; set; }
        public int SubjectId { get; set; }
        public int HoursAkademPerWeek { get; set; }
        public int HalfYear { get; set; }
        public int Part { get; set; }

        public Course Course { get; set; }
        public Specialty Specialty { get; set; }
        public Subject Subject { get; set; }
    }
}
