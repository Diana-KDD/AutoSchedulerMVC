using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.DTO
{
    public class GroupGetDTO
    {
        public int Id { get; set; }
        public int? Course { get; set; }
        public string? Specialty { get; set; }
        public string Name { get; set; } = null!;
        public int StudentNumber { get; set; }
    }
}
