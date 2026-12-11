namespace AutoSchedulerMVC.Models
{
    public class Group
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int SpecialtyId { get; set; }
        public string Name { get; set; } = null!;
        public int StudentNumber { get; set; }

        public Course Course { get; set; }
        public Specialty Specialty { get; set; }
        public ICollection<ScheduleEntry> ScheduleEntries { get; set; } = new List<ScheduleEntry>();
    }
}
