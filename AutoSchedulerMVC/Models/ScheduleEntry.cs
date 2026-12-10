namespace AutoSchedulerMVC.Models
{
    public class ScheduleEntry
    {
        public int Id { get; set; }
        public int ScheduleVariantId { get; set; }
        public DayOfWeek Day { get; set; }
        public int SlotNumber { get; set; }
        public int TeacherId { get; set; }
        public int SubjectId { get; set; }
        public int GroupId { get; set; }
        public int AuditoryId { get; set; }
        public bool IsShortDay { get;set; }
        public ScheduleVariant ScheduleVariant { get; set; }
        public Teacher Teacher { get; set; }
        public Subject Subject { get; set; }
        public Group Group { get; set; }
        public Auditory Auditory { get; set; }
    }
}
