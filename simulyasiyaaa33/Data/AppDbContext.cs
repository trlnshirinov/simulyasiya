using Microsoft.EntityFrameworkCore;
using simulyasiyaaa33.Models;

namespace simulyasiyaaa33.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

    }
}
