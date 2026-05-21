using ERP.Domain.Entities;
using ERP.Domain.Enums;
using ERP.Domain.Services;
using ERP.Domain.ValueObjects;
using Finance.Domain.Entities;
using HR.Domain.Entities;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Persistence;
public class ErpDbContextInitializer
{
    private readonly ErpDbContext _context;
    private readonly ILogger<ErpDbContextInitializer> _logger;
    private readonly IPasswordHasher _passwordHasher;
    public ErpDbContextInitializer(
        ErpDbContext context,
        ILogger<ErpDbContextInitializer> logger,
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _logger = logger;
        _passwordHasher = passwordHasher;
    }
    public async Task EnsureDatabaseAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Ensuring database exists and migrations are applied...");

        var pendingMigrations = await _context.Database.GetPendingMigrationsAsync(cancellationToken);

        if (pendingMigrations.Any())
        {
            _logger.LogInformation(
                "Applying {MigrationCount} pending migration(s): {Migrations}",
                pendingMigrations.Count(),
                string.Join(", ", pendingMigrations));

            await _context.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            _logger.LogInformation("Database is up to date. No pending migrations.");
        }
    }
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting idempotent seed data insertion...");

        await SeedRolesAsync(cancellationToken);
        await SeedUsersAsync(cancellationToken);
        await SeedChartOfAccountsAsync(cancellationToken);
        await SeedDepartmentsAsync(cancellationToken);
        await SeedEmployeesAsync(cancellationToken);
        await SeedProductsAsync(cancellationToken);
        await SeedWarehousesAsync(cancellationToken);
        await SeedSampleJournalEntryAsync(cancellationToken);

        _logger.LogInformation("Seed data insertion completed.");
    }
