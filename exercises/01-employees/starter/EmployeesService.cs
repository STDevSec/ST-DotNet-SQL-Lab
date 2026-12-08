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
            var text = search.Trim();

            query = query.Where(e => (e.FirstName+ " "+e.LastName).Contains(text) || e.Email.Contains(text));
        }

        if (departmentId is not null)
        {
            query = query.Where(e => e.DepartmentId == departmentId);
        }
        return await ToDto(query.OrderBy(e => e.LastName)).ToListAsync();
    }

    public async Task<EmployeeDto> GetByIdAsync(int id)
    {
        // TODO 2: busca un empleado; si no existe, lanza ApiException con 404
        throw new NotImplementedException("TODO 2");
    }

    public async Task<EmployeeDto> CreateAsync(SaveEmployeeRequest request)
    {
        // TODO 3: crea el empleado; departamento inexistente = 400, correo repetido = 409
        throw new NotImplementedException("TODO 3");
    }

    public async Task<EmployeeDto> UpdateAsync(int id, SaveEmployeeRequest request)
    {
        // TODO 4: actualiza el empleado con las mismas reglas; si no existe, 404
        throw new NotImplementedException("TODO 4");
    }

    public async Task DeleteAsync(int id)
    {
        // TODO 5: borra el empleado; si no existe, 404
        throw new NotImplementedException("TODO 5");
    }

    private static IQueryable<EmployeeDto> ToDto(IQueryable<Employee> query) =>
        query.Select(e => new EmployeeDto(e.Id, e.FirstName, e.LastName, e.Email,
            e.DepartmentId, e.Department!.Name, e.Salary, e.HireDate, e.IsActive));

    private static ApiException NotFound(int id) => new(404, $"No existe el empleado {id}.");
}
