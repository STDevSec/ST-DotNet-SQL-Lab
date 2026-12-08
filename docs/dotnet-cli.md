# Comandos de .NET

Todo el laboratorio funciona desde la terminal, sin importar tu editor.

| Comando | Qué hace | Cuándo usarlo |
|---|---|---|
| `dotnet --version` | Muestra la versión del SDK | Para confirmar que tienes la 10 |
| `dotnet --info` | Muestra SDKs, runtimes y sistema | Cuando algo no compila por versión |
| `dotnet restore` | Descarga los paquetes NuGet | Al clonar; `build` y `run` también lo hacen |
| `dotnet build` | Compila | Para ver errores sin ejecutar |
| `dotnet run` | Compila y ejecuta | Para encender la API |
| `dotnet watch run` | Ejecuta y recarga al guardar | Mientras programas |
| `dotnet test` | Ejecuta las pruebas | Antes de entregar |
| `dotnet clean` | Borra lo compilado | Si la compilación se comporta raro |

Desde la raíz hay dos soluciones, así que indica cuál:

```bash
dotnet build Starters.slnx     # los cuatro proyectos del estudiante
dotnet test Solutions.slnx     # soluciones y pruebas
```

El formato `.slnx` requiere el SDK 9.0.200 o posterior, o Visual Studio 2022 17.13 o posterior. .NET 10 necesita Visual Studio 2026.

## La cadena de conexión

Docker Compose lee `.env`, pero **.NET no**. Tienes tres opciones:

1. **Recomendada:** `./scripts/run.sh 01` o `./scripts/run.ps1 01`. Lee `.env` por ti.
2. **User Secrets**, útil para depurar con breakpoints. Se guarda fuera del repositorio:

   ```bash
   cd exercises/01-employees/starter
   dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=EmployeesDB;User Id=employees_app;Password=TU_LAB_APP_PASSWORD;TrustServerCertificate=True"
   dotnet run
   ```

3. **Variable de entorno**, solo para esa terminal:

   ```bash
   export ConnectionStrings__Default="Server=localhost,1433;..."     # Bash
   ```

   ```powershell
   $env:ConnectionStrings__Default = "Server=localhost,1433;..."     # PowerShell
   ```

| Ejercicio | Base | Usuario | Puerto de la API |
|---|---|---|---|
| 01 | EmployeesDB | employees_app | 5001 |
| 02 | InventoryDB | inventory_app | 5002 |
| 03 | OrdersDB | orders_app | 5003 |
| 04 | ReportsDB | reports_app | 5004 |

## Depurar en VS Code

1. Guarda la conexión con User Secrets (opción 2).
2. Haz clic a la izquierda de una línea para poner un breakpoint.
3. Abre **Ejecutar y depurar**, elige `01 Starter` y presiona F5.
