IF OBJECT_ID('dbo.Regions') IS NULL
CREATE TABLE dbo.Regions (
    Id   INT NOT NULL CONSTRAINT PK_Regions PRIMARY KEY,
    Name NVARCHAR(60) NOT NULL CONSTRAINT UQ_Regions_Name UNIQUE
);
GO
IF OBJECT_ID('dbo.Products') IS NULL
CREATE TABLE dbo.Products (
    Id       INT NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Name     NVARCHAR(120) NOT NULL CONSTRAINT UQ_Products_Name UNIQUE,
    Price    DECIMAL(12,2) NOT NULL
);
GO
IF OBJECT_ID('dbo.Sales') IS NULL
CREATE TABLE dbo.Sales (
    Id        INT           NOT NULL CONSTRAINT PK_Sales PRIMARY KEY,
    SaleDate  DATE          NOT NULL,
    ProductId INT           NOT NULL CONSTRAINT FK_Sales_Products REFERENCES dbo.Products(Id),
    RegionId  INT           NOT NULL CONSTRAINT FK_Sales_Regions REFERENCES dbo.Regions(Id),
    Quantity  INT           NOT NULL CONSTRAINT CK_Sales_Quantity CHECK (Quantity > 0),
    UnitPrice DECIMAL(12,2) NOT NULL,
    INDEX IX_Sales_SaleDate (SaleDate) INCLUDE (ProductId, RegionId, Quantity, UnitPrice)
);
GO
-- Un parámetro en NULL significa "sin ese filtro"
CREATE OR ALTER PROCEDURE dbo.GetSalesSummary @From DATE = NULL, @To DATE = NULL, @RegionId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISNULL(SUM(Quantity * UnitPrice), 0) AS TotalRevenue,
           ISNULL(SUM(Quantity), 0)             AS TotalUnits,
           COUNT(*)                             AS SalesCount,
           CAST(ISNULL(AVG(Quantity * UnitPrice), 0) AS DECIMAL(14,2)) AS AverageTicket
    FROM dbo.Sales
    WHERE (@From IS NULL OR SaleDate >= @From)
      AND (@To IS NULL OR SaleDate <= @To)
      AND (@RegionId IS NULL OR RegionId = @RegionId);
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetMonthlySales @From DATE = NULL, @To DATE = NULL, @RegionId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CONVERT(CHAR(7), SaleDate, 126) AS Month,
           SUM(Quantity * UnitPrice)       AS Revenue,
           SUM(Quantity)                   AS Units
    FROM dbo.Sales
    WHERE (@From IS NULL OR SaleDate >= @From)
      AND (@To IS NULL OR SaleDate <= @To)
      AND (@RegionId IS NULL OR RegionId = @RegionId)
    GROUP BY CONVERT(CHAR(7), SaleDate, 126)
    ORDER BY Month;
END;
GO
