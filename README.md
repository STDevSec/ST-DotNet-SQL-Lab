# ST-DotNet-SQL-Lab

Laboratorio práctico de **.NET 10 y SQL Server 2022**. Las pantallas y las bases de datos ya están hechas; tú programas el backend y ves cómo todo empieza a funcionar.

![Portal del laboratorio](docs/images/portal.png)

**Objetivo académico:** que puedas construir una API real, conectarla a SQL Server y explicar cómo funciona, por ejemplo en una entrevista técnica.

**Para quién es:** personas que conocen las bases de programación y empiezan con .NET. También para instructores que vienen de otra tecnología, como Java.

**Características**

- Cuatro ejercicios de dificultad creciente, con pistas en tres niveles.
- Cada pantalla dice si tu backend está apagado, incompleto o funcionando. Nunca muestra datos falsos.
- Funciona en Windows y Linux, con cualquier editor.
- 40 pruebas automáticas contra SQL Server real.

**Tecnologías:** C#, ASP.NET Core, Entity Framework Core, Dapper, SQL Server, Docker, xUnit, y HTML, CSS y JavaScript sin frameworks.

## Ejercicios

| # | Ejercicio | Aprendes | Nivel | Pantalla | API |
|---|---|---|---|---|---|
| 01 | [Empleados](exercises/01-employees/README.md) | CRUD con EF Core | Básico | `/01-employees/` | 5001 |
| 02 | [Inventario](exercises/02-inventory/README.md) | Filtros, paginación y stock | Intermedio | `/02-inventory/` | 5002 |
| 03 | [Pedidos](exercises/03-orders/README.md) | Transacciones y concurrencia con Dapper | Avanzado | `/03-orders/` | 5003 |
| 04 | [Reportes](exercises/04-reports/README.md) | Procedimientos, agrupaciones y gráficas | Intermedio | `/04-reports/` | 5004 |

## Arquitectura

```mermaid
flowchart LR
    N[Navegador] -->|localhost:8080| W[Pantallas<br/>nginx en Docker]
    N -->|localhost:5001 a 5004| A[Tu API<br/>dotnet run]
    A -->|localhost:1433| S[(SQL Server<br/>en Docker)]
    I[db-init] -->|crea bases y datos| S
```

## Requisitos

| | Mínimo | Recomendado |
|---|---|---|
| RAM | 4 GB en Linux, 8 GB en Windows | 8 GB en Linux, 16 GB en Windows |
| CPU | x86-64, 2 núcleos | 4 núcleos |
| Disco | 10 GB libres | 20 GB libres |

