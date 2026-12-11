namespace AutoSchedulerMVC.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<SubjectEquipments> SubjectEquipments = new List<SubjectEquipments>();
        public ICollection<AuditoryEquipments> AuditoryEquipments = new List<AuditoryEquipments>();
    }
}
