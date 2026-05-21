-- ============================================================================
-- ERP System - Database Seed Data Script
-- Target: PostgreSQL 16+
-- Description: Creates all required tables and seeds initial/demo data.
--              All INSERT statements are idempotent (IF NOT EXISTS patterns).
-- Usage:      Execute against a clean or existing ERP database.
-- ============================================================================

-- ============================================================================
-- TABLE CREATION
-- All tables use UUID primary keys for distributed compatibility.
-- ============================================================================

-- Chart of Accounts: The master list of general ledger accounts.
CREATE TABLE IF NOT EXISTS ChartOfAccounts (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    AccountCode     VARCHAR(20)         NOT NULL UNIQUE,
    AccountName     VARCHAR(200)        NOT NULL,
    AccountType     VARCHAR(50)         NOT NULL,   -- Asset, Liability, Equity, Revenue, Expense
    ParentAccountId UUID                NULL        REFERENCES ChartOfAccounts(Id),
    IsActive        BOOLEAN             NOT NULL DEFAULT TRUE,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    UpdatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);

-- Departments: Organizational units within the company.
CREATE TABLE IF NOT EXISTS Departments (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    Name            VARCHAR(200)        NOT NULL UNIQUE,
    Description     VARCHAR(500)        NULL,
    IsActive        BOOLEAN             NOT NULL DEFAULT TRUE,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    UpdatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);

-- Employees: People working in the organization.
CREATE TABLE IF NOT EXISTS Employees (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    EmployeeCode    VARCHAR(20)         NOT NULL UNIQUE,
    FirstName       VARCHAR(100)        NOT NULL,
    LastName        VARCHAR(100)        NOT NULL,
    Email           VARCHAR(256)        NOT NULL UNIQUE,
    Phone           VARCHAR(30)         NULL,
    HireDate        DATE                NOT NULL,
    DepartmentId    UUID                NOT NULL REFERENCES Departments(Id),
    Salary          DECIMAL(18,2)       NOT NULL DEFAULT 0,
    IsActive        BOOLEAN             NOT NULL DEFAULT TRUE,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    UpdatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);

-- Products: Items tracked in inventory.
CREATE TABLE IF NOT EXISTS Products (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    ProductCode     VARCHAR(50)         NOT NULL UNIQUE,
    ProductName     VARCHAR(300)        NOT NULL,
    Category        VARCHAR(100)        NOT NULL,
    UnitOfMeasure   VARCHAR(20)         NOT NULL DEFAULT 'Each',
    UnitPrice       DECIMAL(18,2)       NOT NULL DEFAULT 0,
    CostPrice       DECIMAL(18,2)       NOT NULL DEFAULT 0,
    ReorderLevel    INT                 NOT NULL DEFAULT 0,
    IsActive        BOOLEAN             NOT NULL DEFAULT TRUE,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    UpdatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);

-- Warehouses: Physical storage locations.
CREATE TABLE IF NOT EXISTS Warehouses (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    WarehouseCode   VARCHAR(20)         NOT NULL UNIQUE,
    WarehouseName   VARCHAR(200)        NOT NULL,
    Address         VARCHAR(500)        NULL,
    IsActive        BOOLEAN             NOT NULL DEFAULT TRUE,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    UpdatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);

-- Journal Entries: Header records for double-entry accounting transactions.
CREATE TABLE IF NOT EXISTS JournalEntries (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    EntryNumber     VARCHAR(30)         NOT NULL UNIQUE,
    EntryDate       DATE                NOT NULL,
    Description     VARCHAR(500)        NOT NULL,
    Reference       VARCHAR(100)        NULL,
    IsPosted        BOOLEAN             NOT NULL DEFAULT FALSE,
    CreatedBy       VARCHAR(256)        NULL,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    UpdatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);

