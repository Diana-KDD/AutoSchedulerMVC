namespace AutoSchedulerMVC.Models
{
    public class AuditoryEquipments
    {
        public int AuditoryId { get; set; }
        public int EquipmentId { get; set; }

        public Auditory Auditory { get; set; }
        public Equipment Equipment { get; set; }
    }
}
