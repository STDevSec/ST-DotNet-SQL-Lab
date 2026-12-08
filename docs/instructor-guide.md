# Guía del instructor

Para quien ya sabe backend y tiene poca experiencia en .NET. Incluye respuestas: no la entregues a estudiantes.

## De Spring Boot a ASP.NET Core

Son equivalencias para ubicarte, no copias exactas.

| Spring / Java | ASP.NET Core / .NET | Ojo con |
|---|---|---|
| Spring Boot | ASP.NET Core | Todo arranca en `Program.cs`, sin escaneo de componentes |
| `@RestController` | `[ApiController]` + `ControllerBase` | Valida el modelo solo, sin `@Valid` |
| `@RequestMapping` | `[Route]` | |
| `@GetMapping`, `@PostMapping` | `[HttpGet]`, `[HttpPost]` | |
| `@Service` | Clase registrada con `AddScoped` | Scoped = una por petición; en Spring lo normal es singleton |
| Spring Data JPA / Hibernate | Entity Framework Core | No hay repositorios automáticos; se consulta con LINQ |
| `JdbcTemplate` | Dapper o ADO.NET | |
| `@Transactional` | `BeginTransactionAsync` / `CommitAsync` | Es explícita |
| `@ControllerAdvice` | `UseExceptionHandler` + `ProblemDetails` | |
| `application.properties` | `appsettings.json` | `__` en variables de entorno equivale a `:` |
| Maven / Gradle | .NET CLI y NuGet | |
| `pom.xml` | `.csproj` | |
| JUnit | xUnit | `[Fact]` es `@Test`; `[Theory]` es una prueba con parámetros |

## Antes de la clase

- [ ] `docker compose up -d` y `db-init` en `Exited (0)`.
- [ ] `dotnet test Solutions.slnx` sin fallas.
- [ ] Datos frescos: `./scripts/reset.sh all`.
- [ ] Estudiantes con todo instalado desde un día antes; SQL Server pesa más de 1 GB.
- [ ] Paquete sin soluciones: `./scripts/package-student.sh`.

## Modalidades

| Minutos | 90 min | 3 horas | 5 horas |
|---|---|---|---|
| Inicio y recorrido de una petición | 10 | 20 | 25 |
| Ejercicio 01 | 45 (TODO 1 a 3) | 70 (completo) | 70 (completo) |
| Ejercicio 02 | 25 (TODO 1) | 65 (TODO 1 y 7) | 75 (TODO 1, 2, 3 y 7) |
| Ejercicio 03 | — | — | 60 (TODO 4, con los demás resueltos) |
| Ejercicio 04 | — | — | 30 (TODO 1 a 3) |
| Descansos | — | 15 | 25 |
| Cierre | 10 | 10 | 15 |

Las modalidades cortas priorizan 01 y 02. Lo que no se alcance queda de tarea.

## Método para cada TODO

1. **Pregunta** qué debería pasar en la pantalla.
2. **Muestra** la consulta en SQL.
3. **Programen** el service y luego el controller.
4. **Prueben** en Swagger y en la pantalla.
5. **Rompan algo** a propósito: un id que no existe, un campo vacío.

El código de referencia completo está en `exercises/*/solution`. Califica con la [rúbrica](rubric.md).

## Ejercicio 01: Empleados

- **Preparación:** abre la pantalla con el Starter encendido. Debe decir "Endpoint pendiente de implementar".
- **Teoría (10 min):** DTO contra modelo, `IQueryable`, códigos 200, 201, 204, 400, 404 y 409.
- **Demostración:** recorre `GET /api/departments`, que ya está resuelto, con un breakpoint en el service.
- **Secuencia:** TODO 1 sin filtros → filtros → 2 → 3 → 4 → 5.
- **Código clave:**

  ```csharp
  if (departmentId is not null)
      query = query.Where(e => e.DepartmentId == departmentId);
  ```

- **SQL equivalente:**

  ```sql
  SELECT e.*, d.Name FROM Employees e JOIN Departments d ON d.Id = e.DepartmentId
  WHERE e.DepartmentId = 3 ORDER BY e.LastName;
  ```

- **Preguntas:** ¿cuándo viaja la consulta a SQL Server? ¿Por qué no basta revisar el correo antes de insertar?
- **Errores esperados:** olvidar `await` o `SaveChangesAsync`; filtrar después de `ToListAsync`.
- **Depurar:** breakpoint antes de `ToListAsync` y revisar `query.ToQueryString()`.
- **Solución explicada:** la consulta se arma por partes y se ejecuta una sola vez. Al guardar, la restricción UNIQUE decide; el `catch` traduce el error 2601 o 2627 a 409, aunque lleguen dos peticiones a la vez.

