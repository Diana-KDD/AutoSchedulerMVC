using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class AuditoryDTO
    {
        public int Id { get; set; }
        [Required, MaxLength(20)]
        public string Name { get; set; } = null!;
        [Required]
        public int SeatsQuantity { get; set; }
    }
}
