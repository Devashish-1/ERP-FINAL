-- Sample Data for Master Admin ERP Portal
-- This script adds sample data for testing and demonstration

USE MasterAdminERP;
GO

-- Insert additional sample vendors
INSERT INTO Vendors (VendorName, ContactPerson, Email, Phone, Address, City, State, Country, PaymentTerms) VALUES
('Global Electronics Inc', 'David Wilson', 'david@globalelectronics.com', '+1-555-0126', '789 Tech Boulevard', 'San Francisco', 'CA', 'USA', 'Net 30'),
('Office Supplies Co', 'Lisa Brown', 'lisa@officesupplies.com', '+1-555-0127', '321 Business Park', 'Austin', 'TX', 'USA', 'Net 15'),
('Fashion Trends Ltd', 'Michael Garcia', 'michael@fashiontrends.com', '+1-555-0128', '654 Style Street', 'Miami', 'FL', 'USA', 'Net 30'),
('Home Decor Plus', 'Sarah Martinez', 'sarah@homedecor.com', '+1-555-0129', '987 Design Avenue', 'Seattle', 'WA', 'USA', 'Net 30'),
('Sports Equipment Pro', 'James Anderson', 'james@sportsequipment.com', '+1-555-0130', '147 Athletic Drive', 'Denver', 'CO', 'USA', 'Net 15');

-- Insert additional sample products
INSERT INTO Products (ProductCode, ProductName, Description, CategoryId, UnitOfMeasure, PurchasePrice, SellingPrice, MinStockLevel, MaxStockLevel) VALUES
('ELC003', 'Desktop Computer', 'High-performance desktop workstation', 1, 'PCS', 1200.00, 1800.00, 3, 25),
('ELC004', 'Tablet', '10-inch tablet with stylus', 1, 'PCS', 300.00, 450.00, 8, 75),
('ELC005', 'Wireless Headphones', 'Noise-cancelling wireless headphones', 1, 'PCS', 80.00, 120.00, 15, 100),
('CLT003', 'Dress Shirt', 'Professional dress shirt', 2, 'PCS', 25.00, 45.00, 20, 150),
('CLT004', 'Sneakers', 'Comfortable running sneakers', 2, 'PCS', 40.00, 75.00, 12, 80),
('BOK002', 'Business Management', 'Complete guide to business management', 3, 'PCS', 30.00, 50.00, 8, 60),
('BOK003', 'Digital Marketing', 'Modern digital marketing strategies', 3, 'PCS', 25.00, 42.00, 10, 70),
('HOM001', 'Coffee Maker', 'Automatic drip coffee maker', 4, 'PCS', 60.00, 95.00, 5, 30),
('HOM002', 'Garden Tools Set', 'Complete gardening tools set', 4, 'SET', 35.00, 55.00, 8, 40),
('SPO001', 'Yoga Mat', 'Premium non-slip yoga mat', 5, 'PCS', 20.00, 35.00, 15, 100),
('SPO002', 'Dumbbells Set', 'Adjustable dumbbells set', 5, 'SET', 80.00, 130.00, 5, 25);

-- Insert additional inventory
INSERT INTO Inventory (ProductId, BatchNumber, QuantityAvailable, QuantityReserved, QuantityPending, Location) VALUES
(6, 'BATCH006', 15, 2, 0, 'Warehouse A'),
(7, 'BATCH007', 35, 5, 0, 'Warehouse A'),
(8, 'BATCH008', 60, 8, 0, 'Warehouse A'),
(9, 'BATCH009', 80, 12, 0, 'Warehouse B'),
(10, 'BATCH010', 45, 6, 0, 'Warehouse B'),
(11, 'BATCH011', 30, 4, 0, 'Warehouse C'),
(12, 'BATCH012', 25, 3, 0, 'Warehouse C'),
(13, 'BATCH013', 18, 2, 0, 'Warehouse C'),
(14, 'BATCH014', 22, 3, 0, 'Warehouse C'),
(15, 'BATCH015', 50, 7, 0, 'Warehouse A'),
(16, 'BATCH016', 12, 1, 0, 'Warehouse A');

