using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class SubjectGetDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int TotalHours { get; set; }
        public string? PreviousSubject { get; set; }
        public List<EquipmentDTO> equipments { get; set; } = new();
    }
}
