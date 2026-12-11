namespace AutoSchedulerMVC.Models
{
    public class ScheduleVariant
    {
        public int Id { get; set; }
        public int Name { get; set; }
        public int Fitness { get; set; }
        public DateTime AtCreate { get; set; }
        public bool IsChosen { get; set; }
        public ICollection<Conflict> Conflicts { get; set; } = new List<Conflict>();
        public ICollection<ScheduleEntry> ScheduleEntries { get; set; } = new List<ScheduleEntry>();
    }
}
