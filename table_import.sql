CREATE DATABASE Shoes;
GO
USE Shoes;
GO
  
  CREATE TABLE Roles (
        id INT IDENTITY(1,1) PRIMARY KEY,
        [Name] NVARCHAR(50) NOT NULL
    );

    CREATE TABLE Users (
        id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        [Login] NVARCHAR(100) NOT NULL,
        [Password] NVARCHAR(64) MASKED WITH (FUNCTION = 'default()') NOT NULL,
        RoleId INT NOT NULL REFERENCES Roles
    );

    CREATE TABLE Category (
        id INT IDENTITY(1,1) PRIMARY KEY,
        [Name] NVARCHAR(100) NOT NULL
    );

    CREATE TABLE Manufacturer (
        id INT IDENTITY(1,1) PRIMARY KEY,
        [Name] NVARCHAR(100) NOT NULL
    );

    CREATE TABLE Supplier (
        id INT IDENTITY(1,1) PRIMARY KEY,
        [Name] NVARCHAR(100) NOT NULL
    );

    CREATE TABLE OrderStatus (
        id INT IDENTITY(1,1) PRIMARY KEY,
        [Name] NVARCHAR(50) NOT NULL
    );

    CREATE TABLE PickupPoint (
        id INT IDENTITY(1,1) PRIMARY KEY,
        [Address] NVARCHAR(200) NOT NULL
    );

    CREATE TABLE [Product] (
        id INT IDENTITY(1,1) PRIMARY KEY,
        SKU VARCHAR(20) NOT NULL,
        [Name] NVARCHAR(100) NOT NULL,
        CategoryId INT NOT NULL REFERENCES Category,
        ManufacturerId INT NOT NULL REFERENCES Manufacturer,
        SupplierId INT NOT NULL REFERENCES Supplier,
        Unit NVARCHAR(20) NOT NULL,
        Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
        Discount INT NOT NULL DEFAULT 0 CHECK (Discount BETWEEN 0 AND 100),
        Stock INT NOT NULL CHECK (Stock >= 0),
        [Description] NVARCHAR(1000) NOT NULL,
        Photo NVARCHAR(260) NULL
    );

    CREATE TABLE Orders (
        id INT IDENTITY(1,1) PRIMARY KEY,
        OrderDate date NOT NULL,
        DeliveryDate date NOT NULL,
        PickupPointId INT NOT NULL REFERENCES PickupPoint,
        UserId INT NOT NULL REFERENCES Users,
        Code INT NOT NULL,
        StatusId INT NOT NULL REFERENCES OrderStatus
    );

    CREATE TABLE OrderItem (
        OrderId INT NOT NULL REFERENCES dbo.Orders,
        ProductId INT NOT NULL REFERENCES dbo.[Product],
        Quantity INT NOT NULL CHECK (Quantity > 0),
        PRIMARY KEY (OrderId, ProductId)
    );


    CREATE TABLE Device_log_import (
        id INT IDENTITY(1,1) PRIMARY KEY,
        LogTime DATETIME2(0) NOT NULL,
        Device NVARCHAR(100) NOT NULL,
        EventName NVARCHAR(100) NOT NULL,
        ScanValue NVARCHAR(100) NULL,
        Unit NVARCHAR(20) NULL,
        Comment NVARCHAR(200) NULL
    );
GO

DECLARE @d NVARCHAR(200) = N'F:\prakit\csv_ready\',
        @w NVARCHAR(200) = N'WITH (FORMAT = ''CSV'', FIELDTERMINATOR = '';'', FIRSTROW = 2, CODEPAGE = ''1251'')';

EXEC (N'BULK INSERT dbo.Roles        FROM ''' + @d + N'Roles.csv''        ' + @w);
EXEC (N'BULK INSERT dbo.Category     FROM ''' + @d + N'Category.csv''     ' + @w);
EXEC (N'BULK INSERT dbo.Manufacturer FROM ''' + @d + N'Manufacturer.csv'' ' + @w);
EXEC (N'BULK INSERT dbo.Supplier     FROM ''' + @d + N'Supplier.csv''     ' + @w);
EXEC (N'BULK INSERT dbo.OrderStatus  FROM ''' + @d + N'OrderStatus.csv''  ' + @w);
EXEC (N'BULK INSERT dbo.PickupPoint  FROM ''' + @d + N'PickupPoint.csv''  ' + @w);
EXEC (N'BULK INSERT dbo.Users        FROM ''' + @d + N'Users.csv''        ' + @w);
EXEC (N'BULK INSERT dbo.[Product]    FROM ''' + @d + N'Product.csv''      ' + @w);

EXEC (N'BULK INSERT dbo.Orders FROM ''' + @d + N'Orders.csv'' WITH (FORMAT = ''CSV'', FIELDTERMINATOR = '';'', FIRSTROW = 2, CODEPAGE = ''1251'', KEEPIDENTITY)');

EXEC (N'BULK INSERT dbo.OrderItem    FROM ''' + @d + N'OrderItem.csv''    ' + @w);
EXEC (N'BULK INSERT dbo.Device_log_import FROM ''' + @d + N'Device_log_import.csv'' ' + @w);
GO


UPDATE Users
SET [Password] = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', [Password]), 2);
GO

