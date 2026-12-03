using System.Data.Entity;

namespace SalaryManagement.Models
{
    public class EmployeeContext : DbContext
    {
        public EmployeeContext() : base("name=DefaultConnection") { }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}