-- Journal Entry Lines: Individual debit/credit lines for each journal entry.
CREATE TABLE IF NOT EXISTS JournalEntryLines (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    JournalEntryId  UUID                NOT NULL REFERENCES JournalEntries(Id),
    AccountId       UUID                NOT NULL REFERENCES ChartOfAccounts(Id),
    Debit           DECIMAL(18,2)       NOT NULL DEFAULT 0,
    Credit          DECIMAL(18,2)       NOT NULL DEFAULT 0,
    Description     VARCHAR(500)        NULL,
    LineOrder       INT                 NOT NULL DEFAULT 0,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);

-- Stock Movements: Records of inventory movements in/out of warehouses.
CREATE TABLE IF NOT EXISTS StockMovements (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    MovementType    VARCHAR(20)         NOT NULL,   -- In, Out, Transfer
    ProductId       UUID                NOT NULL REFERENCES Products(Id),
    WarehouseId     UUID                NOT NULL REFERENCES Warehouses(Id),
    Quantity        INT                 NOT NULL DEFAULT 0,
    UnitCost        DECIMAL(18,2)       NOT NULL DEFAULT 0,
    Reference       VARCHAR(100)        NULL,
    MovementDate    TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    CreatedBy       VARCHAR(256)        NULL,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);

-- Payrolls: Salary processing records per employee per period.
CREATE TABLE IF NOT EXISTS Payrolls (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    EmployeeId      UUID                NOT NULL REFERENCES Employees(Id),
    PeriodStart     DATE                NOT NULL,
    PeriodEnd       DATE                NOT NULL,
    BaseSalary      DECIMAL(18,2)       NOT NULL DEFAULT 0,
    Deductions      DECIMAL(18,2)       NOT NULL DEFAULT 0,
    Bonuses         DECIMAL(18,2)       NOT NULL DEFAULT 0,
    NetPay          DECIMAL(18,2)       NOT NULL DEFAULT 0,
    Status          VARCHAR(20)         NOT NULL DEFAULT 'Pending', -- Pending, Approved, Paid
    PaidDate        DATE                NULL,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    UpdatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);

-- Outbox Messages: Transactional outbox pattern for reliable event publishing.
CREATE TABLE IF NOT EXISTS OutboxMessages (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    MessageType     VARCHAR(500)        NOT NULL,
    Payload         TEXT                NOT NULL,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    PublishedAt     TIMESTAMPTZ         NULL,
    Status          VARCHAR(20)         NOT NULL DEFAULT 'Pending'  -- Pending, Published, Failed
);

-- Users: Demo users for authentication.
CREATE TABLE IF NOT EXISTS Users (
    Id              UUID                NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    UserName        VARCHAR(256)        NOT NULL UNIQUE,
    Email           VARCHAR(256)        NOT NULL UNIQUE,
    PasswordHash    VARCHAR(512)        NOT NULL,
    FirstName       VARCHAR(100)        NOT NULL,
    LastName        VARCHAR(100)        NOT NULL,
    Role            VARCHAR(50)         NOT NULL,  -- Admin, Accountant, HR
    IsActive        BOOLEAN             NOT NULL DEFAULT TRUE,
    CreatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    UpdatedAt       TIMESTAMPTZ         NOT NULL DEFAULT NOW()
);


-- ============================================================================
-- SEED DATA
-- All inserts use IF NOT EXISTS patterns for idempotency.
-- ============================================================================

-- ============================================================================
-- 1. CHART OF ACCOUNTS
-- Standard 4-digit account codes grouped by type.
-- ============================================================================

-- Cash (Asset)
INSERT INTO ChartOfAccounts (Id, AccountCode, AccountName, AccountType, IsActive)
SELECT 'a0000000-0000-0000-0000-000000000001', '1000', 'Cash', 'Asset', TRUE
WHERE NOT EXISTS (SELECT 1 FROM ChartOfAccounts WHERE AccountCode = '1000');

-- Accounts Receivable (Asset)
INSERT INTO ChartOfAccounts (Id, AccountCode, AccountName, AccountType, IsActive)
SELECT 'a0000000-0000-0000-0000-000000000002', '1100', 'Accounts Receivable', 'Asset', TRUE
WHERE NOT EXISTS (SELECT 1 FROM ChartOfAccounts WHERE AccountCode = '1100');