-- Insert sample purchase orders
INSERT INTO PurchaseOrders (PONumber, VendorId, OrderDate, ExpectedDeliveryDate, Status, TotalAmount, CreatedBy, Notes) VALUES
('PO-202401001', 1, '2024-01-15', '2024-01-25', 'Delivered', 2400.00, 1, 'Urgent order for new product launch'),
('PO-202401002', 2, '2024-01-16', '2024-01-30', 'Approved', 1800.00, 1, 'Regular inventory restock'),
('PO-202401003', 3, '2024-01-17', '2024-02-01', 'Pending', 3200.00, 1, 'Bulk order for spring collection'),
('PO-202401004', 4, '2024-01-18', '2024-02-05', 'PartiallyDelivered', 1500.00, 1, 'Home decor items for new store'),
('PO-202401005', 5, '2024-01-19', '2024-02-10', 'Pending', 2100.00, 1, 'Sports equipment for fitness center');

-- Insert sample purchase order items
INSERT INTO PurchaseOrderItems (PurchaseOrderId, ProductId, Quantity, UnitPrice, TotalPrice, DeliveredQuantity) VALUES
-- PO-202401001 items
(1, 1, 2, 800.00, 1600.00, 2),
(1, 2, 2, 400.00, 800.00, 2),
-- PO-202401002 items
(2, 3, 3, 10.00, 30.00, 3),
(2, 4, 2, 30.00, 60.00, 2),
(2, 5, 1, 20.00, 20.00, 1),
-- PO-202401003 items
(3, 6, 1, 1200.00, 1200.00, 0),
(3, 7, 2, 300.00, 600.00, 0),
(3, 8, 5, 80.00, 400.00, 0),
-- PO-202401004 items
(4, 9, 2, 25.00, 50.00, 1),
(4, 10, 1, 40.00, 40.00, 1),
-- PO-202401005 items
(5, 11, 1, 30.00, 30.00, 0),
(5, 12, 1, 25.00, 25.00, 0);

-- Insert sample sales orders
INSERT INTO SalesOrders (SONumber, CustomerName, CustomerType, CustomerEmail, CustomerPhone, CustomerAddress, OrderDate, ExpectedDeliveryDate, Status, TotalAmount, DiscountAmount, TaxAmount, FinalAmount, CreatedBy, Notes) VALUES
('SO-202401001', 'ABC Corporation', 'Distributor', 'orders@abccorp.com', '+1-555-1001', '123 Business Ave, New York, NY', '2024-01-20', '2024-01-25', 'Delivered', 2400.00, 120.00, 228.00, 2508.00, 1, 'Bulk order for corporate clients'),
('SO-202401002', 'Tech Solutions Inc', 'Dealer', 'sales@techsolutions.com', '+1-555-1002', '456 Tech Street, San Jose, CA', '2024-01-21', '2024-01-28', 'Dispatched', 1800.00, 90.00, 171.00, 1881.00, 1, 'Regular dealer order'),
('SO-202401003', 'Fashion Store', 'Retailer', 'orders@fashionstore.com', '+1-555-1003', '789 Fashion Blvd, Los Angeles, CA', '2024-01-22', '2024-01-30', 'Packed', 1200.00, 60.00, 114.00, 1254.00, 1, 'Spring collection order'),
('SO-202401004', 'John Smith', 'Customer', 'john.smith@email.com', '+1-555-1004', '321 Home Street, Chicago, IL', '2024-01-23', '2024-01-26', 'Pending', 600.00, 30.00, 57.00, 627.00, 1, 'Individual customer order'),
('SO-202401005', 'Sports Center', 'Dealer', 'orders@sportscenter.com', '+1-555-1005', '654 Athletic Ave, Miami, FL', '2024-01-24', '2024-02-01', 'Pending', 900.00, 45.00, 85.50, 940.50, 1, 'Sports equipment order');

