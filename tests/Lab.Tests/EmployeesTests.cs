using System.Text.Json;
using Employees.Api;

namespace Lab.Tests;

public class EmployeesFixture() : ApiFixture<EmployeesService>("01-employees");

public class EmployeesTests(EmployeesFixture api) : IClassFixture<EmployeesFixture>
{
    private static object Body(string email, int departmentId = 1, decimal salary = 15000) =>
        new { firstName = "Prueba", lastName = "Temporal", email, departmentId, salary, hireDate = "2025-01-15", isActive = true };

    [Fact]
    public async Task Health_connects_to_sql_server()
        => Assert.Equal("connected", (await api.GetJsonAsync("/api/health")).GetProperty("database").GetString());

    [Fact]
    public async Task Seed_can_run_twice_without_duplicates()
    {
        var before = await api.ScalarAsync<int>("SELECT COUNT(*) FROM Employees");
        await api.RunSeedAgainAsync();
        Assert.Equal(before, await api.ScalarAsync<int>("SELECT COUNT(*) FROM Employees"));
    }

    [Fact]
    public async Task List_filters_by_text_and_department()
    {
        var rows = await api.GetJsonAsync("/api/employees?search=elena%20vega&departmentId=3");
        var row = Assert.Single(rows.EnumerateArray());
        Assert.Equal("Tecnología", row.GetProperty("departmentName").GetString());
        Assert.Equal("2019-09-02", row.GetProperty("hireDate").GetString());
        Assert.Empty((await api.GetJsonAsync("/api/employees?search=elena&departmentId=2")).EnumerateArray());
    }

    [Fact]
    public async Task Search_text_is_never_executed_as_sql()
        => Assert.Empty((await api.GetJsonAsync("/api/employees?search=" + Uri.EscapeDataString("' OR 1=1 --"))).EnumerateArray());

    [Fact]
    public async Task Create_update_and_delete()
    {
        var created = await api.Client.PostAsJsonAsync("/api/employees", Body("crud@example.com"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var url = created.Headers.Location!.ToString();
        Assert.Equal("crud@example.com", (await api.GetJsonAsync(url)).GetProperty("email").GetString());

        var updated = await api.Client.PutAsJsonAsync(url, Body("crud@example.com", 2, 20000));
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(20000, (await updated.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("salary").GetDecimal());

        Assert.Equal(HttpStatusCode.NoContent, (await api.Client.DeleteAsync(url)).StatusCode);
        await HttpAssert.ProblemAsync(HttpStatusCode.NotFound, await api.Client.GetAsync(url));
    }

    [Fact]
    public async Task Invalid_body_returns_400_with_field_errors()
    {
        var problem = await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await api.Client.PostAsJsonAsync("/api/employees", new { }));
        Assert.True(problem.GetProperty("errors").TryGetProperty("Email", out _));
    }

    [Fact]
    public async Task Unknown_department_returns_400()
        => await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await api.Client.PostAsJsonAsync("/api/employees", Body("x@example.com", 999)));

    [Fact]
    public async Task Repeated_email_returns_409_with_message()
    {
        var problem = await HttpAssert.ProblemAsync(HttpStatusCode.Conflict, await api.Client.PostAsJsonAsync("/api/employees", Body("ana.torres@example.com")));
        Assert.Equal("Ya existe un empleado con ese correo.", problem.GetProperty("detail").GetString());
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("DELETE")]
    public async Task Unknown_employee_returns_404(string method)
        => await HttpAssert.ProblemAsync(HttpStatusCode.NotFound, await api.Client.SendAsync(new HttpRequestMessage(new HttpMethod(method), "/api/employees/99999")));
}
