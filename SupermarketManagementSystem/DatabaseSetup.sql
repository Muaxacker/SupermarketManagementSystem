-- ========================================================
-- Supermarket Management System Database Setup Script
-- Database: Microsoft SQL Server (LocalDB)
-- ========================================================

-- 1. LoginTable (for Authentication & Account Management)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LoginTable')
BEGIN
    CREATE TABLE LoginTable (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Username VARCHAR(50) NOT NULL UNIQUE,
        Password VARCHAR(100) NOT NULL
    );
    PRINT 'Table LoginTable created successfully.';
END
GO

-- 2. RecordTable (for Supermarket Inventory Management)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RecordTable')
BEGIN
    CREATE TABLE RecordTable (
        ItemCode VARCHAR(50) PRIMARY KEY,
        ItemName VARCHAR(100) NOT NULL,
        ItemCategory VARCHAR(50) NOT NULL,
        ItemBrand VARCHAR(50) NOT NULL,
        ItemMeasurement VARCHAR(50) NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(10, 2) NOT NULL
    );
    PRINT 'Table RecordTable created successfully.';
END
GO

-- 3. OrdersTable (for POS Sales & Reports)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OrdersTable')
BEGIN
    CREATE TABLE OrdersTable (
        OrderID INT IDENTITY(1,1) PRIMARY KEY,
        OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
        ItemCode VARCHAR(50) NOT NULL,
        ItemName VARCHAR(100) NOT NULL,
        UnitPrice DECIMAL(10, 2) NOT NULL,
        Quantity INT NOT NULL,
        TotalAmount DECIMAL(10, 2) NOT NULL
    );
    PRINT 'Table OrdersTable created successfully.';
END
GO

-- 4. Seed Default Administrator Account
IF NOT EXISTS (SELECT * FROM LoginTable WHERE Username = 'admin')
BEGIN
    INSERT INTO LoginTable (Username, Password)
    VALUES ('admin', 'admin');
    PRINT 'Default administrator account seeded (admin / admin).';
END
GO
