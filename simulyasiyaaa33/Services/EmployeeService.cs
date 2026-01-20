using Microsoft.EntityFrameworkCore;
using simulyasiyaaa33.Data;
using simulyasiyaaa33.Models;
using simulyasiyaaa33.Services.Interfaces;
using simulyasiyaaa33.ViewModel.Employee;

namespace simulyasiyaaa33.Services
{
    public class EmployeeService : IEmployeeServices
    {
        private readonly AppDbContext _context;
        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeUIVM>> GetAllAdminAsync()
        {
            var employee = await _context.Employees.Include(e => e.Department).ToListAsync();
            var model = employee.Select(e => new EmployeeUIVM
            {
                FullName = e.FullName,
                DepartmentFullName = e.Department.Name,
                Description = e.Description,
                Image = e.Image

            });
            return model;
        }

        public async Task<IEnumerable<EmployeeVM>> GetAllAsync()
        {
            var employee = await _context.Employees.Include(e => e.Department).ToListAsync();
            return employee.Select(e => new EmployeeVM
            {
                FullName = e.FullName,
                DepartmentFullName = e.Department.Name,
                Description = e.Description,
                Image = e.Image

            });
        }
    }
}
