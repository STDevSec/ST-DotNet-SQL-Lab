IF OBJECT_ID('dbo.Categories') IS NULL
CREATE TABLE dbo.Categories (
    Id   INT IDENTITY CONSTRAINT PK_Categories PRIMARY KEY,
    Name NVARCHAR(80) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);
GO
IF OBJECT_ID('dbo.Products') IS NULL
CREATE TABLE dbo.Products (
    Id         INT IDENTITY CONSTRAINT PK_Products PRIMARY KEY,
    Sku        NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Products_Sku UNIQUE,
    Name       NVARCHAR(120) NOT NULL,
    CategoryId INT           NOT NULL CONSTRAINT FK_Products_Categories REFERENCES dbo.Categories(Id),
    Price      DECIMAL(12,2) NOT NULL CONSTRAINT CK_Products_Price CHECK (Price > 0),
    Stock      INT           NOT NULL CONSTRAINT DF_Products_Stock DEFAULT 0 CONSTRAINT CK_Products_Stock CHECK (Stock >= 0),
    MinStock   INT           NOT NULL CONSTRAINT CK_Products_MinStock CHECK (MinStock >= 0),
    INDEX IX_Products_CategoryId (CategoryId)
);
GO
IF OBJECT_ID('dbo.StockMovements') IS NULL
CREATE TABLE dbo.StockMovements (
    Id        INT IDENTITY CONSTRAINT PK_StockMovements PRIMARY KEY,
    ProductId INT           NOT NULL CONSTRAINT FK_StockMovements_Products REFERENCES dbo.Products(Id),
    Type      VARCHAR(3)    NOT NULL CONSTRAINT CK_StockMovements_Type CHECK (Type IN ('IN', 'OUT')),
    Quantity  INT           NOT NULL CONSTRAINT CK_StockMovements_Quantity CHECK (Quantity > 0),
    Reason    NVARCHAR(200) NOT NULL,
    CreatedAt DATETIME2(0)  NOT NULL,
    INDEX IX_StockMovements_ProductId (ProductId)
);
GO
