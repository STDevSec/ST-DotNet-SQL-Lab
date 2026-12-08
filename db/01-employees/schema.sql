IF OBJECT_ID('dbo.Departments') IS NULL
CREATE TABLE dbo.Departments (
    Id   INT IDENTITY CONSTRAINT PK_Departments PRIMARY KEY,
    Name NVARCHAR(80) NOT NULL CONSTRAINT UQ_Departments_Name UNIQUE
);
GO
IF OBJECT_ID('dbo.Employees') IS NULL
CREATE TABLE dbo.Employees (
    Id           INT IDENTITY CONSTRAINT PK_Employees PRIMARY KEY,
    FirstName    NVARCHAR(60)  NOT NULL,
    LastName     NVARCHAR(60)  NOT NULL,
    Email        NVARCHAR(120) NOT NULL CONSTRAINT UQ_Employees_Email UNIQUE,
    DepartmentId INT           NOT NULL CONSTRAINT FK_Employees_Departments REFERENCES dbo.Departments(Id),
    Salary       DECIMAL(12,2) NOT NULL CONSTRAINT CK_Employees_Salary CHECK (Salary > 0),
    HireDate     DATE          NOT NULL,
    IsActive     BIT           NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT 1,
    INDEX IX_Employees_DepartmentId (DepartmentId)
);
GO
