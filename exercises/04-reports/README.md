# Ejercicio 04: Reportes de ventas

**Nivel:** Intermedio · **Tiempo estimado:** 90 a 120 minutos

## Escenario

Dirección quiere saber cuánto se vende, dónde y cuándo, sin abrir hojas de cálculo.

![Pantalla de Reportes de ventas](../../docs/images/04-reports.png)

## Objetivos

- Ejecutar procedimientos almacenados
- Agrupar con SUM, COUNT y GROUP BY
- Alimentar gráficas y una tabla paginada

## Arquitectura

```mermaid
flowchart LR
    P[Pantalla] -->|HTTP| C[Controller] --> S[Service] -->|Dapper| D[(SQL Server)]
```

## Base de datos

```mermaid
erDiagram
    Products ||--o{ Sales : vende
    Regions ||--o{ Sales : ocurre
    Products { int Id PK
        nvarchar Name UK
        decimal Price }
    Regions { int Id PK
        nvarchar Name UK }
    Sales { int Id PK
        date SaleDate
        int ProductId FK
        int RegionId FK
        int Quantity
        decimal UnitPrice }
```

| Tabla | Para qué sirve |
|---|---|
| Products | Productos |
| Regions | Zonas de venta |
| Sales | 1,200 ventas ficticias de 2025 |

## Requerimientos funcionales

- Ver totales, ventas por mes, por producto y por región
- Filtrar todo por fechas y región
- Ver el detalle en páginas

## Requerimientos técnicos

- Respeta el [contrato de API](API-CONTRACT.md).
- Usa Dapper con métodos asíncronos (`async`/`await`).
- Los controllers solo hablan HTTP; las reglas y los datos van en el service.
- Los errores esperados se lanzan con `ApiException`.

## Cómo ejecutarlo

Desde la raíz del repositorio, con `docker compose up -d` ya listo:

```bash
./scripts/run.sh 04            # Linux
./scripts/run.sh 04 starter watch   # recarga al guardar
```

```powershell
./scripts/run.ps1 04           # Windows
./scripts/run.ps1 04 -Watch    # recarga al guardar
```

- Pantalla: <http://localhost:8080/04-reports/>
- Swagger: <http://localhost:5004/swagger>

## Actividades

Trabaja en la carpeta `starter`. Cada TODO está en el service y en el controller. Conforme los completes, la pantalla cobra vida.

1. TODO 1: Resumen
2. TODO 2: Ventas por mes
3. TODO 3: Productos con más ingresos
4. TODO 4: Ventas por región
5. TODO 5: Detalle paginado

## Criterios de aceptación

- [ ] La gráfica muestra 12 meses
- [ ] El total del resumen coincide con la suma por mes y por región
- [ ] Elegir una región cambia todos los reportes
- [ ] Un periodo sin ventas muestra ceros y mensajes claros
- [ ] Fechas invertidas responden 400

## Casos de prueba

| Petición | Resultado esperado |
|---|---|
| `GET /api/reports/summary` | 200 con `salesCount` 1200 |
| `.../monthly-sales` | 200 con 12 meses |
| `.../top-products?top=3` | 200 con 3 productos |
| `.../summary?from=2030-01-01` | 200 con ceros |
| `.../summary?from=2025-05-01&to=2025-01-01` | 400 |

## Pistas

Intenta 10 minutos antes de abrir la siguiente.

<details><summary>Nivel 1: la idea</summary>

- Deja que la base sume; para eso está hecha.
- Un filtro vacío significa "todos", no "ninguno".
- Si dos reportes no suman lo mismo, uno tiene mal el filtro.

</details>

<details><summary>Nivel 2: la herramienta</summary>

- Dapper ejecuta procedimientos con `commandType: CommandType.StoredProcedure`.
- `filter.ToSql()` ya prepara `@From`, `@To` y `@RegionId`; la constante `Where` ya los usa.
- Para agregar más parámetros usa `new DynamicParameters(filter.ToSql())`.

</details>

<details><summary>Nivel 3: pseudocódigo</summary>

```text
SELECT TOP (@Top) producto, SUM(...) AS Revenue, SUM(...) AS Units
FROM Sales s JOIN Products p ON ...
{Where}
GROUP BY ...
ORDER BY Revenue DESC
```

</details>

## Preguntas de entrevista

- ¿Qué diferencia hay entre WHERE y HAVING?
- ¿Qué ventajas y desventajas tiene un procedimiento almacenado?
- ¿Cómo ayuda un índice en `SaleDate`?

## Errores frecuentes

- Olvidar una columna en GROUP BY.
- Usar OFFSET sin ORDER BY: SQL Server lo rechaza.
- Traer todas las ventas y sumarlas en C#.
