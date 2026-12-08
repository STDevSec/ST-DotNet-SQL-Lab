IF OBJECT_ID('dbo.Customers') IS NULL
CREATE TABLE dbo.Customers (
    Id    INT IDENTITY CONSTRAINT PK_Customers PRIMARY KEY,
    Name  NVARCHAR(120) NOT NULL,
    Email NVARCHAR(120) NOT NULL CONSTRAINT UQ_Customers_Email UNIQUE
);
GO
IF OBJECT_ID('dbo.Products') IS NULL
CREATE TABLE dbo.Products (
    Id    INT IDENTITY CONSTRAINT PK_Products PRIMARY KEY,
    Name  NVARCHAR(120) NOT NULL CONSTRAINT UQ_Products_Name UNIQUE,
    Price DECIMAL(12,2) NOT NULL CONSTRAINT CK_Products_Price CHECK (Price > 0),
    Stock INT           NOT NULL CONSTRAINT CK_Products_Stock CHECK (Stock >= 0)
);
GO
IF OBJECT_ID('dbo.Orders') IS NULL
CREATE TABLE dbo.Orders (
    Id         INT IDENTITY CONSTRAINT PK_Orders PRIMARY KEY,
    CustomerId INT           NOT NULL CONSTRAINT FK_Orders_Customers REFERENCES dbo.Customers(Id),
    Status     VARCHAR(10)   NOT NULL CONSTRAINT CK_Orders_Status CHECK (Status IN ('CONFIRMED', 'CANCELLED')),
    Total      DECIMAL(14,2) NOT NULL,
    CreatedAt  DATETIME2(0)  NOT NULL CONSTRAINT DF_Orders_CreatedAt DEFAULT SYSUTCDATETIME(),
    INDEX IX_Orders_CustomerId (CustomerId)
);
GO
-- Tabla intermedia: un pedido tiene muchos productos y un producto está en muchos pedidos
IF OBJECT_ID('dbo.OrderItems') IS NULL
CREATE TABLE dbo.OrderItems (
    OrderId   INT           NOT NULL CONSTRAINT FK_OrderItems_Orders REFERENCES dbo.Orders(Id),
    ProductId INT           NOT NULL CONSTRAINT FK_OrderItems_Products REFERENCES dbo.Products(Id),
    Quantity  INT           NOT NULL CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    UnitPrice DECIMAL(12,2) NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderId, ProductId)
);
GO
