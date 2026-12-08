-- 1,200 ventas ficticias de 2025. Salen de una fórmula: siempre son las mismas.
SET NOCOUNT ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Regions)
    INSERT dbo.Regions (Id, Name) VALUES (1, N'Norte'), (2, N'Centro'), (3, N'Occidente'), (4, N'Sur');

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
    INSERT dbo.Products (Id, Name, Price) VALUES
        (1, N'Cafetera', 1250), (2, N'Licuadora', 890), (3, N'Tostador', 540), (4, N'Plancha', 460),
        (5, N'Ventilador', 780), (6, N'Batidora', 690), (7, N'Parrilla', 980), (8, N'Hervidor', 420);

IF NOT EXISTS (SELECT 1 FROM dbo.Sales)
    INSERT dbo.Sales (Id, SaleDate, ProductId, RegionId, Quantity, UnitPrice)
    SELECT n.N, DATEADD(DAY, (n.N * 37 + n.N / 7) % 365, '2025-01-01'), p.Id,
           CASE WHEN n.N % 10 < 4 THEN 2 WHEN n.N % 10 < 7 THEN 1 WHEN n.N % 10 < 9 THEN 3 ELSE 4 END,
           -- Mayo, noviembre y diciembre venden más
           1 + (n.N * 7 + n.N / 11) % 5 + CASE WHEN MONTH(DATEADD(DAY, (n.N * 37 + n.N / 7) % 365, '2025-01-01')) IN (5, 11, 12) THEN 2 ELSE 0 END, p.Price
    FROM (SELECT TOP (1200) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS N
          FROM sys.all_objects a CROSS JOIN sys.all_objects b) n
    JOIN dbo.Products p ON p.Id = 1 + (n.N * n.N + n.N / 5) % 8;
GO