Instala [Git](https://git-scm.com/downloads), el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) y Docker ([Desktop](https://www.docker.com/products/docker-desktop/) o [Engine](https://docs.docker.com/engine/install/)). Guías paso a paso: **[Windows](docs/setup-windows.md)** · **[Linux](docs/setup-linux.md)**.

En procesadores ARM, SQL Server necesita otro equipo: [ve cómo](docs/troubleshooting.md#arquitectura-de-cpu).

## Quick Start

**Linux (Bash)**

```bash
git clone https://github.com/STDevSec/ST-DotNet-SQL-Lab.git
cd ST-DotNet-SQL-Lab
./scripts/setup.sh          # crea .env con contraseñas aleatorias
docker compose up -d
docker compose ps -a        # sqlserver "healthy" y db-init "Exited (0)"
./scripts/run.sh 01
```

**Windows (PowerShell)**

```powershell
git clone https://github.com/STDevSec/ST-DotNet-SQL-Lab.git
cd ST-DotNet-SQL-Lab
Set-ExecutionPolicy -Scope Process Bypass
./scripts/setup.ps1
docker compose up -d
docker compose ps -a
./scripts/run.ps1 01
```

Abre:

- Portal: <http://localhost:8080>
- Ejercicio: <http://localhost:8080/01-employees/>
- Swagger: <http://localhost:5001/swagger>

Verás "Endpoint pendiente de implementar". Ahí empieza tu trabajo, en `exercises/01-employees/starter`.

> Docker Compose lee `.env`, pero .NET no. Por eso `scripts/run` arma la cadena de conexión. Para usar `dotnet run` directo, mira [la cadena de conexión](docs/dotnet-cli.md#la-cadena-de-conexión).

## Docker y SQL Server

| Comando | Qué hace |
|---|---|
| `docker compose up -d` | Enciende todo. Repetirlo no duplica datos |
| `docker compose ps -a` | Muestra el estado |
| `docker compose logs db-init` | Muestra cómo se crearon las bases |
| `docker compose down` | Apaga y **conserva** los datos |
| `./scripts/reset.sh 02` · `./scripts/reset.ps1 02` | Recrea un ejercicio |
| `./scripts/reset.sh all` · `./scripts/reset.ps1 all` | Recrea los cuatro |

> **Cuidado:** `docker compose down -v` borra el volumen y todos los datos. No se puede deshacer.

Cada API usa su propio usuario con permisos limitados; `sa` queda solo para administración. SQL Server Developer Edition es exclusivamente para desarrollo, pruebas y capacitación.

## Herramientas de desarrollo recomendadas

| | [VS Code](https://code.visualstudio.com/) **(recomendado)** | [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/) | [JetBrains Rider](https://www.jetbrains.com/rider/) | [Neovim](https://neovim.io/) + .NET CLI |
|---|---|---|---|---|
| Sistemas | Windows, Linux, macOS | Windows | Windows, Linux, macOS | Windows, Linux, macOS |
| Licencia | Gratis | Gratis para personas, educación, código abierto y equipos pequeños, con límites | Gratis para uso no comercial; de pago para uso comercial | Gratis, código abierto |
| Recursos | Bajo a medio | Alto | Alto | Muy bajo |
| Ventajas | Ligero y flexible | Muy completo para .NET | Excelente para refactorizar | Rápido, todo con teclado |
| Desventajas | Requiere extensiones | Pesado, solo Windows | Consume memoria | Hay que configurarlo |
| Dificultad | Baja | Media | Media | Alta |
| Uso profesional | Muy común | Muy común en empresas con Windows | Común en equipos .NET | Minoritario |

**Visual Studio y Visual Studio Code no son lo mismo.** Visual Studio es un entorno completo para Windows. VS Code es un editor ligero al que le agregas extensiones. Las licencias de Community y Rider dependen de cómo los uses; revisa sus condiciones.

**Extensiones de VS Code.** Ninguna es obligatoria: todo funciona desde la terminal.

| Extensión | Para qué | |
|---|---|---|
| `ms-dotnettools.csharp` | Autocompletar y depurar C# | Muy recomendada |
| `ms-dotnettools.csdevkit` | Explorar soluciones y pruebas; licencia similar a Visual Studio Community | Opcional |
| `ms-mssql.mssql` | Consultar SQL Server | Opcional |
| `humao.rest-client` | Ejecutar los archivos `.http` | Opcional |
| `ms-azuretools.vscode-containers` | Ver contenedores | Opcional |

Comandos de .NET y depuración: [guía de la CLI](docs/dotnet-cli.md).

## Clientes de base de datos recomendados

Usa **[DBeaver Community](docs/database-clients/dbeaver.md)**, o la **[extensión MSSQL](docs/database-clients/vscode-mssql.md)** si prefieres no salir de VS Code. También hay guías para [SSMS](docs/database-clients/ssms.md), [HeidiSQL](docs/database-clients/heidisql.md) y [sqlcmd](docs/database-clients/sqlcmd.md). [Tabla comparativa y datos de conexión](docs/database-clients/README.md).

## Capturas

| Empleados | Inventario |
|---|---|
| ![Empleados](docs/images/01-employees.png) | ![Inventario](docs/images/02-inventory.png) |

| Pedidos | Reportes |
|---|---|
| ![Pedidos](docs/images/03-orders.png) | ![Reportes](docs/images/04-reports.png) |

Así se ve antes de programar:

![Endpoint pendiente](docs/images/starter-pending.png)

## Estructura

```text
db/            Esquema, datos y permisos de cada base
docs/          Guías para estudiantes e instructores
exercises/     Por ejercicio: README, API-CONTRACT.md, requests.http, starter/ y solution/
frontend/      Las cuatro pantallas y el portal
scripts/       setup, run, reset y package-student (.sh y .ps1)
tests/         Pruebas automáticas
```

- **Starter:** compila, pero sus endpoints responden 501 hasta que los programes.
- **Solution:** la referencia completa. Intenta primero sin verla.

## Aprende más

- [Fundamentos de .NET](docs/dotnet-fundamentals.md)
- [Fundamentos de SQL Server](docs/sql-fundamentals.md)
- [Solución de problemas](docs/troubleshooting.md)

**Instructores:** [guía](docs/instructor-guide.md) · [rúbrica](docs/rubric.md) · [preguntas y simulación de entrevista](docs/interview-questions.md). Para entregar el material sin respuestas: `./scripts/package-student.sh` o `./scripts/package-student.ps1`.

## Pruebas

Con SQL Server encendido:

```bash
dotnet test Solutions.slnx
```

Cada grupo crea su propia base temporal y la borra al final: no toca tus datos. Usan el `sa` de `.env`, o la conexión que pongas en `LAB_TEST_CONNECTION`.

## Seguridad

- `.env` no se sube a Git. No uses contraseñas reales.
- SQL Server y las pantallas solo escuchan en `localhost`.
- Consultas siempre con parámetros; las pantallas no interpretan HTML que venga de la API.
- Los datos son ficticios.
- **Solo para desarrollo:** `TrustServerCertificate=True`, HTTP sin cifrar, Swagger abierto y APIs sin inicio de sesión. No lo publiques así.

## Contribuciones

Abre un issue con tu idea o error. Para un cambio: crea una rama, ejecuta `dotnet test Solutions.slnx` y envía un pull request. Si cambias una solución, revisa su Starter y su contrato.

## Licencia

[MIT](LICENSE). SQL Server y las demás herramientas tienen su propia licencia.

## STDevSec

Desarrollo de software, infraestructura y capacitación. [github.com/STDevSec](https://github.com/STDevSec)
