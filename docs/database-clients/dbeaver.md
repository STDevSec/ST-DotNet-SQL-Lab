# DBeaver Community

1. **Instalar:** Descárgalo de [dbeaver.io](https://dbeaver.io/download/) (Windows, Linux y macOS).
2. **Crear la conexión:** **Base de datos → Nueva conexión → SQL Server**. Acepta descargar el driver.
3. **Host y puerto:** Escribe `localhost` en Host y `1433` en Puerto.
4. **Autenticación:** En **Autenticación** elige **SQL Server Authentication**.
5. **Usuario y contraseña:** Usuario `employees_app`. Contraseña: el valor de `LAB_APP_PASSWORD` en tu `.env`.
6. **Base de datos:** En **Database/Schema** escribe la base. Para el ejercicio 01: `EmployeesDB`.
7. **Certificado:** Marca **Trust server certificate**.
8. **Probar la conexión:** Presiona **Probar conexión**.
9. **Explorar tablas:** Abre la conexión → la base → **Schemas → dbo → Tables**.
10. **Ejecutar un SELECT:** Abre un editor con `Ctrl+]`, escribe la consulta y presiona `Ctrl+Enter`. Prueba con `SELECT * FROM Employees;`
11. **Ver resultados:** Aparecen abajo, en la pestaña de resultados.
12. **Ejecutar un script:** **Archivo → Abrir**, elige el `.sql` y presiona `Alt+X`.
13. **Errores comunes:**
    - `Login failed`: revisa usuario, contraseña y base.
    - `certificate chain`: falta el paso 7.
    - `network-related error`: ejecuta `docker compose ps`; `sqlserver` debe decir `healthy`.

Más casos en [solución de problemas](../troubleshooting.md).