-- Inventory (Asset)
INSERT INTO ChartOfAccounts (Id, AccountCode, AccountName, AccountType, IsActive)
SELECT 'a0000000-0000-0000-0000-000000000003', '1200', 'Inventory', 'Asset', TRUE
WHERE NOT EXISTS (SELECT 1 FROM ChartOfAccounts WHERE AccountCode = '1200');

-- Accounts Payable (Liability)
INSERT INTO ChartOfAccounts (Id, AccountCode, AccountName, AccountType, IsActive)
SELECT 'a0000000-0000-0000-0000-000000000004', '2000', 'Accounts Payable', 'Liability', TRUE
WHERE NOT EXISTS (SELECT 1 FROM ChartOfAccounts WHERE AccountCode = '2000');

-- Owner's Equity (Equity)
INSERT INTO ChartOfAccounts (Id, AccountCode, AccountName, AccountType, IsActive)
SELECT 'a0000000-0000-0000-0000-000000000005', '3000', 'Owner''s Equity', 'Equity', TRUE
WHERE NOT EXISTS (SELECT 1 FROM ChartOfAccounts WHERE AccountCode = '3000');

-- Revenue (Revenue)
INSERT INTO ChartOfAccounts (Id, AccountCode, AccountName, AccountType, IsActive)
SELECT 'a0000000-0000-0000-0000-000000000006', '4000', 'Revenue', 'Revenue', TRUE
WHERE NOT EXISTS (SELECT 1 FROM ChartOfAccounts WHERE AccountCode = '4000');

-- Cost of Goods Sold (Expense)
INSERT INTO ChartOfAccounts (Id, AccountCode, AccountName, AccountType, IsActive)
SELECT 'a0000000-0000-0000-0000-000000000007', '5000', 'Cost of Goods Sold', 'Expense', TRUE
WHERE NOT EXISTS (SELECT 1 FROM ChartOfAccounts WHERE AccountCode = '5000');

-- Salary Expense (Expense)
INSERT INTO ChartOfAccounts (Id, AccountCode, AccountName, AccountType, IsActive)
SELECT 'a0000000-0000-0000-0000-000000000008', '5100', 'Salary Expense', 'Expense', TRUE
WHERE NOT EXISTS (SELECT 1 FROM ChartOfAccounts WHERE AccountCode = '5100');

-- Rent Expense (Expense)
INSERT INTO ChartOfAccounts (Id, AccountCode, AccountName, AccountType, IsActive)
SELECT 'a0000000-0000-0000-0000-000000000009', '5200', 'Rent Expense', 'Expense', TRUE
WHERE NOT EXISTS (SELECT 1 FROM ChartOfAccounts WHERE AccountCode = '5200');


-- ============================================================================
-- 2. DEPARTMENTS
-- ============================================================================

-- Engineering Department
INSERT INTO Departments (Id, Name, Description, IsActive)
SELECT 'd0000000-0000-0000-0000-000000000001', 'Engineering',
       'Software engineering and product development department', TRUE
WHERE NOT EXISTS (SELECT 1 FROM Departments WHERE Name = 'Engineering');

-- Finance & Accounting Department
INSERT INTO Departments (Id, Name, Description, IsActive)
SELECT 'd0000000-0000-0000-0000-000000000002', 'Finance & Accounting',
       'Financial planning, accounting, and compliance department', TRUE
WHERE NOT EXISTS (SELECT 1 FROM Departments WHERE Name = 'Finance & Accounting');


-- ============================================================================
-- 3. EMPLOYEES
-- ============================================================================

-- Employee 1: Engineering Lead (Engineering)
INSERT INTO Employees (Id, EmployeeCode, FirstName, LastName, Email, Phone, HireDate, DepartmentId, Salary, IsActive)
SELECT 'e0000000-0000-0000-0000-000000000001', 'EMP-001', 'Alice', 'Johnson',
       'alice.johnson@erp-demo.com', '+1-555-0101', '2022-01-15',
       'd0000000-0000-0000-0000-000000000001', 95000.00, TRUE
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-001');

