# SQL Server Management Studio (SSMS)

1. **Instalar:** Solo Windows. Descárgalo de [Microsoft](https://learn.microsoft.com/ssms/install/install).
2. **Crear la conexión:** Al abrir aparece **Conectar al servidor**.
3. **Host y puerto:** En Nombre del servidor escribe `localhost,1433` (con coma).
4. **Autenticación:** En Autenticación elige **Autenticación de SQL Server**.
5. **Usuario y contraseña:** Usuario `employees_app`. Contraseña: el valor de `LAB_APP_PASSWORD` en tu `.env`.
6. **Base de datos:** En **Opciones → Propiedades de conexión** escribe la base. Para el ejercicio 01: `EmployeesDB`.
7. **Certificado:** Marca **Confiar en certificado de servidor**.
8. **Probar la conexión:** Presiona **Conectar**.
9. **Explorar tablas:** En el Explorador de objetos: **Bases de datos → la base → Tablas**.
10. **Ejecutar un SELECT:** Presiona **Nueva consulta**, escribe y presiona `F5`. Prueba con `SELECT * FROM Employees;`
11. **Ver resultados:** Aparecen abajo, en **Resultados**.
12. **Ejecutar un script:** **Archivo → Abrir → Archivo**, elige el `.sql` y presiona `F5`.
13. **Errores comunes:**
    - `Login failed`: revisa usuario, contraseña y base.
    - `certificate chain`: falta el paso 7.
    - `network-related error`: ejecuta `docker compose ps`; `sqlserver` debe decir `healthy`.

Más casos en [solución de problemas](../troubleshooting.md).
