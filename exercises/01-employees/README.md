# Ejercicio 01: Empleados

**Nivel:** Básico · **Tiempo estimado:** 60 a 90 minutos

## Escenario

Una empresa lleva a su personal en una hoja de cálculo. Ya hay pantalla y base de datos; falta la API.

![Pantalla de Empleados](../../docs/images/01-employees.png)

## Objetivos

- Conectar ASP.NET Core con SQL Server
- Consultar y guardar con Entity Framework Core
- Devolver los códigos HTTP correctos

## Arquitectura

```mermaid
flowchart LR
    P[Pantalla] -->|HTTP| C[Controller] --> S[Service] -->|EF Core| D[(SQL Server)]
```

## Base de datos

```mermaid
erDiagram
    Departments ||--o{ Employees : tiene
    Departments { int Id PK
        nvarchar Name UK }
    Employees { int Id PK
        nvarchar FirstName
        nvarchar LastName
        nvarchar Email UK
        int DepartmentId FK
        decimal Salary
        date HireDate
        bit IsActive }
```

| Tabla | Para qué sirve |
|---|---|
| Departments | Áreas de la empresa |
| Employees | Personal; cada quien pertenece a un departamento |

## Requerimientos funcionales

- Listar empleados y filtrarlos por texto y departamento
- Ver, crear, editar y eliminar un empleado
- No permitir correos repetidos

## Requerimientos técnicos

- Respeta el [contrato de API](API-CONTRACT.md).
- Usa EF Core con métodos asíncronos (`async`/`await`).
- Los controllers solo hablan HTTP; las reglas y los datos van en el service.
- Los errores esperados se lanzan con `ApiException`.

## Cómo ejecutarlo

Desde la raíz del repositorio, con `docker compose up -d` ya listo:

```bash
./scripts/run.sh 01            # Linux
./scripts/run.sh 01 starter watch   # recarga al guardar
```

```powershell
./scripts/run.ps1 01           # Windows
./scripts/run.ps1 01 -Watch    # recarga al guardar
```

- Pantalla: <http://localhost:8080/01-employees/>
- Swagger: <http://localhost:5001/swagger>

## Actividades

Trabaja en la carpeta `starter`. Cada TODO está en el service y en el controller. Conforme los completes, la pantalla cobra vida.

1. TODO 1: Listar y filtrar
2. TODO 2: Ver uno
3. TODO 3: Crear
4. TODO 4: Editar
5. TODO 5: Eliminar

## Criterios de aceptación

- [ ] La tabla muestra 8 empleados al empezar
- [ ] Buscar "vega" deja solo a Elena
- [ ] Un formulario vacío muestra un error en cada campo
- [ ] Un correo repetido responde 409 y la pantalla lo explica
- [ ] Eliminar pide confirmación y responde 204

## Casos de prueba

| Petición | Resultado esperado |
|---|---|
| `GET /api/employees?search=elena` | 200 con 1 empleado |
| `POST` con cuerpo `{}` | 400 con errores por campo |
| `POST` con `ana.torres@example.com` | 409 |
| `GET /api/employees/999` | 404 |
| `DELETE` y luego `GET` del mismo id | 204 y 404 |

## Pistas

Intenta 10 minutos antes de abrir la siguiente.

<details><summary>Nivel 1: la idea</summary>

- Piensa la consulta en SQL antes de escribir C#.
- Un empleado que no existe no es un error del servidor: es un 404.
- ¿Quién debe impedir correos repetidos: la pantalla, la API o la base?

</details>

<details><summary>Nivel 2: la herramienta</summary>

- Empieza con `db.Employees.AsQueryable()` y agrega un `Where` solo si llegó el filtro.
- `SingleOrDefaultAsync` devuelve `null` si no encuentra nada.
- La restricción UNIQUE provoca `DbUpdateException` con un `SqlException` número 2601 o 2627.

</details>

<details><summary>Nivel 3: pseudocódigo</summary>

```text
query = todos los empleados
si hay texto:        query = query donde nombre, apellido o correo contiene texto
si hay departamento: query = query donde DepartmentId es ese departamento
devolver ToDto(query ordenada por apellido) como lista
```

</details>

## Preguntas de entrevista

- ¿Qué diferencia hay entre `IQueryable` y `List`?
- ¿Por qué se devuelve un DTO y no el modelo?
- ¿Cuándo se usa 201 y cuándo 200?

## Errores frecuentes

- Olvidar `await`: la respuesta sale vacía o falla.
- Llamar a `ToListAsync` antes de filtrar: trae toda la tabla a memoria.
- Olvidar `SaveChangesAsync`: no marca error, pero no guarda nada.
