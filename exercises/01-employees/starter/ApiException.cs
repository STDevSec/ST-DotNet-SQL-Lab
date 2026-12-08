namespace Employees.Api;

/// <summary>Error esperado. Program.cs lo convierte en ProblemDetails con este código HTTP.</summary>
public class ApiException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}
