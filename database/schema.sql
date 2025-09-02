-- Master Admin ERP Portal Database Schema
-- SQL Server Database Schema

-- Create Database
CREATE DATABASE MasterAdminERP;
GO

USE MasterAdminERP;
GO

-- Roles Table
CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(255),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE()
);

-- Users Table
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    RoleId INT NOT NULL,
    IsActive BIT DEFAULT 1,
    LastLoginAt DATETIME2,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

-- Vendors Table
CREATE TABLE Vendors (
    VendorId INT IDENTITY(1,1) PRIMARY KEY,
    VendorName NVARCHAR(100) NOT NULL,
    ContactPerson NVARCHAR(100),
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    Address NVARCHAR(500),
    City NVARCHAR(50),
    State NVARCHAR(50),
    Country NVARCHAR(50),
    PostalCode NVARCHAR(10),
    TaxId NVARCHAR(50),
    PaymentTerms NVARCHAR(100),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE()
);

-- Categories Table
CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE()
);

-- Products Table
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductCode NVARCHAR(50) NOT NULL UNIQUE,
    ProductName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500),
    CategoryId INT,
    UnitOfMeasure NVARCHAR(20) DEFAULT 'PCS',
    PurchasePrice DECIMAL(18,2),
    SellingPrice DECIMAL(18,2),
    MinStockLevel INT DEFAULT 0,
    MaxStockLevel INT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

