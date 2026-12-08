# sqlcmd: la terminal

## 1. Instalar

**Sin instalar nada:** ya viene en el contenedor, en `/opt/mssql-tools18/bin/sqlcmd`.

**En tu equipo:** `winget install sqlcmd` en Windows. En Linux sigue la [guía oficial](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-download-install).

## 2 a 8. Conectarte

Desde el contenedor, con cualquier terminal. Te pedirá la contraseña (`LAB_APP_PASSWORD`):

```bash
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U employees_app -d EmployeesDB -C
```

Desde tu equipo:

```bash
sqlcmd -S localhost,1433 -U employees_app -d EmployeesDB -C
```

- `-S` servidor y puerto, con coma. `-U` usuario de SQL Server. `-d` base. `-C` confía en el certificado local.
- No uses `-P`: la contraseña quedaría en el historial.
- Para no escribirla cada vez, solo en esa ventana: `read -rs SQLCMDPASSWORD && export SQLCMDPASSWORD` (Bash) o `$env:SQLCMDPASSWORD = Read-Host` (PowerShell).

Si aparece `1>`, estás dentro.

## 9 a 11. Explorar y consultar

```sql
SELECT @@VERSION;                      -- verificar la conexión
GO
SELECT name FROM sys.databases;        -- listar bases
GO
USE EmployeesDB;                       -- elegir una
GO
SELECT name FROM sys.tables;           -- listar tablas
GO
SELECT * FROM Employees;               -- ver registros
GO
SELECT name, OBJECT_NAME(parent_object_id) AS tabla,
       OBJECT_NAME(referenced_object_id) AS apunta_a
FROM sys.foreign_keys;                 -- ver relaciones
GO
EXIT
```

`GO` no es T-SQL: le dice a la herramienta "envía lo que escribí hasta aquí". Por eso no funciona dentro de C#.

¿La tabla se ve desordenada? Agrega `-y 25 -Y 25` al comando.

## 12. Ejecutar un script

```bash
sqlcmd -S localhost,1433 -U employees_app -d EmployeesDB -C -i consulta.sql
```

Con el contenedor, en Bash:

```bash
docker compose exec -T -e SQLCMDPASSWORD sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U employees_app -d EmployeesDB -C < consulta.sql
```

En PowerShell:

```powershell
Get-Content consulta.sql | docker compose exec -T -e SQLCMDPASSWORD sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U employees_app -d EmployeesDB -C
```

## 13. Errores comunes

- `Login failed`: revisa usuario y contraseña.
- `certificate verify failed`: falta `-C`.
- No pasa nada al escribir: falta `GO`.
- `The user does not have permission`: el usuario de la app no puede crear ni borrar tablas. Es intencional.
