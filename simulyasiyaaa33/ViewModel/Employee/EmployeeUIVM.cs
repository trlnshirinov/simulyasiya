using System.ComponentModel.DataAnnotations;

namespace simulyasiyaaa33.ViewModel.Employee
{
    public class EmployeeUIVM
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Image { get; set; }
        public string DepartmentFullName { get; set; }
    }
}
