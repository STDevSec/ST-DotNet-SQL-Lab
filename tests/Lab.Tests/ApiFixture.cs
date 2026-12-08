using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;

namespace Lab.Tests;

/// <summary>
/// Levanta una API contra SQL Server real, con una base temporal propia.
/// Usa los mismos scripts de /db y borra la base al terminar: no toca los datos de los estudiantes.
/// </summary>
public class ApiFixture<TEntryPoint>(string exercise) : IAsyncLifetime where TEntryPoint : class
{
    private readonly string database = $"LabTest_{Guid.NewGuid():N}";
    private WebApplicationFactory<TEntryPoint>? factory;

    public HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await ExecuteAsync("master", $"CREATE DATABASE [{database}]");
        var folder = Path.Combine(Root, "db", exercise);
        await RunScriptAsync(Path.Combine(folder, "schema.sql"));
        await RunScriptAsync(Path.Combine(folder, "seed.sql"));

        factory = new WebApplicationFactory<TEntryPoint>().WithWebHostBuilder(host =>
            host.UseSetting("ConnectionStrings:Default", ConnectionTo(database)));
        Client = factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        if (factory is not null) await factory.DisposeAsync();
        SqlConnection.ClearAllPools();
        await ExecuteAsync("master",
            $"IF DB_ID('{database}') IS NOT NULL BEGIN ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}] END");
    }

    public Task RunSeedAgainAsync() => RunScriptAsync(Path.Combine(Root, "db", exercise, "seed.sql"));

    public async Task<T> ScalarAsync<T>(string sql)
    {
        await using var connection = new SqlConnection(ConnectionTo(database));
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        return (T)(await command.ExecuteScalarAsync())!;
    }

    public async Task<JsonElement> GetJsonAsync(string url) => await Client.GetFromJsonAsync<JsonElement>(url);

    // GO no es T-SQL: lo interpretan las herramientas cliente, así que aquí se separa a mano
    private async Task RunScriptAsync(string path)
    {
        foreach (var batch in Regex.Split(await File.ReadAllTextAsync(path), @"^\s*GO\s*$", RegexOptions.Multiline))
            if (!string.IsNullOrWhiteSpace(batch))
                await ExecuteAsync(database, batch);
    }

    private static async Task ExecuteAsync(string database, string sql)
    {
        await using var connection = new SqlConnection(ConnectionTo(database));
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static string ConnectionTo(string database) =>
        new SqlConnectionStringBuilder(AdminConnection) { InitialCatalog = database }.ConnectionString;

    private static string Root { get; } = FindRoot();

    private static string FindRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "docker-compose.yml")))
            folder = folder.Parent;
        return folder?.FullName ?? throw new InvalidOperationException("No se encontró la raíz del repositorio.");
    }

    // LAB_TEST_CONNECTION tiene prioridad; si no existe, se usa el sa de .env
    private static string AdminConnection { get; } = Environment.GetEnvironmentVariable("LAB_TEST_CONNECTION") ?? FromEnvFile();

    private static string FromEnvFile()
    {
        var path = Path.Combine(Root, ".env");
        if (!File.Exists(path)) throw new InvalidOperationException("Falta .env. Ejecuta scripts/setup.");
        var values = File.ReadAllLines(path).Where(l => l.Contains('=') && !l.StartsWith('#'))
            .Select(l => l.Split('=', 2)).ToDictionary(p => p[0].Trim(), p => p[1].Trim());
        return new SqlConnectionStringBuilder
        {
            DataSource = $"localhost,{values.GetValueOrDefault("MSSQL_PORT", "1433")}",
            UserID = "sa", Password = values["MSSQL_SA_PASSWORD"], TrustServerCertificate = true
        }.ConnectionString;
    }
}

public static class HttpAssert
{
    /// <summary>Comprueba el código HTTP y que el error venga como ProblemDetails.</summary>
    public static async Task<JsonElement> ProblemAsync(HttpStatusCode expected, HttpResponseMessage response)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)expected, problem.GetProperty("status").GetInt32());
        return problem;
    }
}
