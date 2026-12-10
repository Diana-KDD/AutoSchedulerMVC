namespace AutoSchedulerMVC.Models
{
    public class ScheduleVariant
    {
        public int Id { get; set; }
        public int Name { get; set; }
        public int Fitness { get; set; }
        public DateTime AtCreate { get; set; }
        public bool IsChosen { get; set; }
    }
}