private async Task SeedRolesAsync(CancellationToken cancellationToken)
    {
        if (await _context.Roles.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Roles already seeded. Skipping.");
            return;
        }

        var roles = new List<Role>
        {
            Role.Admin(),
            Role.Manager(),
            Role.Employee(),
        };

        await _context.Roles.AddRangeAsync(roles, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded {Count} system roles.", roles.Count);
    }
private async Task SeedUsersAsync(CancellationToken cancellationToken)
    {
        if (await _context.Users.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Users already seeded. Skipping.");
            return;
        }

        var adminRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == "Admin", cancellationToken);
        var managerRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == "Manager", cancellationToken);
        var employeeRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == "Employee", cancellationToken);

        if (adminRole is null || managerRole is null || employeeRole is null)
        {
            _logger.LogWarning("Roles not found. Cannot seed users.");
            return;
        }

        var passwordHash = _passwordHasher.HashPassword("P@ssw0rd");

        var users = new List<AppUser>
        {
            new("admin@erp-demo.com", passwordHash, "Admin", "User"),
            new("manager@erp-demo.com", passwordHash, "Manager", "User"),
            new("user@erp-demo.com", passwordHash, "User", "Demo"),
        };

        await _context.Users.AddRangeAsync(users, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Assign roles to users
        var userRoles = new List<UserRole>
        {
            new(users[0].Id, adminRole.Id), // Admin has Admin role
            new(users[0].Id, managerRole.Id), // Admin also has Manager role
            new(users[1].Id, managerRole.Id), // Manager has Manager role
            new(users[2].Id, employeeRole.Id), // User has Employee role
        };

        await _context.UserRoles.AddRangeAsync(userRoles, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded {Count} users with roles.", users.Count);
    }
private async Task SeedChartOfAccountsAsync(CancellationToken cancellationToken)
    {
        if (await _context.ChartOfAccounts.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Chart of accounts already seeded. Skipping.");
            return;
        }

        var accounts = new List<ChartOfAccount>
        {
            new("1000", "Cash", AccountType.Asset, description: "Cash on hand and in bank"),
            new("1100", "Accounts Receivable", AccountType.Asset, description: "Amounts owed by customers"),
            new("1200", "Inventory", AccountType.Asset, description: "Goods held for sale"),
            new("2000", "Accounts Payable", AccountType.Liability, description: "Amounts owed to suppliers"),
            new("3000", "Owner's Equity", AccountType.Equity, description: "Owner investments and retained earnings"),
            new("4000", "Revenue", AccountType.Revenue, description: "Income from operations"),
            new("5000", "Cost of Goods Sold", AccountType.Expense, description: "Direct cost of goods sold"),
            new("5100", "Salary Expense", AccountType.Expense, description: "Employee compensation"),
            new("5200", "Rent Expense", AccountType.Expense, description: "Facility rental costs"),
        };

        await _context.ChartOfAccounts.AddRangeAsync(accounts, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded {Count} chart of account entries.", accounts.Count);
    }
private async Task SeedDepartmentsAsync(CancellationToken cancellationToken)
    {
        if (await _context.Departments.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Departments already seeded. Skipping.");
            return;
        }

        var departments = new List<Department>
        {
            new("Engineering", "Software engineering and product development"),
            new("Finance & Accounting", "Financial planning, accounting, and treasury"),
        };

        await _context.Departments.AddRangeAsync(departments, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded {Count} departments.", departments.Count);
    }
private async Task SeedEmployeesAsync(CancellationToken cancellationToken)
    {
        if (await _context.Employees.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Employees already seeded. Skipping.");
            return;
        }

        var engineeringDept = await _context.Departments
            .FirstOrDefaultAsync(d => d.Name == "Engineering", cancellationToken);
        var financeDept = await _context.Departments
            .FirstOrDefaultAsync(d => d.Name == "Finance & Accounting", cancellationToken);

        if (engineeringDept is null || financeDept is null)
        {
            _logger.LogWarning("Departments not found. Cannot seed employees.");
            return;
        }

        var employees = new List<Employee>
        {
            new(
                employeeCode: "EMP-001",
                firstName: "Alice",
                lastName: "Johnson",
                email: "alice.johnson@erp-demo.com",
                baseSalary: new Money(120_000m, "USD"),
                hireDate: new DateTime(2022, 3, 15),
                position: "Senior Software Engineer",
                departmentId: engineeringDept.Id),

            new(
                employeeCode: "EMP-002",
                firstName: "Bob",
                lastName: "Smith",
                email: "bob.smith@erp-demo.com",
                baseSalary: new Money(135_000m, "USD"),
                hireDate: new DateTime(2021, 7, 1),
                position: "Engineering Manager",
                departmentId: engineeringDept.Id),

            new(
                employeeCode: "EMP-003",
                firstName: "Carol",
                lastName: "Williams",
                email: "carol.williams@erp-demo.com",
                baseSalary: new Money(95_000m, "USD"),
                hireDate: new DateTime(2023, 1, 10),
                position: "Staff Accountant",
                departmentId: financeDept.Id),
        };

        await _context.Employees.AddRangeAsync(employees, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded {Count} employees.", employees.Count);
    }
private async Task SeedProductsAsync(CancellationToken cancellationToken)
    {
        if (await _context.Products.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Products already seeded. Skipping.");
            return;
        }

        var products = new List<Product>
        {
            new(
                productCode: "RM-STEEL-001",
                name: "Raw Steel Sheet",
                description: "Standard grade steel sheet for manufacturing",
                category: ProductCategory.RawMaterial,
                unitOfMeasure: "KG",
                unitPrice: new Money(150.00m, "USD"),
                reorderLevel: 500),

            new(
                productCode: "FG-LAPTOP-001",
                name: "Enterprise Laptop",
                description: "15-inch business laptop with extended warranty",
                category: ProductCategory.FinishedGood,
                unitOfMeasure: "PCS",
                unitPrice: new Money(1299.99m, "USD"),
                reorderLevel: 20),

            new(
                productCode: "SF-BOARD-001",
                name: "Circuit Board Assembly",
                description: "Partially assembled PCB with soldered components",
                category: ProductCategory.SemiFinished,
                unitOfMeasure: "PCS",
                unitPrice: new Money(45.50m, "USD"),
                reorderLevel: 100),

            new(
                productCode: "CS-TONER-001",
                name: "Printer Toner Cartridge",
                description: "High-yield toner cartridge for office printers",
                category: ProductCategory.Consumable,
                unitOfMeasure: "PCS",
                unitPrice: new Money(89.99m, "USD"),
                reorderLevel: 50),

            new(
                productCode: "SV-CONSULT-001",
                name: "IT Consulting Hour",
                description: "Professional IT consulting and advisory service",
                category: ProductCategory.Service,
                unitOfMeasure: "HRS",
                unitPrice: new Money(200.00m, "USD")),
        };

        await _context.Products.AddRangeAsync(products, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded {Count} products.", products.Count);
    }
private async Task SeedWarehousesAsync(CancellationToken cancellationToken)
    {
        if (await _context.Warehouses.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Warehouses already seeded. Skipping.");
            return;
        }

        var warehouses = new List<Warehouse>
        {
            new(
                code: "WH-MAIN",
                name: "Main Warehouse",
                location: "100 Industrial Parkway, Springfield, IL 62701",
                capacity: 10000),

            new(
                code: "WH-EAST",
                name: "East Coast Distribution",
                location: "250 Harbor Drive, Newark, NJ 07102",
                capacity: 7500),
        };

        await _context.Warehouses.AddRangeAsync(warehouses, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded {Count} warehouses.", warehouses.Count);
    }
private async Task SeedSampleJournalEntryAsync(CancellationToken cancellationToken)
    {
        if (await _context.JournalEntries.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Journal entries already seeded. Skipping.");
            return;
        }

        var cashAccount = await _context.ChartOfAccounts
            .FirstOrDefaultAsync(a => a.AccountCode == "1000", cancellationToken);
        var revenueAccount = await _context.ChartOfAccounts
            .FirstOrDefaultAsync(a => a.AccountCode == "4000", cancellationToken);

        if (cashAccount is null || revenueAccount is null)
        {
            _logger.LogWarning("Chart of accounts not found. Cannot seed journal entry.");
            return;
        }

        // Create a placeholder entry ID for the lines
        var entryId = Guid.NewGuid();

        var lines = new List<JournalEntryLine>
        {
            new(
                journalEntryId: entryId,
                accountId: cashAccount.Id,
                debit: new Money(10_000m, "USD"),
                credit: Money.Zero("USD"),
                description: "Cash received for services"),

            new(
                journalEntryId: entryId,
                accountId: revenueAccount.Id,
                debit: Money.Zero("USD"),
                credit: new Money(10_000m, "USD"),
                description: "Revenue recognized for services rendered"),
        };

        var journalEntry = new JournalEntry(
            entryNumber: "JE-20240101-0001",
            description: "Sample revenue recognition entry",
            entryDate: DateTime.UtcNow,
            lines: lines,
            currency: "USD");

        // Post the journal entry to set it as Posted status
        journalEntry.Post(Guid.Parse("00000000-0000-0000-0000-000000000001"));

        await _context.JournalEntries.AddAsync(journalEntry, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded sample journal entry with balanced lines.");
    }
}