-- Insert sample sales order items
INSERT INTO SalesOrderItems (SalesOrderId, ProductId, Quantity, UnitPrice, DiscountPercent, TotalPrice) VALUES
-- SO-202401001 items
(1, 1, 1, 1200.00, 5.0, 1140.00),
(1, 2, 2, 600.00, 5.0, 1140.00),
-- SO-202401002 items
(2, 3, 10, 25.00, 5.0, 237.50),
(2, 4, 5, 60.00, 5.0, 285.00),
(2, 5, 2, 35.00, 5.0, 66.50),
-- SO-202401003 items
(3, 6, 1, 50.00, 5.0, 47.50),
(3, 7, 1, 42.00, 5.0, 39.90),
(3, 8, 1, 95.00, 5.0, 90.25),
-- SO-202401004 items
(4, 9, 2, 55.00, 5.0, 104.50),
(4, 10, 1, 35.00, 5.0, 33.25),
-- SO-202401005 items
(5, 11, 1, 130.00, 5.0, 123.50),
(5, 12, 1, 35.00, 5.0, 33.25);

-- Insert sample invoices
INSERT INTO Invoices (InvoiceNumber, SalesOrderId, CustomerName, CustomerAddress, InvoiceDate, DueDate, SubTotal, TaxAmount, DiscountAmount, TotalAmount, Status, CreatedBy) VALUES
('INV-202401001', 1, 'ABC Corporation', '123 Business Ave, New York, NY', '2024-01-20', '2024-02-19', 2280.00, 228.00, 120.00, 2508.00, 'Paid', 1),
('INV-202401002', 2, 'Tech Solutions Inc', '456 Tech Street, San Jose, CA', '2024-01-21', '2024-02-20', 1710.00, 171.00, 90.00, 1881.00, 'Pending', 1),
('INV-202401003', 3, 'Fashion Store', '789 Fashion Blvd, Los Angeles, CA', '2024-01-22', '2024-02-21', 1140.00, 114.00, 60.00, 1254.00, 'Pending', 1),
('INV-202401004', 4, 'John Smith', '321 Home Street, Chicago, IL', '2024-01-23', '2024-02-22', 570.00, 57.00, 30.00, 627.00, 'Pending', 1),
('INV-202401005', 5, 'Sports Center', '654 Athletic Ave, Miami, FL', '2024-01-24', '2024-02-23', 855.00, 85.50, 45.00, 940.50, 'Pending', 1);

-- Insert sample payments
INSERT INTO Payments (PaymentNumber, InvoiceId, PaymentType, PaymentMethod, Amount, PaymentDate, ReferenceNumber, Notes, CreatedBy) VALUES
('PAY-202401001', 1, 'Receipt', 'Bank Transfer', 2508.00, '2024-01-25', 'BT-202401001', 'Payment received via bank transfer', 1),
('PAY-202401002', 2, 'Receipt', 'Cheque', 1000.00, '2024-01-26', 'CH-202401002', 'Partial payment via cheque', 1),
('PAY-202401003', 3, 'Receipt', 'Cash', 500.00, '2024-01-27', 'CS-202401003', 'Cash payment received', 1);

-- Insert sample expenses
INSERT INTO Expenses (ExpenseNumber, ExpenseType, Description, Amount, ExpenseDate, VendorId, PaymentMethod, ReferenceNumber, CreatedBy) VALUES
('EXP-202401001', 'Office Supplies', 'Monthly office supplies purchase', 250.00, '2024-01-15', 2, 'Credit Card', 'CC-202401001', 1),
('EXP-202401002', 'Utilities', 'Monthly electricity bill', 450.00, '2024-01-16', NULL, 'Bank Transfer', 'BT-202401002', 1),
('EXP-202401003', 'Marketing', 'Digital marketing campaign', 1200.00, '2024-01-17', NULL, 'Credit Card', 'CC-202401003', 1),
('EXP-202401004', 'Travel', 'Business travel expenses', 800.00, '2024-01-18', NULL, 'Credit Card', 'CC-202401004', 1),
('EXP-202401005', 'Equipment', 'New computer equipment', 1500.00, '2024-01-19', 1, 'Bank Transfer', 'BT-202401003', 1);

