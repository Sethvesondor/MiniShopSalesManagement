/* ============================================================
   MiniShopSalesManagement - SQL Server database setup
   Run this once in SQL Server Management Studio (SSMS) or
   Azure Data Studio, connected to your SQL Server instance.
   ============================================================ */

IF DB_ID('MiniShopDB') IS NULL
BEGIN
    CREATE DATABASE MiniShopDB;
END
GO

USE MiniShopDB;
GO

IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL DROP TABLE dbo.Sales;
IF OBJECT_ID('dbo.Products', 'U') IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID('dbo.Customers', 'U') IS NOT NULL DROP TABLE dbo.Customers;
GO

CREATE TABLE dbo.Products
(
    ProductId   VARCHAR(10)     NOT NULL PRIMARY KEY,
    ProductName NVARCHAR(100)   NOT NULL,
    Category    NVARCHAR(50)    NULL,
    Price       DECIMAL(18,2)   NOT NULL DEFAULT 0,
    Stock       INT             NOT NULL DEFAULT 0
);
GO

CREATE TABLE dbo.Customers
(
    CustomerId   VARCHAR(10)    NOT NULL PRIMARY KEY,
    CustomerName NVARCHAR(100)  NOT NULL,
    Gender       NVARCHAR(10)   NULL,
    Phone        VARCHAR(20)    NULL,
    Address      NVARCHAR(200)  NULL
);
GO

CREATE TABLE dbo.Sales
(
    SaleId       VARCHAR(10)    NOT NULL PRIMARY KEY,
    SaleDate     DATETIME       NOT NULL DEFAULT GETDATE(),
    CustomerId   VARCHAR(10)    NULL,
    CustomerName NVARCHAR(100)  NULL,
    ProductId    VARCHAR(10)    NULL,
    ProductName  NVARCHAR(100)  NULL,
    Quantity     INT            NOT NULL DEFAULT 0,
    UnitPrice    DECIMAL(18,2)  NOT NULL DEFAULT 0,
    Total        DECIMAL(18,2)  NOT NULL DEFAULT 0,
    CONSTRAINT FK_Sales_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId),
    CONSTRAINT FK_Sales_Products  FOREIGN KEY (ProductId)  REFERENCES dbo.Products(ProductId)
);
GO

/* Optional starter data - matches the sample rows the old JSON version seeded. */
INSERT INTO dbo.Products (ProductId, ProductName, Category, Price, Stock) VALUES
('P001', 'Coca Cola 330ml', 'Drink', 0.75, 100),
('P002', 'Instant Noodle',  'Food',  0.50, 200),
('P003', 'Notebook A4',     'Stationery', 1.20, 80);

INSERT INTO dbo.Customers (CustomerId, CustomerName, Gender, Phone, Address) VALUES
('C0001', 'Sok Dara',     'Male',   '012345678', 'Phnom Penh'),
('C0002', 'Chan Sreymom', 'Female', '098765432', 'Kandal');
GO
