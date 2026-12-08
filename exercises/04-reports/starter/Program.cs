using Reports.Api;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// 1. Servicios: lo que la aplicación necesita para trabajar (Dependency Injection)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cada petición recibe su propia conexión; se cierra sola al terminar
builder.Services.AddScoped(_ => new SqlConnection(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<ReportsService>();

// CORS: qué páginas web pueden llamar a esta API desde el navegador
var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

// Errores en formato ProblemDetails
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    context.ProblemDetails.Detail = context.HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error switch
    {
        ApiException expected => expected.Message,
        NotImplementedException pending => $"Endpoint pendiente de implementar: {pending.Message}",
        _ => context.ProblemDetails.Detail
    };
});

var app = builder.Build();

// 2. Middleware: pasos por los que pasa cada petición, en este orden
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = error => error switch
    {
        ApiException expected => expected.Status,
        NotImplementedException => StatusCodes.Status501NotImplemented,
        _ => StatusCodes.Status500InternalServerError
    },
    SuppressDiagnosticsCallback = context => context.Exception is ApiException or NotImplementedException
});
app.UseStatusCodePages();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

// Dice si la API está viva y si alcanza la base de datos
app.MapGet("/api/health", async (SqlConnection db) =>
{
    var database = "connected";
    try { await db.OpenAsync(); }
    catch (Exception error) when (error is SqlException or InvalidOperationException) { database = "disconnected"; }
    return new { status = "ok", database };
});

app.Run();
