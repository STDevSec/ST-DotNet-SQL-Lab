-- Datos ficticios. Solo se insertan si la tabla está vacía.
SET NOCOUNT ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
    INSERT dbo.Categories (Name) VALUES (N'Papelería'), (N'Cómputo'), (N'Limpieza'), (N'Cafetería');

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT dbo.Products (Sku, Name, CategoryId, Price, Stock, MinStock)
    SELECT v.Sku, v.Name, c.Id, v.Price, v.Stock, v.MinStock
    FROM (VALUES
        (N'PAP-001', N'Cuaderno profesional',     N'Papelería',  48.00, 120, 30),
        (N'PAP-002', N'Caja de bolígrafos',       N'Papelería',  65.50,  18, 20),
        (N'PAP-003', N'Paquete de hojas carta',   N'Papelería', 112.00,  75, 25),
        (N'PAP-004', N'Marcador para pizarrón',   N'Papelería',  24.90,  40, 15),
        (N'COM-001', N'Teclado USB',              N'Cómputo',   249.00,  22, 10),
        (N'COM-002', N'Mouse inalámbrico',        N'Cómputo',   189.00,   6, 10),
        (N'COM-003', N'Memoria USB 64 GB',        N'Cómputo',   145.00,  33, 12),
        (N'COM-004', N'Cable HDMI 2 m',           N'Cómputo',    99.00,   0,  8),
        (N'LIM-001', N'Jabón líquido 1 L',        N'Limpieza',   42.00,  28, 10),
        (N'LIM-002', N'Toallas de papel',         N'Limpieza',   37.50,  60, 20),
        (N'LIM-003', N'Gel antibacterial 500 ml', N'Limpieza',   55.00,   9, 12),
        (N'CAF-001', N'Café molido 1 kg',         N'Cafetería', 210.00,  14,  6),
        (N'CAF-002', N'Azúcar 2 kg',              N'Cafetería',  58.00,  11,  5),
        (N'CAF-003', N'Vasos de papel',           N'Cafetería',  72.00,   4, 10)
    ) v (Sku, Name, Category, Price, Stock, MinStock)
    JOIN dbo.Categories c ON c.Name = v.Category
    ORDER BY v.Sku;

    INSERT dbo.StockMovements (ProductId, Type, Quantity, Reason, CreatedAt)
    SELECT Id, 'IN', Stock, N'Inventario inicial', '2025-01-02T09:00:00'
    FROM dbo.Products WHERE Stock > 0 ORDER BY Id;
END;
GO