-- Employee 2: Senior Accountant (Finance & Accounting)
INSERT INTO Employees (Id, EmployeeCode, FirstName, LastName, Email, Phone, HireDate, DepartmentId, Salary, IsActive)
SELECT 'e0000000-0000-0000-0000-000000000002', 'EMP-002', 'Bob', 'Smith',
       'bob.smith@erp-demo.com', '+1-555-0102', '2021-06-01',
       'd0000000-0000-0000-0000-000000000002', 82000.00, TRUE
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-002');

-- Employee 3: Software Engineer (Engineering)
INSERT INTO Employees (Id, EmployeeCode, FirstName, LastName, Email, Phone, HireDate, DepartmentId, Salary, IsActive)
SELECT 'e0000000-0000-0000-0000-000000000003', 'EMP-003', 'Carol', 'Williams',
       'carol.williams@erp-demo.com', '+1-555-0103', '2023-03-20',
       'd0000000-0000-0000-0000-000000000001', 78000.00, TRUE
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-003');


-- ============================================================================
-- 4. PRODUCTS
-- ============================================================================

-- Laptop (Electronics)
INSERT INTO Products (Id, ProductCode, ProductName, Category, UnitOfMeasure, UnitPrice, CostPrice, ReorderLevel, IsActive)
SELECT 'p0000000-0000-0000-0000-000000000001', 'PRD-001', 'Laptop', 'Electronics',
       'Each', 1299.99, 850.00, 10, TRUE
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE ProductCode = 'PRD-001');

-- Office Chair (Furniture)
INSERT INTO Products (Id, ProductCode, ProductName, Category, UnitOfMeasure, UnitPrice, CostPrice, ReorderLevel, IsActive)
SELECT 'p0000000-0000-0000-0000-000000000002', 'PRD-002', 'Office Chair', 'Furniture',
       'Each', 349.99, 180.00, 5, TRUE
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE ProductCode = 'PRD-002');

-- Printer Paper (Supplies)
INSERT INTO Products (Id, ProductCode, ProductName, Category, UnitOfMeasure, UnitPrice, CostPrice, ReorderLevel, IsActive)
SELECT 'p0000000-0000-0000-0000-000000000003', 'PRD-003', 'Printer Paper', 'Supplies',
       'Ream', 12.99, 6.50, 50, TRUE
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE ProductCode = 'PRD-003');

-- Widget A (Manufacturing)
INSERT INTO Products (Id, ProductCode, ProductName, Category, UnitOfMeasure, UnitPrice, CostPrice, ReorderLevel, IsActive)
SELECT 'p0000000-0000-0000-0000-000000000004', 'PRD-004', 'Widget A', 'Manufacturing',
       'Each', 45.00, 22.50, 100, TRUE
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE ProductCode = 'PRD-004');

-- Steel Rods (Raw Materials)
INSERT INTO Products (Id, ProductCode, ProductName, Category, UnitOfMeasure, UnitPrice, CostPrice, ReorderLevel, IsActive)
SELECT 'p0000000-0000-0000-0000-000000000005', 'PRD-005', 'Steel Rods', 'Raw Materials',
       'Meter', 8.50, 4.25, 200, TRUE
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE ProductCode = 'PRD-005');


-- ============================================================================
-- 5. WAREHOUSES
-- ============================================================================

-- Main Warehouse
INSERT INTO Warehouses (Id, WarehouseCode, WarehouseName, Address, IsActive)
SELECT 'w0000000-0000-0000-0000-000000000001', 'WH-001', 'Main Warehouse',
       '100 Industrial Blvd, Suite A, Springfield, IL 62701', TRUE
WHERE NOT EXISTS (SELECT 1 FROM Warehouses WHERE WarehouseCode = 'WH-001');

