# SQL Server para VS Code

1. **Instalar:** En VS Code, abre Extensiones e instala `ms-mssql.mssql`.
2. **Crear la conexión:** Abre el panel **SQL Server** y presiona **Add Connection**.
3. **Host y puerto:** En Server name escribe `localhost,1433` (con coma).
4. **Autenticación:** En Authentication type elige **SQL Login**.
5. **Usuario y contraseña:** Usuario `employees_app`. Contraseña: el valor de `LAB_APP_PASSWORD` en tu `.env`.
6. **Base de datos:** En Database name escribe la base. Para el ejercicio 01: `EmployeesDB`.
7. **Certificado:** Marca **Trust server certificate**.
8. **Probar la conexión:** Presiona **Connect**; un punto verde indica que funcionó.
9. **Explorar tablas:** Abre la conexión → **Tables**.
10. **Ejecutar un SELECT:** Clic derecho → **New Query**, escribe y presiona `Ctrl+Shift+E`. Prueba con `SELECT * FROM Employees;`
11. **Ver resultados:** Se abren en el panel **Query Results**.
12. **Ejecutar un script:** Abre el `.sql`, elige la conexión y presiona `Ctrl+Shift+E`.
13. **Errores comunes:**
    - `Login failed`: revisa usuario, contraseña y base.
    - `certificate chain`: falta el paso 7.
    - `network-related error`: ejecuta `docker compose ps`; `sqlserver` debe decir `healthy`.

Más casos en [solución de problemas](../troubleshooting.md).
