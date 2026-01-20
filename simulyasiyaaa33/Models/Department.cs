using System.ComponentModel.DataAnnotations;

namespace simulyasiyaaa33.Models
{
    public class Department : BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public ICollection<Employee> Employees { get; set; }

    }
}