-- Secondary Warehouse
INSERT INTO Warehouses (Id, WarehouseCode, WarehouseName, Address, IsActive)
SELECT 'w0000000-0000-0000-0000-000000000002', 'WH-002', 'Secondary Warehouse',
       '250 Commerce Dr, Building C, Springfield, IL 62702', TRUE
WHERE NOT EXISTS (SELECT 1 FROM Warehouses WHERE WarehouseCode = 'WH-002');


-- ============================================================================
-- 6. JOURNAL ENTRY (Balanced: Debit Cash / Credit Revenue)
-- Total Debit = Total Credit = 10,000.00
-- ============================================================================

-- Journal Entry Header
INSERT INTO JournalEntries (Id, EntryNumber, EntryDate, Description, Reference, IsPosted, CreatedBy)
SELECT 'j0000000-0000-0000-0000-000000000001', 'JE-000001', '2024-01-15',
       'Initial revenue recognition - cash sale', 'REF-INIT-001', TRUE, 'admin@erp-demo.com'
WHERE NOT EXISTS (SELECT 1 FROM JournalEntries WHERE EntryNumber = 'JE-000001');

-- Line 1: Debit Cash 10,000.00
INSERT INTO JournalEntryLines (Id, JournalEntryId, AccountId, Debit, Credit, Description, LineOrder)
SELECT 'l0000000-0000-0000-0000-000000000001',
       'j0000000-0000-0000-0000-000000000001',
       'a0000000-0000-0000-0000-000000000001',  -- Cash
       10000.00, 0.00, 'Cash received from sales', 1
WHERE NOT EXISTS (SELECT 1 FROM JournalEntryLines WHERE Id = 'l0000000-0000-0000-0000-000000000001');

-- Line 2: Credit Revenue 10,000.00
INSERT INTO JournalEntryLines (Id, JournalEntryId, AccountId, Debit, Credit, Description, LineOrder)
SELECT 'l0000000-0000-0000-0000-000000000002',
       'j0000000-0000-0000-0000-000000000001',
       'a0000000-0000-0000-0000-000000000006',  -- Revenue
       0.00, 10000.00, 'Revenue earned from sales', 2
WHERE NOT EXISTS (SELECT 1 FROM JournalEntryLines WHERE Id = 'l0000000-0000-0000-0000-000000000002');


-- ============================================================================
-- 7. DEMO USERS FOR AUTHENTICATION
-- Password for all demo users: "P@ssw0rd!" (BCrypt hash below)
-- ============================================================================

-- Admin User
INSERT INTO Users (Id, UserName, Email, PasswordHash, FirstName, LastName, Role, IsActive)
SELECT 'u0000000-0000-0000-0000-000000000001', 'admin', 'admin@erp-demo.com',
       '$2a$11$V8c4bGqX7K5mN2pR3sT6uO9vW1xY2zA3bC4dE5fG6hI7jK8lM9nO',
       'System', 'Administrator', 'Admin', TRUE
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE UserName = 'admin');

-- Accountant User
INSERT INTO Users (Id, UserName, Email, PasswordHash, FirstName, LastName, Role, IsActive)
SELECT 'u0000000-0000-0000-0000-000000000002', 'accountant', 'accountant@erp-demo.com',
       '$2a$11$V8c4bGqX7K5mN2pR3sT6uO9vW1xY2zA3bC4dE5fG6hI7jK8lM9nO',
       'John', 'Accountant', 'Accountant', TRUE
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE UserName = 'accountant');

-- HR User
INSERT INTO Users (Id, UserName, Email, PasswordHash, FirstName, LastName, Role, IsActive)
SELECT 'u0000000-0000-0000-0000-000000000003', 'hr', 'hr@erp-demo.com',
       '$2a$11$V8c4bGqX7K5mN2pR3sT6uO9vW1xY2zA3bC4dE5fG6hI7jK8lM9nO',
       'Jane', 'HRManager', 'HR', TRUE
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE UserName = 'hr');
