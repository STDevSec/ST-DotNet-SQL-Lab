using Microsoft.AspNetCore.Mvc;

namespace Employees.Api;

[ApiController]
[Route("api")]
public class EmployeesController(EmployeesService service) : ControllerBase
{
    // Ejemplo resuelto: GET /api/departments
    [HttpGet("departments")]
    public async Task<ActionResult<List<DepartmentDto>>> GetDepartments()
        => Ok(await service.GetDepartmentsAsync());

    [HttpGet("employees")]
    public async Task<ActionResult<List<EmployeeDto>>> GetAll(string? search, int? departmentId)
    {
        // TODO 1: responde 200 con la lista que devuelve el servicio
        //throw new NotImplementedException("TODO 1");
        return Ok(await service.GetAllAsync(search, departmentId));
    }

    [HttpGet("employees/{id:int}")]
    public async Task<ActionResult<EmployeeDto>> GetById(int id)
    {
        // TODO 2: responde 200 con el empleado
        throw new NotImplementedException("TODO 2");
    }

    [HttpPost("employees")]
    public async Task<ActionResult<EmployeeDto>> Create(SaveEmployeeRequest request)
    {
        // TODO 3: responde 201 con el empleado y la cabecera Location (CreatedAtAction)
        throw new NotImplementedException("TODO 3");
    }

    [HttpPut("employees/{id:int}")]
    public async Task<ActionResult<EmployeeDto>> Update(int id, SaveEmployeeRequest request)
    {
        // TODO 4: responde 200 con el empleado actualizado
        throw new NotImplementedException("TODO 4");
    }

    [HttpDelete("employees/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // TODO 5: responde 204 sin contenido
        throw new NotImplementedException("TODO 5");
    }
}
