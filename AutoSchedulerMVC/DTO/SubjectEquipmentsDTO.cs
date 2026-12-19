using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class SubjectEquipmentsDTO
    {
        [Required]
        public int SubjectId { get; set; }
        [Required]
        public int EquipmentId { get; set; }
    }
}
