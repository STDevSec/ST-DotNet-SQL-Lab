# Clientes de base de datos

| Herramienta | Sistemas | Licencia | Recursos | Facilidad | Capacidades | Uso en empresas |
|---|---|---|---|---|---|---|
| [DBeaver Community](dbeaver.md) **(recomendado)** | Windows, Linux, macOS | Gratis, Apache 2.0 | Medio | Alta | Muchos motores, diagramas, exportar | Común en equipos con varias bases |
| [SQL Server para VS Code](vscode-mssql.md) | Windows, Linux, macOS | Gratis | Bajo si ya usas VS Code | Alta | Consultas sin salir del editor | Común entre desarrolladores |
| [SSMS](ssms.md) | Windows | Gratis | Alto | Media | Administración completa | Estándar para administrar SQL Server |
| [HeidiSQL](heidisql.md) | Sobre todo Windows | Gratis, GPL | Bajo | Alta | Consultas y edición rápidas | Equipos pequeños |
| [sqlcmd](sqlcmd.md) | Windows, Linux, macOS | Gratis | Muy bajo | Media | Terminal y automatización | Scripts y servidores |

Azure Data Studio fue retirado por Microsoft; no lo uses para empezar.

## Datos de conexión

| Campo | Valor |
|---|---|
| Host | `localhost` |
| Puerto | `1433`, o tu `MSSQL_PORT` |
| Autenticación | SQL Server Authentication |
| Contraseña | `LAB_APP_PASSWORD` de tu `.env` |

| Ejercicio | Base | Usuario |
|---|---|---|
| 01 | EmployeesDB | employees_app |
| 02 | InventoryDB | inventory_app |
| 03 | OrdersDB | orders_app |
| 04 | ReportsDB | reports_app (solo lectura) |

**¿Y `sa`?** Es el administrador: puede borrar todo. Úsalo solo para tareas administrativas, con `MSSQL_SA_PASSWORD`. La aplicación nunca se conecta con `sa`.

**¿Por qué confiar en el certificado?** SQL Server crea uno propio que nadie más avala. Aquí la conexión no sale de tu equipo, así que aceptarlo es razonable. En producción no: con `TrustServerCertificate=True` alguien podría hacerse pasar por tu servidor. Ahí se instala un certificado válido.
