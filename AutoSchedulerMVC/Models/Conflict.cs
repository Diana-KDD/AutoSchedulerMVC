using AutoSchedulerMVC.Models.Enums;

namespace AutoSchedulerMVC.Models
{
    public class Conflict
    {
        public int Id { get; set; }
        public int ScheduleVariantId { get; set; }
        public Entities Entity { get; set; }
        public string Description { get; set; }
        public ScheduleVariant ScheduleVariant { get; set; }
    }
}
