using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class AuditoryEquipmentsDTO
    {
        [Required]
        public int AuditoryId { get; set; }
        [Required]
        public int EquipmentId { get; set; }
    }
}