-- Inventory Table
CREATE TABLE Inventory (
    InventoryId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    BatchNumber NVARCHAR(50),
    LotNumber NVARCHAR(50),
    QuantityAvailable INT NOT NULL DEFAULT 0,
    QuantityReserved INT NOT NULL DEFAULT 0,
    QuantityPending INT NOT NULL DEFAULT 0,
    ExpiryDate DATE,
    Location NVARCHAR(100),
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- Purchase Orders Table
CREATE TABLE PurchaseOrders (
    PurchaseOrderId INT IDENTITY(1,1) PRIMARY KEY,
    PONumber NVARCHAR(50) NOT NULL UNIQUE,
    VendorId INT NOT NULL,
    OrderDate DATE NOT NULL,
    ExpectedDeliveryDate DATE,
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Approved, PartiallyDelivered, Delivered, Cancelled
    TotalAmount DECIMAL(18,2) DEFAULT 0,
    CreatedBy INT NOT NULL,
    ApprovedBy INT,
    ApprovedAt DATETIME2,
    Notes NVARCHAR(500),
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (VendorId) REFERENCES Vendors(VendorId),
    FOREIGN KEY (CreatedBy) REFERENCES Users(UserId),
    FOREIGN KEY (ApprovedBy) REFERENCES Users(UserId)
);

-- Purchase Order Items Table
CREATE TABLE PurchaseOrderItems (
    POItemId INT IDENTITY(1,1) PRIMARY KEY,
    PurchaseOrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    DeliveredQuantity INT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (PurchaseOrderId) REFERENCES PurchaseOrders(PurchaseOrderId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- Sales Orders Table
CREATE TABLE SalesOrders (
    SalesOrderId INT IDENTITY(1,1) PRIMARY KEY,
    SONumber NVARCHAR(50) NOT NULL UNIQUE,
    CustomerName NVARCHAR(200) NOT NULL,
    CustomerType NVARCHAR(20) NOT NULL, -- Distributor, Dealer, Retailer, Customer
    CustomerEmail NVARCHAR(100),
    CustomerPhone NVARCHAR(20),
    CustomerAddress NVARCHAR(500),
    OrderDate DATE NOT NULL,
    ExpectedDeliveryDate DATE,
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Packed, Dispatched, Delivered, Cancelled
    TotalAmount DECIMAL(18,2) DEFAULT 0,
    DiscountAmount DECIMAL(18,2) DEFAULT 0,
    TaxAmount DECIMAL(18,2) DEFAULT 0,
    FinalAmount DECIMAL(18,2) DEFAULT 0,
    CreatedBy INT NOT NULL,
    Notes NVARCHAR(500),
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (CreatedBy) REFERENCES Users(UserId)
);

-- Sales Order Items Table
CREATE TABLE SalesOrderItems (
    SOItemId INT IDENTITY(1,1) PRIMARY KEY,
    SalesOrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    DiscountPercent DECIMAL(5,2) DEFAULT 0,
    TotalPrice DECIMAL(18,2) NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (SalesOrderId) REFERENCES SalesOrders(SalesOrderId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- Invoices Table
CREATE TABLE Invoices (
    InvoiceId INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceNumber NVARCHAR(50) NOT NULL UNIQUE,
    SalesOrderId INT,
    CustomerName NVARCHAR(200) NOT NULL,
    CustomerAddress NVARCHAR(500),
    InvoiceDate DATE NOT NULL,
    DueDate DATE,
    SubTotal DECIMAL(18,2) NOT NULL,
    TaxAmount DECIMAL(18,2) DEFAULT 0,
    DiscountAmount DECIMAL(18,2) DEFAULT 0,
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Paid, Overdue, Cancelled
    CreatedBy INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (SalesOrderId) REFERENCES SalesOrders(SalesOrderId),
    FOREIGN KEY (CreatedBy) REFERENCES Users(UserId)
);

-- Payments Table
CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    PaymentNumber NVARCHAR(50) NOT NULL UNIQUE,
    InvoiceId INT,
    PaymentType NVARCHAR(20) NOT NULL, -- Receipt, Payment
    PaymentMethod NVARCHAR(20) NOT NULL, -- Cash, Bank Transfer, Cheque, Card
    Amount DECIMAL(18,2) NOT NULL,
    PaymentDate DATE NOT NULL,
    ReferenceNumber NVARCHAR(100),
    Notes NVARCHAR(500),
    CreatedBy INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId),
    FOREIGN KEY (CreatedBy) REFERENCES Users(UserId)
);

-- Expenses Table
CREATE TABLE Expenses (
    ExpenseId INT IDENTITY(1,1) PRIMARY KEY,
    ExpenseNumber NVARCHAR(50) NOT NULL UNIQUE,
    ExpenseType NVARCHAR(50) NOT NULL,
    Description NVARCHAR(500),
    Amount DECIMAL(18,2) NOT NULL,
    ExpenseDate DATE NOT NULL,
    VendorId INT,
    PaymentMethod NVARCHAR(20),
    ReferenceNumber NVARCHAR(100),
    CreatedBy INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (VendorId) REFERENCES Vendors(VendorId),
    FOREIGN KEY (CreatedBy) REFERENCES Users(UserId)
);

-- Notifications Table
CREATE TABLE Notifications (
    NotificationId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(1000) NOT NULL,
    Type NVARCHAR(20) NOT NULL, -- Info, Warning, Error, Success
    IsRead BIT DEFAULT 0,
    UserId INT,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- Audit Logs Table
CREATE TABLE AuditLogs (
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT,
    Action NVARCHAR(100) NOT NULL,
    TableName NVARCHAR(50),
    RecordId INT,
    OldValues NVARCHAR(MAX),
    NewValues NVARCHAR(MAX),
    IpAddress NVARCHAR(45),
    UserAgent NVARCHAR(500),
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- Insert Default Roles
INSERT INTO Roles (RoleName, Description) VALUES
('Admin', 'System Administrator with full access'),
('Finance', 'Finance Manager with financial access'),
('Inventory Manager', 'Inventory management access'),
('Sales', 'Sales team access'),
('Vendor', 'Vendor/Supplier access'),
('Distributor', 'Distributor access'),
('Dealer', 'Dealer access'),
('Retailer', 'Retailer access'),
('Customer', 'Customer access');

-- Insert Default Admin User (Password: Admin@123)
INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, RoleId) VALUES
('admin', 'admin@erp.com', 'AQAAAAEAACcQAAAAEHash+Password+Hash+Here', 'System', 'Administrator', 1);

-- Insert Sample Categories
INSERT INTO Categories (CategoryName, Description) VALUES
('Electronics', 'Electronic products and components'),
('Clothing', 'Apparel and fashion items'),
('Books', 'Books and educational materials'),
('Home & Garden', 'Home improvement and garden supplies'),
('Sports', 'Sports and fitness equipment');

-- Insert Sample Vendors
INSERT INTO Vendors (VendorName, ContactPerson, Email, Phone, Address, City, State, Country, PaymentTerms) VALUES
('Tech Solutions Ltd', 'John Smith', 'john@techsolutions.com', '+1-555-0123', '123 Tech Street', 'New York', 'NY', 'USA', 'Net 30'),
('Fashion Forward Inc', 'Sarah Johnson', 'sarah@fashionforward.com', '+1-555-0124', '456 Fashion Ave', 'Los Angeles', 'CA', 'USA', 'Net 15'),
('Book World Corp', 'Mike Davis', 'mike@bookworld.com', '+1-555-0125', '789 Book Lane', 'Chicago', 'IL', 'USA', 'Net 30');

-- Insert Sample Products
INSERT INTO Products (ProductCode, ProductName, Description, CategoryId, UnitOfMeasure, PurchasePrice, SellingPrice, MinStockLevel, MaxStockLevel) VALUES
('ELC001', 'Laptop Computer', 'High-performance laptop', 1, 'PCS', 800.00, 1200.00, 5, 50),
('ELC002', 'Smartphone', 'Latest model smartphone', 1, 'PCS', 400.00, 600.00, 10, 100),
('CLT001', 'T-Shirt', 'Cotton t-shirt', 2, 'PCS', 10.00, 25.00, 20, 200),
('CLT002', 'Jeans', 'Denim jeans', 2, 'PCS', 30.00, 60.00, 15, 150),
('BOK001', 'Programming Book', 'Learn programming fundamentals', 3, 'PCS', 20.00, 35.00, 10, 100);

-- Insert Sample Inventory
INSERT INTO Inventory (ProductId, BatchNumber, QuantityAvailable, QuantityReserved, QuantityPending, Location) VALUES
(1, 'BATCH001', 25, 5, 0, 'Warehouse A'),
(2, 'BATCH002', 50, 10, 0, 'Warehouse A'),
(3, 'BATCH003', 100, 20, 0, 'Warehouse B'),
(4, 'BATCH004', 75, 15, 0, 'Warehouse B'),
(5, 'BATCH005', 50, 5, 0, 'Warehouse C');

-- Create Indexes for Performance
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_Username ON Users(Username);
CREATE INDEX IX_Products_ProductCode ON Products(ProductCode);
CREATE INDEX IX_Inventory_ProductId ON Inventory(ProductId);
CREATE INDEX IX_PurchaseOrders_PONumber ON PurchaseOrders(PONumber);
CREATE INDEX IX_SalesOrders_SONumber ON SalesOrders(SONumber);
CREATE INDEX IX_Invoices_InvoiceNumber ON Invoices(InvoiceNumber);
CREATE INDEX IX_AuditLogs_UserId ON AuditLogs(UserId);
CREATE INDEX IX_AuditLogs_CreatedAt ON AuditLogs(CreatedAt);
