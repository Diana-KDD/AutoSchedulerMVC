namespace AutoSchedulerMVC.Models
{
    public class Auditory
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int SeatsQuantity { get; set; }
        public ICollection<AuditoryEquipments> AuditoryEquipments = new List<AuditoryEquipments>();
        public ICollection<ScheduleEntry> ScheduleEntries { get; set; } = new List<ScheduleEntry>();

    }
}
