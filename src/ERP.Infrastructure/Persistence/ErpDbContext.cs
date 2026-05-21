using ERP.Domain.Common;
using ERP.Domain.ValueObjects;
using ERP.Domain.Entities;
using ERP.Domain.Enums;
using ERP.Domain.Events;
using ERP.Domain.Interfaces;
using ERP.Domain.Outbox;
using Finance.Domain.Entities;
using HR.Domain.Entities;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;
using User = ERP.Domain.Entities.AppUser;

namespace ERP.Infrastructure.Persistence;
public class ErpDbContext : DbContext
{
    private readonly IDomainEventDispatcher? _domainEventDispatcher;
    public ErpDbContext(
        DbContextOptions<ErpDbContext> options,
        IDomainEventDispatcher? domainEventDispatcher = null)
        : base(options)
    {
        _domainEventDispatcher = domainEventDispatcher;
    }

    // ─── Finance Module ──────────────────────────────────────────────────────
public DbSet<ChartOfAccount> ChartOfAccounts => Set<ChartOfAccount>();
public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
public DbSet<JournalEntryLine> JournalEntryLines => Set<JournalEntryLine>();

    // ─── Inventory Module ────────────────────────────────────────────────────
public DbSet<Product> Products => Set<Product>();
public DbSet<StockMovement> StockMovements => Set<StockMovement>();
public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    // ─── HR Module ───────────────────────────────────────────────────────────
public DbSet<Employee> Employees => Set<Employee>();
public DbSet<Department> Departments => Set<Department>();
public DbSet<Payroll> Payrolls => Set<Payroll>();

    // ─── Core / Outbox ──────────────────────────────────────────────────────
public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    // ─── Authentication / Authorization ─────────────────────────────────────
public DbSet<User> Users => Set<User>();
public DbSet<Role> Roles => Set<Role>();
public DbSet<UserRole> UserRoles => Set<UserRole>();
public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Core Infrastructure configurations (e.g. OutboxMessage, User, Role)
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ErpDbContext).Assembly);

        // Finance module - use domain entity type (no Infrastructure dependency)
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(Finance.Domain.Entities.ChartOfAccount).Assembly);

        // Inventory module - use domain entity type (no Infrastructure dependency)
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(Inventory.Domain.Entities.Product).Assembly);

        // HR module - use domain entity type (no Infrastructure dependency)
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(HR.Domain.Entities.Employee).Assembly);

        // Explicitly configure relationships between Department and Employee here
        // to avoid ambiguity when external configuration classes are not loaded.
        modelBuilder.Entity<HR.Domain.Entities.Department>(dept =>
        {
            dept.HasKey(d => d.Id);

            dept.HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Departments_Employees_ManagerId");

            dept.HasMany(d => d.Employees)
                .WithOne(e => e.Department)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Employees_Departments_DepartmentId");

            dept.Ignore(d => d.DomainEvents);
        });

        // Ensure EF Core treats our value objects as owned types (no primary key required)
        modelBuilder.Owned<Address>();
        modelBuilder.Owned<Money>();
        modelBuilder.Owned<Period>();
    }
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // 1. Update audit timestamps on all BaseEntity-derived entities
        SetAuditTimestamps();

        // 2. Collect domain events from all tracked aggregate roots
        var aggregateRoots = ChangeTracker
            .Entries<BaseEntity>()
            .Where(e => e.Entity is IAggregateRoot)
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = aggregateRoots
            .SelectMany(ar => ar.DomainEvents)
            .ToList();

        // 3. Clear domain events from aggregates before saving
        foreach (var aggregateRoot in aggregateRoots)
        {
            aggregateRoot.ClearDomainEvents();
        }

        // 4. Add outbox messages for each domain event (within the same transaction)
        foreach (var domainEvent in domainEvents)
        {
            var outboxMessage = new OutboxMessage(
                type: domainEvent.GetType().AssemblyQualifiedName ?? domainEvent.GetType().FullName!,
                content: JsonSerializer.Serialize(domainEvent, domainEvent.GetType()),
                occurredOn: DateTime.UtcNow);

            OutboxMessages.Add(outboxMessage);
        }

        // 5. Persist all changes (including outbox messages) in a single transaction
        var result = await base.SaveChangesAsync(cancellationToken);

        // 6. Dispatch domain events after successful save (in-process notification)
        if (_domainEventDispatcher is not null && domainEvents.Count > 0)
        {
            await _domainEventDispatcher.DispatchAsync(domainEvents, cancellationToken);
        }

        return result;
    }
private void SetAuditTimestamps()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Property(e => e.CreatedAt).CurrentValue = DateTime.UtcNow;
                    entry.Property(e => e.UpdatedAt).CurrentValue = DateTime.UtcNow;
                    break;

                case EntityState.Modified:
                    entry.Property(e => e.UpdatedAt).CurrentValue = DateTime.UtcNow;
                    // Prevent overwriting CreatedAt on update
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    break;
            }
        }
    }
}
