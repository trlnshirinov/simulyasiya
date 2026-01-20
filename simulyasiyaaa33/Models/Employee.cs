using System.ComponentModel.DataAnnotations;

namespace simulyasiyaaa33.Models
{
    public class Employee : BaseEntity
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Image { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }

    }
}
