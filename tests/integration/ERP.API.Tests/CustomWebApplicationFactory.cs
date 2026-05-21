using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ERP.Infrastructure.Persistence;
using ERP.Domain.Enums;
using ERP.Domain.ValueObjects;
using Finance.Domain.Entities;
using HR.Domain.Entities;
using Inventory.Domain.Entities;

namespace ERP.API.Tests;

/// <summary>
/// Custom WebApplicationFactory that configures the test server with:
/// - InMemory database (no real database dependency)
/// - Overridden services for integration testing
/// - Test-specific configuration
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    /// <summary>
    /// Unique database name per factory instance to ensure test isolation.
    /// Each test class gets its own in-memory database.
    /// </summary>
    private readonly string _databaseName = $"ERPTestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // ====================================================================
            // Replace the real DbContext with InMemory database
            // ====================================================================
            services.RemoveAll<DbContextOptions<ErpDbContext>>();
            services.RemoveAll<ErpDbContext>();

            services.AddDbContext<ErpDbContext>(options =>
            {
                options.UseInMemoryDatabase(_databaseName);
                options.EnableSensitiveDataLogging();
            });

            // ====================================================================
            // Build the service provider and seed the in-memory database
            // ====================================================================
            var sp = services.BuildServiceProvider();

            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<ErpDbContext>();

            // Ensure the database is created
            db.Database.EnsureCreated();

            // Seed test data using proper entity constructors
            SeedTestData(db);
        });

        base.ConfigureWebHost(builder);
    }

    /// <summary>
    /// Seeds the in-memory database with test data required for integration tests.
    /// Uses proper entity constructors and value objects.
    /// </summary>
    private static void SeedTestData(ErpDbContext db)
    {
        // Seed chart of accounts
        if (!db.ChartOfAccounts.Any())
        {
            db.ChartOfAccounts.AddRange(
                new ChartOfAccount("1000", "Cash", AccountType.Asset, currency: "USD"),
                new ChartOfAccount("1100", "Accounts Receivable", AccountType.Asset, currency: "USD"),
                new ChartOfAccount("1200", "Inventory", AccountType.Asset, currency: "USD"),
                new ChartOfAccount("2000", "Accounts Payable", AccountType.Liability, currency: "USD"),
                new ChartOfAccount("3000", "Owner's Equity", AccountType.Equity, currency: "USD"),
                new ChartOfAccount("4000", "Revenue", AccountType.Revenue, currency: "USD"),
                new ChartOfAccount("5000", "Cost of Goods Sold", AccountType.Expense, currency: "USD"),
                new ChartOfAccount("5100", "Salary Expense", AccountType.Expense, currency: "USD"),
                new ChartOfAccount("5200", "Rent Expense", AccountType.Expense, currency: "USD")
            );
        }

        // Seed departments
        if (!db.Departments.Any())
        {
            db.Departments.AddRange(
                new Department("Engineering", "Software engineering and product development"),
                new Department("Finance & Accounting", "Financial planning, accounting, and compliance")
            );
        }

        // Seed products
        if (!db.Products.Any())
        {
            db.Products.AddRange(
                new Product("PRD-001", "Laptop", "High-performance laptop", ProductCategory.Electronics, "Each", new Money(1299.99m, "USD"), 10),
                new Product("PRD-002", "Office Chair", "Ergonomic office chair", ProductCategory.Furniture, "Each", new Money(349.99m, "USD"), 5),
                new Product("PRD-003", "Printer Paper", "A4 printer paper", ProductCategory.Supplies, "Ream", new Money(12.99m, "USD"), 50)
            );
        }

        // Seed warehouses
        if (!db.Warehouses.Any())
        {
            db.Warehouses.AddRange(
                new Warehouse("WH-001", "Main Warehouse", "100 Industrial Blvd, Springfield, IL 62701"),
                new Warehouse("WH-002", "Secondary Warehouse", "250 Commerce Dr, Springfield, IL 62702")
            );
        }

        db.SaveChanges();
    }
}
