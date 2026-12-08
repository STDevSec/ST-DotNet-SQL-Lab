-- Datos ficticios. Solo se insertan si la tabla está vacía.
SET NOCOUNT ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Departments)
    INSERT dbo.Departments (Name) VALUES (N'Administración'), (N'Ventas'), (N'Tecnología'), (N'Almacén');

IF NOT EXISTS (SELECT 1 FROM dbo.Employees)
    INSERT dbo.Employees (FirstName, LastName, Email, DepartmentId, Salary, HireDate, IsActive)
    SELECT v.FirstName, v.LastName, v.Email, d.Id, v.Salary, v.HireDate, v.IsActive
    FROM (VALUES
        (N'Ana',     N'Torres',   N'ana.torres@example.com',     N'Administración', 18500, '2021-03-15', 1),
        (N'Luis',    N'Méndez',   N'luis.mendez@example.com',    N'Ventas',         14200, '2022-07-01', 1),
        (N'Carla',   N'Ríos',     N'carla.rios@example.com',     N'Tecnología',     27800, '2020-01-20', 1),
        (N'Jorge',   N'Salas',    N'jorge.salas@example.com',    N'Almacén',        11900, '2023-02-13', 1),
        (N'Elena',   N'Vega',     N'elena.vega@example.com',     N'Tecnología',     31500, '2019-09-02', 1),
        (N'Mario',   N'Núñez',    N'mario.nunez@example.com',    N'Ventas',         13800, '2024-05-06', 1),
        (N'Patricia',N'León',     N'patricia.leon@example.com',  N'Ventas',         16900, '2018-11-12', 0),
        (N'Raúl',    N'Campos',   N'raul.campos@example.com',    N'Almacén',        12400, '2021-08-23', 1)
    ) v (FirstName, LastName, Email, Department, Salary, HireDate, IsActive)
    JOIN dbo.Departments d ON d.Name = v.Department
    ORDER BY v.Email;
GO
