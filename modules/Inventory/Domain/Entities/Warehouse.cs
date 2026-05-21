using ERP.Domain.Common;
using ERP.Domain.Exceptions;

namespace Inventory.Domain.Entities;

// Warehouse location for inventory storage
public class Warehouse : BaseEntity, IAggregateRoot
{
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string? Location { get; private set; }
    public bool IsActive { get; private set; }
    public decimal? Capacity { get; private set; }

    public Warehouse(
        string code,
        string name,
        string? location = null,
        decimal? capacity = null)
        : base()
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Warehouse code is required.", nameof(code));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Warehouse name is required.", nameof(name));

        // Capacity can be null (unlimited) - common in real scenarios
        if (capacity.HasValue && capacity.Value < 0)
            throw new BusinessRuleViolationException(
                "Warehouse.NegativeCapacity",
                "Capacity cannot be negative.");

        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Location = location?.Trim();
        Capacity = capacity;
        IsActive = true;
    }

    // Private for OR/M
    private Warehouse() : base()
    {
        Code = string.Empty;
        Name = string.Empty;
    }

    // No Activate/Deactivate - instead use UpdateDetails with IsActive parameter
    // Simpler API, fewer methods

    public void UpdateDetails(string name, string? location = null, decimal? capacity = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Warehouse name is required.", nameof(name));

        if (capacity.HasValue && capacity.Value < 0)
            throw new BusinessRuleViolationException(
                "Warehouse.NegativeCapacity",
                "Capacity cannot be negative.");

        Name = name.Trim();
        Location = location?.Trim();
        Capacity = capacity;
        MarkAsUpdated();
    }
}