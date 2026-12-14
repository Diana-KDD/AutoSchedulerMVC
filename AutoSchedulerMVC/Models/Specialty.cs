using System.ComponentModel.DataAnnotations;

namespace AutoSchedulerMVC.Models
{
    public class Specialty
    {
        public int Id { get; set; }
        [StringLength(maximumLength:50), Required]
        public string Name { get; set; } = null!;
        public ICollection<Group> Groups = new List<Group>();
        public ICollection<Curriculum> Curriculums = new List<Curriculum>();
    }
}
