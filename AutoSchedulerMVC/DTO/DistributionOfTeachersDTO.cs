namespace AutoSchedulerMVC.DTO
{
    public class DistributionOfTeachersDTO
    {
        public DistributionTeacher Teacher { get; set; }
        public DistributionSubject Subject { get; set; }
        public DistributionGroup Group { get; set; }
        public int HalfYear { get; set; }
        public int Part { get; set; }

    }

    public class DistributionTeacher
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string MiddleName { get; set; } = null!;

    }

    public class DistributionSubject
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class DistributionGroup
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