-- Insert sample notifications
INSERT INTO Notifications (Title, Message, Type, IsRead, UserId, CreatedAt) VALUES
('Low Stock Alert', 'Laptop Computer is running low on stock (3 remaining, min: 5)', 'Warning', 0, 1, '2024-01-25 10:30:00'),
('New Purchase Order', 'PO-202401003 has been created and is pending approval', 'Info', 0, 1, '2024-01-25 11:15:00'),
('Payment Received', 'Payment of $2,508.00 received from ABC Corporation', 'Success', 0, 1, '2024-01-25 14:20:00'),
('Order Delivered', 'SO-202401001 has been delivered successfully', 'Success', 0, 1, '2024-01-25 16:45:00'),
('Vendor Performance', 'Tech Solutions Ltd has excellent delivery performance (95%)', 'Info', 0, 1, '2024-01-25 17:30:00'),
('System Maintenance', 'Scheduled system maintenance will occur tonight at 2 AM', 'Warning', 0, 1, '2024-01-25 18:00:00'),
('New User Registration', 'New user "sales_manager" has been registered', 'Info', 0, 1, '2024-01-25 19:15:00'),
('Inventory Update', 'Smartphone inventory has been updated (50 units received)', 'Info', 0, 1, '2024-01-25 20:00:00');

-- Insert sample audit logs
INSERT INTO AuditLogs (UserId, Action, TableName, RecordId, OldValues, NewValues, IpAddress, UserAgent, CreatedAt) VALUES
(1, 'CREATE', 'Products', 6, NULL, '{"ProductName":"Desktop Computer","ProductCode":"ELC003"}', '192.168.1.100', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36', '2024-01-15 10:30:00'),
(1, 'UPDATE', 'Inventory', 1, '{"QuantityAvailable":20}', '{"QuantityAvailable":25}', '192.168.1.100', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36', '2024-01-15 11:15:00'),
(1, 'CREATE', 'PurchaseOrders', 1, NULL, '{"PONumber":"PO-202401001","VendorId":1}', '192.168.1.100', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36', '2024-01-15 12:00:00'),
(1, 'UPDATE', 'PurchaseOrders', 1, '{"Status":"Pending"}', '{"Status":"Approved"}', '192.168.1.100', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36', '2024-01-15 14:30:00'),
(1, 'CREATE', 'SalesOrders', 1, NULL, '{"SONumber":"SO-202401001","CustomerName":"ABC Corporation"}', '192.168.1.100', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36', '2024-01-20 09:00:00'),
(1, 'UPDATE', 'SalesOrders', 1, '{"Status":"Pending"}', '{"Status":"Delivered"}', '192.168.1.100', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36', '2024-01-25 16:45:00'),
(1, 'CREATE', 'Invoices', 1, NULL, '{"InvoiceNumber":"INV-202401001","TotalAmount":2508.00}', '192.168.1.100', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36', '2024-01-20 10:00:00'),
(1, 'CREATE', 'Payments', 1, NULL, '{"PaymentNumber":"PAY-202401001","Amount":2508.00}', '192.168.1.100', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36', '2024-01-25 14:20:00');

-- Update purchase order totals
UPDATE PurchaseOrders SET TotalAmount = (
    SELECT SUM(TotalPrice) FROM PurchaseOrderItems WHERE PurchaseOrderId = PurchaseOrders.PurchaseOrderId
);

-- Update sales order totals
UPDATE SalesOrders SET TotalAmount = (
    SELECT SUM(TotalPrice) FROM SalesOrderItems WHERE SalesOrderId = SalesOrders.SalesOrderId
);

-- Update sales order final amounts
UPDATE SalesOrders SET FinalAmount = TotalAmount - DiscountAmount + TaxAmount;

PRINT 'Sample data inserted successfully!';
PRINT 'You can now test the application with realistic data.';
PRINT 'Default login credentials:';
PRINT 'Username: admin';
PRINT 'Password: Admin@123';
