using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class AuditoryGetDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int SeatsQuantity { get; set; }
        public List<EquipmentDTO> equipments { get; set; } = new();
    }
}
