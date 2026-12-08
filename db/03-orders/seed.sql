-- Datos ficticios. Solo se insertan si la tabla está vacía.
SET NOCOUNT ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
    INSERT dbo.Customers (Name, Email) VALUES
        (N'Fonda Doña Lupita',  N'lupita@example.com'),
        (N'Cafetería La Plaza', N'plaza@example.com'),
        (N'Comedor San Juan',   N'sanjuan@example.com');

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
    INSERT dbo.Products (Name, Price, Stock) VALUES
        (N'Arroz 1 kg',        32.00, 80),
        (N'Frijol 1 kg',       41.50, 60),
        (N'Aceite 1 L',        48.00, 35),
        (N'Café molido 1 kg', 210.00, 12),
        (N'Olla de 20 L',     890.00,  1);

IF NOT EXISTS (SELECT 1 FROM dbo.Orders)
BEGIN
    INSERT dbo.Orders (CustomerId, Status, Total, CreatedAt)
    SELECT Id, 'CONFIRMED', 233.50, '2025-02-10T15:30:00' FROM dbo.Customers WHERE Email = N'lupita@example.com';

    INSERT dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
    SELECT SCOPE_IDENTITY(), p.Id, v.Quantity, p.Price
    FROM (VALUES (N'Arroz 1 kg', 6), (N'Frijol 1 kg', 1)) v (Name, Quantity)
    JOIN dbo.Products p ON p.Name = v.Name;
END;
GO
