using Microsoft.EntityFrameworkCore;

namespace Employees.Api;

/// <summary>Puente entre las clases de C# y las tablas de EmployeesDB.</summary>
public class EmployeesDbContext(DbContextOptions<EmployeesDbContext> options) : DbContext(options)
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
}
