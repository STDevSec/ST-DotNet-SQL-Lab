# HeidiSQL

1. **Instalar:** Descárgalo de [heidisql.com](https://www.heidisql.com/download.php). Es una opción ligera, sobre todo para Windows.
2. **Crear la conexión:** Presiona **Nueva** en el administrador de sesiones.
3. **Host y puerto:** Tipo de red: **Microsoft SQL Server (TCP/IP)**. Host `localhost`, puerto `1433`.
4. **Autenticación:** No marques autenticación de Windows.
5. **Usuario y contraseña:** Usuario `employees_app`. Contraseña: el valor de `LAB_APP_PASSWORD` en tu `.env`.
6. **Base de datos:** En **Bases de datos** escribe la base. Para el ejercicio 01: `EmployeesDB`.
7. **Certificado:** Elige el proveedor **MSOLEDBSQL** más reciente. Si rechaza el certificado, usa DBeaver.
8. **Probar la conexión:** Presiona **Abrir**.
9. **Explorar tablas:** Abre la base en el panel izquierdo.
10. **Ejecutar un SELECT:** En la pestaña **Consulta** escribe y presiona `F9`. Prueba con `SELECT * FROM Employees;`
11. **Ver resultados:** Aparecen debajo de la consulta.
12. **Ejecutar un script:** **Archivo → Cargar archivo SQL** y presiona `F9`.
13. **Errores comunes:**
    - `Login failed`: revisa usuario, contraseña y base.
    - `certificate chain`: falta el paso 7.
    - `network-related error`: ejecuta `docker compose ps`; `sqlserver` debe decir `healthy`.

Más casos en [solución de problemas](../troubleshooting.md).
