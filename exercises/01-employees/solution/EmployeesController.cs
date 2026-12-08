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
        return Ok(await service.GetAllAsync(search, departmentId));
    }

    [HttpGet("employees/{id:int}")]
    public async Task<ActionResult<EmployeeDto>> GetById(int id)
    {
        return Ok(await service.GetByIdAsync(id));
    }

    [HttpPost("employees")]
    public async Task<ActionResult<EmployeeDto>> Create(SaveEmployeeRequest request)
    {
        var employee = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    [HttpPut("employees/{id:int}")]
    public async Task<ActionResult<EmployeeDto>> Update(int id, SaveEmployeeRequest request)
    {
        return Ok(await service.UpdateAsync(id, request));
    }

    [HttpDelete("employees/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
