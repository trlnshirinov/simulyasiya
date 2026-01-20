using simulyasiyaaa33.ViewModel.Department;

namespace simulyasiyaaa33.Services.Interfaces
{
    public interface IDepartmentServices
    {
        public Task<IEnumerable<DepartmentVM>> GetAllAsync();
        public Task<IEnumerable<DepartmentUIVM>> GetAllAdminAsync();
    }
}
