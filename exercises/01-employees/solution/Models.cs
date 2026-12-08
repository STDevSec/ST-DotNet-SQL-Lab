using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employees.Api;

// Modelos: representan las tablas de SQL Server
public class Department
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
    [Column(TypeName = "decimal(12,2)")]
    public decimal Salary { get; set; }
    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; }
}

// DTOs: lo que viaja por HTTP
public record DepartmentDto(int Id, string Name);

public record EmployeeDto(int Id, string FirstName, string LastName, string Email,
    int DepartmentId, string DepartmentName, decimal Salary, DateOnly HireDate, bool IsActive);

public class SaveEmployeeRequest
{
    [Required(ErrorMessage = "Escribe el nombre.")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Escribe el apellido.")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Escribe el correo.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres.")]
    public string Email { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Elige un departamento.")]
    public int DepartmentId { get; set; }

    [Range(0.01, 9999999, ErrorMessage = "El salario debe ser mayor que 0.")]
    public decimal Salary { get; set; }

    [Required(ErrorMessage = "Elige la fecha de ingreso.")]
    public DateOnly? HireDate { get; set; }

    public bool IsActive { get; set; } = true;
}
