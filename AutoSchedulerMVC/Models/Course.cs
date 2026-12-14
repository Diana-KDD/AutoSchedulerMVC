using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.Models
{
    public class Course
    {
        public int Id { get; set; }
        [Required]
        public int Number { get; set; }

        public ICollection<Group> Groups = new List<Group>();
        public ICollection<Curriculum> Curriculums = new List<Curriculum>();
    }
}
