# Fundamentos de .NET

Para empezar desde cero. Usamos una fonda como ejemplo: el comedor es la pantalla, la cocina es la API y la libreta es la base de datos.

## El viaje de una petición

```mermaid
sequenceDiagram
    participant F as Frontend (comedor)
    participant C as Controller (ventanilla)
    participant S as Service (cocina)
    participant D as SQL Server (libreta)
    F->>C: HTTP Request: GET /api/platillos
    C->>S: Dame los platillos
    S->>D: SELECT ... (EF Core o Dapper)
    D-->>S: Filas
    S-->>C: DTOs
    C-->>F: HTTP Response: 200 + JSON
```

## La plataforma

- **.NET:** conjunto de herramientas para crear programas. Es gratis y de código abierto.
- **.NET Framework, .NET Core y .NET moderno:** Framework es el antiguo, solo para Windows. Core fue la versión nueva para Windows, Linux y macOS. Desde la versión 5 se llama solo **.NET**. Aquí usamos .NET 10, con soporte largo (LTS).
- **C#:** el lenguaje en el que escribimos.
- **ASP.NET Core:** la parte de .NET para hacer sitios y APIs.
- **Web API:** programa que recibe peticiones HTTP y responde datos, no páginas.
- **SDK y Runtime:** el SDK sirve para crear programas; el Runtime, solo para ejecutarlos. Tú necesitas el SDK.
- **NuGet:** tienda de paquetes con código que ya hizo alguien más.

## Los archivos

- **`.csproj`:** ficha del proyecto: versión de .NET y paquetes.
- **Solución (`.slnx` o `.sln`):** agrupa varios proyectos.
- **`Program.cs`:** donde arranca todo. Registra servicios y ordena el middleware.

## Las piezas

**Model:** representa una tabla.

```csharp
public class Dish
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}
```

**DTO:** lo que viaja por HTTP. Lleva solo lo necesario, para no exponer toda la tabla.

```csharp
public record DishDto(int Id, string Name);
```

**Controller:** la ventanilla. Recibe la petición y entrega la respuesta.

```csharp
[ApiController]
[Route("api/dishes")]
public class DishesController(DishesService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DishDto>>> GetAll() => Ok(await service.GetAllAsync());
}
```

**Service:** la cocina. Tiene las reglas y habla con los datos.

**Dependency Injection:** no creas tus herramientas con `new`; las pides en el constructor y ASP.NET Core te las da. Se registran en `Program.cs`:

```csharp
builder.Services.AddScoped<DishesService>();   // uno nuevo por cada petición
```

## Los datos

**Entity Framework Core (EF Core):** escribes C# y él genera el SQL. **DbContext** es el puente entre tus clases y las tablas. **LINQ** es la forma de consultar desde C#:

```csharp
var cheap = await db.Dishes.Where(d => d.Price < 80).OrderBy(d => d.Name).ToListAsync();
```

**Dapper:** tú escribes el SQL y él llena las clases.

```csharp
var cheap = await db.QueryAsync<Dish>("SELECT * FROM Dishes WHERE Price < @max", new { max = 80 });
```

| | EF Core | Dapper |
|---|---|---|
| Escribes | C# (LINQ) | SQL |
| Guarda cambios por ti | Sí | No |
| Va bien para | Altas, bajas y cambios | Reportes y SQL a la medida |

**Cadena de conexión:** la dirección de la base: servidor, base, usuario y contraseña. Es un secreto; no va en Git.

## Conceptos web

- **async y await:** mientras la base responde, el servidor atiende a alguien más. Como el mesero que no se queda parado frente a la estufa.
- **Middleware:** pasos por los que pasa cada petición, en orden: errores, CORS, controllers.
- **CORS:** regla del navegador. La API dice qué páginas pueden leer sus respuestas. No sustituye permisos de usuario.
- **Swagger:** página que muestra y prueba tus endpoints. Está en `/swagger`.
- **JSON:** formato de texto para enviar datos: `{ "name": "Pozole", "price": 95 }`. En JSON usamos camelCase y en C# PascalCase; ASP.NET Core convierte solo.
