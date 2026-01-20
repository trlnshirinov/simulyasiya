using Microsoft.EntityFrameworkCore;
using simulyasiyaaa33.Data;
using simulyasiyaaa33.Services.Interfaces;
using simulyasiyaaa33.ViewModel.Department;

namespace simulyasiyaaa33.Services
{
    public class DepartmentService : IDepartmentServices
    {
        private readonly AppDbContext _context;
        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DepartmentUIVM>> GetAllAdminAsync()
        {
            var departments = await _context.Departments.ToListAsync();
            var model = departments.Select(d => new DepartmentUIVM
            {
                Name = d.Name
            });
            return model;
        }

        public async Task<IEnumerable<DepartmentVM>> GetAllAsync()
        {
            var departments = await _context.Departments.ToListAsync();
            return departments.Select(d => new DepartmentVM
            {
                Name = d.Name
            });
        }
    }
}