## Ejercicio 02: Inventario

- **Preparación:** `COM-004` debe tener stock 0.
- **Teoría (10 min):** paginación, transacción y condición de carrera.
- **Demostración:** dos personas leen "queda 1" y ambas venden. Actúenlo con un objeto real.
- **Secuencia:** TODO 1 (contar, ordenar, `Skip`, `Take`) → 2 → 3 → 7 → el resto.
- **Código clave:**

  ```csharp
  var updated = await db.Products
      .Where(p => p.Id == productId && p.Stock + change >= 0)
      .ExecuteUpdateAsync(set => set.SetProperty(p => p.Stock, p => p.Stock + change));
  ```

- **SQL equivalente:**

  ```sql
  SELECT * FROM Products ORDER BY Sku OFFSET 8 ROWS FETCH NEXT 8 ROWS ONLY;
  UPDATE Products SET Stock = Stock - 5 WHERE Id = 1 AND Stock - 5 >= 0;
  ```

- **Preguntas:** ¿qué pasa si falla el INSERT después del UPDATE? ¿Por qué `PUT` no cambia el stock?
- **Errores esperados:** contar después de paginar; olvidar `CommitAsync`; leer, comparar y luego actualizar.
- **Depurar:** comparar `Products.Stock` con la suma de `StockMovements`.
- **Solución explicada:** revisar y descontar ocurre en una instrucción, así nadie se cuela. La transacción une stock e historial. La llave foránea impide borrar productos con historial (error 547 → 409).

## Ejercicio 03: Pedidos

- **Preparación:** la olla debe tener 1 pieza. Si no, `./scripts/reset.sh 03`.
- **Teoría (15 min):** ACID, ROLLBACK, deadlock y parámetros en Dapper.
- **Demostración:** pedir arroz y 50 ollas. Falla, y el arroz sigue igual.
- **Secuencia:** TODO 1 → 2 → 3 → 4 → 5.
- **Código clave:**

  ```csharp
  var price = await db.ExecuteScalarAsync<decimal?>("""
      UPDATE Products SET Stock = Stock - @Quantity
      OUTPUT INSERTED.Price
      WHERE Id = @ProductId AND Stock >= @Quantity
      """, item, transaction);
  ```

- **SQL equivalente:** `BEGIN TRANSACTION` → INSERT pedido → UPDATE stock e INSERT por renglón → UPDATE total → `COMMIT`.
- **Preguntas:** ¿quién hace el ROLLBACK si hay una excepción? ¿Por qué se ordena por `ProductId`? ¿Por qué el precio no viene del navegador?
- **Errores esperados:** olvidar `transaction` en una llamada; abrir la conexión dos veces; sumar el total en el navegador.
- **Depurar:** detente antes de `CommitAsync` y consulta la tabla desde otra ventana: quedará esperando. Eso es un bloqueo.
- **Solución explicada:** sin `CommitAsync`, `await using` deshace todo al salir. La prueba `Ten_buyers_one_piece_only_one_wins` lo demuestra con 10 compras a la vez.

## Ejercicio 04: Reportes

- **Preparación:** muestra `db/04-reports/schema.sql`.
- **Teoría (10 min):** GROUP BY, HAVING, procedimientos e índices.
- **Demostración:** `EXEC dbo.GetSalesSummary;` en tu cliente SQL.
- **Secuencia:** TODO 1 → 2 → 3 → 4 → 5. Cada uno enciende una parte de la pantalla.
- **Código clave:**

  ```csharp
  await db.QuerySingleAsync<SummaryDto>("dbo.GetSalesSummary", filter.ToSql(),
      commandType: CommandType.StoredProcedure);
  ```

- **SQL equivalente:**

  ```sql
  SELECT r.Name, SUM(s.Quantity * s.UnitPrice) AS Revenue
  FROM Sales s JOIN Regions r ON r.Id = s.RegionId GROUP BY r.Name ORDER BY Revenue DESC;
  ```

- **Preguntas:** ¿por qué sumar en SQL y no en C#? ¿Qué significa `@From IS NULL OR ...`?
- **Errores esperados:** columna fuera de GROUP BY; OFFSET sin ORDER BY; olvidar `commandType`.
- **Depurar:** ejecutar la misma consulta en el cliente SQL y comparar.
- **Solución explicada:** todos los reportes comparten filtro, por eso suman lo mismo. El texto `{Where}` es una constante del código, no un dato del usuario: ahí no hay inyección.
