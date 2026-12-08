# Fundamentos de SQL Server

Una base de datos relacional guarda información en tablas que se conectan entre sí. Los ejemplos usan las bases del laboratorio; cada bloque dice cuál.

## Tablas

- **Tabla:** lista de cosas del mismo tipo, como `Employees`.
- **Fila:** una de esas cosas. **Columna:** un dato de ella, como `Email`.
- **Tipos comunes:** `INT` enteros, `DECIMAL(12,2)` dinero, `NVARCHAR(60)` texto con acentos, `DATE` fecha, `DATETIME2` fecha y hora, `BIT` sí o no.

## Llaves y reglas

- **Primary Key:** identifica cada fila; no se repite.
- **Foreign Key:** apunta a otra tabla. No deja registrar un departamento que no existe.
- **Constraints:** reglas que la base siempre cumple: `NOT NULL`, `UNIQUE`, `CHECK (Salary > 0)`, `DEFAULT`.
- **Índice:** como el de un libro: encuentra rápido sin leer todo. Cuesta espacio y hace un poco más lentas las escrituras.

## Relaciones

| Tipo | Ejemplo |
|---|---|
| Uno a uno | Un empleado y su expediente (no está en el laboratorio) |
| Uno a muchos | Un departamento tiene muchos empleados |
| Muchos a muchos | Un pedido tiene muchos productos y un producto está en muchos pedidos; se unen con `OrderItems` |

## Consultar

```sql
USE EmployeesDB;
GO
SELECT FirstName, LastName, Salary
FROM Employees
WHERE IsActive = 1
ORDER BY Salary DESC;
```

## Cambiar datos

```sql
INSERT INTO Departments (Name) VALUES (N'Compras');

UPDATE Employees SET Salary = 15000 WHERE Id = 2;

DELETE FROM Departments WHERE Name = N'Compras';
```

> **Cuidado:** `UPDATE` o `DELETE` sin `WHERE` afecta **todas** las filas. Primero haz un `SELECT` con el mismo `WHERE`. ¿Ya pasó? Recupera el ejercicio con `scripts/reset`.

## Unir tablas

```sql
-- INNER JOIN: solo lo que coincide en ambas
SELECT e.FirstName, d.Name AS Department
FROM Employees e
INNER JOIN Departments d ON d.Id = e.DepartmentId;

-- LEFT JOIN: todos los departamentos, aunque no tengan empleados
SELECT d.Name, COUNT(e.Id) AS People
FROM Departments d
LEFT JOIN Employees e ON e.DepartmentId = d.Id
GROUP BY d.Name;
```

## Resumir

```sql
USE ReportsDB;
GO
SELECT RegionId,
       COUNT(*)                  AS Sales,
       SUM(Quantity * UnitPrice) AS Revenue,
       AVG(Quantity * UnitPrice) AS AverageTicket
FROM Sales
WHERE SaleDate >= '2025-06-01'            -- filtra filas, antes de agrupar
GROUP BY RegionId
HAVING SUM(Quantity * UnitPrice) > 100000 -- filtra grupos, después de agrupar
ORDER BY Revenue DESC;
```

## Transacciones

Varios cambios que cuentan como uno: o todos o ninguno.

```sql
USE InventoryDB;
GO
BEGIN TRANSACTION;
UPDATE Products SET Stock = Stock - 2 WHERE Id = 1 AND Stock >= 2;
INSERT INTO StockMovements (ProductId, Type, Quantity, Reason, CreatedAt)
VALUES (1, 'OUT', 2, N'Práctica', SYSUTCDATETIME());
ROLLBACK;   -- deshace todo. COMMIT lo guardaría.
```

## Procedimientos almacenados

Consultas guardadas en la base, con nombre y parámetros.

```sql
USE ReportsDB;
GO
EXEC dbo.GetSalesSummary @From = '2025-01-01', @To = '2025-03-31';
```

## Inyección SQL

Pasa cuando pegas texto del usuario dentro del SQL.

```csharp
// MAL: si search es  ' OR 1=1 --  devuelve toda la tabla
var sql = "SELECT * FROM Employees WHERE Email = '" + search + "'";

// BIEN: el valor viaja aparte y nunca se ejecuta
await db.QueryAsync<Employee>("SELECT * FROM Employees WHERE Email = @search", new { search });
```

EF Core usa parámetros en LINQ automáticamente. Además, los usuarios de este laboratorio no pueden borrar tablas: si algo sale mal, el daño es menor.
