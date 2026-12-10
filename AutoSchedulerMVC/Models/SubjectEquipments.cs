namespace AutoSchedulerMVC.Models
{
    public class SubjectEquipments
    {
        public int SubjectId { get; set; }
        public int EquipmentId { get; set; }

        public Subject Subject { get; set; }
        public Equipment Equipment { get; set; }
    }
}
