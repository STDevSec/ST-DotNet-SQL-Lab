using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Employees.Api;

/// <summary>Reglas y acceso a datos de empleados.</summary>
public class EmployeesService(EmployeesDbContext db)
{
    public async Task<List<DepartmentDto>> GetDepartmentsAsync()
    {
        // Ejemplo resuelto: SELECT Id, Name FROM Departments ORDER BY Name
        return await db.Departments
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentDto(d.Id, d.Name))
            .ToListAsync();
    }

    public async Task<List<EmployeeDto>> GetAllAsync(string? search, int? departmentId)
    {
    // TODO 1: lista empleados por apellido; filtra por nombre, apellido o correo y por departamento
    //throw new NotImplementedException("TODO 1");
    var query = db.Employees.AsQueryable();
       if (!string.IsNullOrWhiteSpace(search))
       {
        var text = search.Trin();

        query = query.Where(e => (e.FirstName+ " "+e.LastName).Contains(text) || e.Email.contains(text));
       }

       if (departmentid is not null)
       {
            query = query.Where(e => e. DepartamentId == departamentId);
       }
       return await ToDto(query.OrderBy(e => e.LastName)).ToListAsync();
    }

    public async Task<EmployeeDto> GetByIdAsync(int id)
    {
        //TODO 2: busca un empleado; si no existe, lanza ApiException con 404
        throw new NotImplementedException("TODO 2");
    }

    public async Task<EmployeeDto> CreateAsync(SaveEmployeeRequest request)
    {
       //TODO 3: crea el empleado; departamento inexistente = 400, correo repetido = 409
       throw new  NotImplementedException("TODO 3");
    }

    public async Task<EmployeeDto> UpdateAsync(int id, SaveEmployeeRequest request)
    {
        var employee = await db.Employees.FindAsync(id) ?? throw NotFound(id);
        await SaveAsync(employee, request);
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await db.Employees.FindAsync(id) ?? throw NotFound(id);
        db.Employees.Remove(employee);
        await db.SaveChangesAsync();
    }
    private async Task SaveAsync(Employee employee, SaveEmployeeRequest request)
    {
        if (!await db.Departments.AnyAsync(d => d.Id == request.DepartmentId))
            throw new ApiException(400, "El departamento no existe.");

        employee.FirstName = request.FirstName.Trim();
        employee.LastName = request.LastName.Trim();
        employee.Email = request.Email.Trim();
        employee.DepartmentId = request.DepartmentId;
        employee.Salary = request.Salary;
        employee.HireDate = request.HireDate!.Value;
        employee.IsActive = request.IsActive;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // La restricción UNIQUE es la que decide, aunque lleguen dos peticiones a la vez
            throw new ApiException(409, "Ya existe un empleado con ese correo.");
        }
    }

    private static IQueryable<EmployeeDto> ToDto(IQueryable<Employee> query) =>
        query.Select(e => new EmployeeDto(e.Id, e.FirstName, e.LastName, e.Email,
            e.DepartmentId, e.Department!.Name, e.Salary, e.HireDate, e.IsActive));

    private static ApiException NotFound(int id) => new(404, $"No existe el empleado {id}.");
}
