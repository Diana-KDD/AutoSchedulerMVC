using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class EquipmentDTO
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;
    }
}
