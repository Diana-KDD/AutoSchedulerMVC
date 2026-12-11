using AutoSchedulerMVC.Models.Enums;

namespace AutoSchedulerMVC.Models
{
    public class Curriculum
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int SpecialtyId { get; set; }
        public int SubjectId { get; set; }
        public int HoursPerWeek { get; set; }
        public HalfYearType HalfYear { get; set; }

        public Course Course { get; set; }
        public Specialty Specialty { get; set; }
        public Subject Subject { get; set; }
    }
}
