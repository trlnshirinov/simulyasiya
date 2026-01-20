using simulyasiyaaa33.Models;
using simulyasiyaaa33.ViewModel.Employee;

namespace simulyasiyaaa33.Services.Interfaces
{
    public interface IEmployeeServices
    {
        public Task<IEnumerable<EmployeeVM>> GetAllAsync();
        public Task<IEnumerable<EmployeeUIVM>> GetAllAdminAsync();
    }
}
