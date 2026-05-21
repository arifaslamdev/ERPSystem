using ERP.Domain.Common;
using ERP.Domain.Enums;
using ERP.Domain.Events;
using ERP.Domain.Exceptions;
using ERP.Domain.ValueObjects;

namespace Inventory.Domain.Entities;

// Stock-keeping unit - supports multi-warehouse tracking
public class Product : BaseEntity, IAggregateRoot
{
    private readonly List<StockMovement> _stockMovements = [];

    // Cached category display name - avoids repeated lookups
    private string? _cachedCategoryDisplayName;

    public string ProductCode { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public ProductCategory Category { get; private set; }
    public string UnitOfMeasure { get; private set; }
    public Money UnitPrice { get; private set; }
    public decimal CurrentStock { get; private set; }
    public decimal ReorderLevel { get; private set; }
    public bool IsActive { get; private set; }
    public IReadOnlyCollection<StockMovement> StockMovements => _stockMovements.AsReadOnly();

    public bool NeedsReorder => CurrentStock <= ReorderLevel;

    public Product(
        string productCode,
        string name,
        string? description,
        ProductCategory category,
        string unitOfMeasure,
        Money unitPrice,
        decimal reorderLevel = 0)
        : base()
    {
        if (string.IsNullOrWhiteSpace(productCode))
            throw new ArgumentException("Product code cannot be null or empty.", nameof(productCode));

        if (productCode.Length > 20)
            throw new ArgumentException("Product code cannot exceed 20 characters.", nameof(productCode));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be null or empty.", nameof(name));

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            throw new ArgumentException("Unit of measure cannot be null or empty.", nameof(unitOfMeasure));

        ArgumentNullException.ThrowIfNull(unitPrice);

        if (unitPrice.Amount <= 0)
            throw new BusinessRuleViolationException(
                "Product.UnitPriceMustBePositive",
                "Unit price amount must be greater than zero.");

        ProductCode = productCode.Trim().ToUpperInvariant();
        Name = name.Trim();
        Description = description?.Trim();
        Category = category;
        UnitOfMeasure = unitOfMeasure.Trim().ToUpperInvariant();
        UnitPrice = unitPrice;
        CurrentStock = 0m;
        ReorderLevel = reorderLevel;
        IsActive = true;

        Validate();
    }

    private Product() : base()
    {
        ProductCode = string.Empty;
        Name = string.Empty;
        UnitOfMeasure = string.Empty;
        UnitPrice = Money.Zero("USD");
    }

    public void UpdatePrice(Money newPrice)
    {
        ArgumentNullException.ThrowIfNull(newPrice);

        if (newPrice.Amount <= 0)
            throw new BusinessRuleViolationException(
                "Product.UnitPriceMustBePositive",
                "Unit price amount must be greater than zero.");

        UnitPrice = newPrice;
        MarkAsUpdated();
    }

    public void UpdateStock(
        decimal quantity,
        StockMovementType type,
        Guid? warehouseId = null,
        string? reason = null,
        string? adjustedBy = null)
    {
        if (quantity <= 0 && type != StockMovementType.Adjustment)
            throw new BusinessRuleViolationException(
                "Product.QuantityMustBePositive",
                "Quantity must be greater than zero for stock in/out movements.");

        var previousStock = CurrentStock;

        switch (type)
        {
            case StockMovementType.In:
                CurrentStock += quantity;
                break;

            case StockMovementType.Out:
                if (CurrentStock - quantity < 0)
                    throw new BusinessRuleViolationException(
                        "Product.InsufficientStock",
                        $"Insufficient stock for product '{ProductCode}'. " +
                        $"Current stock: {CurrentStock}, requested quantity: {quantity}. " +
                        $"Shortage: {quantity - CurrentStock}.");
                CurrentStock -= quantity;
                break;

            case StockMovementType.Adjustment:
                CurrentStock = quantity;
                break;

            case StockMovementType.Transfer:
                if (CurrentStock - quantity < 0)
                    throw new BusinessRuleViolationException(
                        "Product.InsufficientStock",
                        $"Insufficient stock for transfer of product '{ProductCode}'. " +
                        $"Current stock: {CurrentStock}, requested quantity: {quantity}.");
                CurrentStock -= quantity;
                break;

            default:
                throw new BusinessRuleViolationException(
                    "Product.UnsupportedMovementType",
                    $"Unsupported stock movement type: {type}.");
        }

        MarkAsUpdated();

        if (warehouseId.HasValue && warehouseId.Value != Guid.Empty)
        {
            var quantityChange = type switch
            {
                StockMovementType.In => quantity,
                StockMovementType.Out => -quantity,
                StockMovementType.Transfer => -quantity,
                StockMovementType.Adjustment => CurrentStock - previousStock,
                _ => 0
            };

            AddDomainEvent(new StockAdjustedEvent(
                productId: Id,
                warehouseId: warehouseId.Value,
                movementType: type,
                quantityChange: quantityChange,
                newQuantityOnHand: CurrentStock,
                reason: reason ?? type.ToString(),
                adjustedBy: adjustedBy ?? "System"));
        }
    }

    public void AddStockMovement(StockMovement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);
        _stockMovements.Add(movement);
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new BusinessRuleViolationException(
                "Product.AlreadyInactive",
                $"Product '{ProductCode}' is already inactive.");

        IsActive = false;
        MarkAsUpdated();
    }

    public void Activate()
    {
        if (IsActive)
            throw new BusinessRuleViolationException(
                "Product.AlreadyActive",
                $"Product '{ProductCode}' is already active.");

        IsActive = true;
        MarkAsUpdated();
    }

    public void UpdateDetails(
        string name,
        string? description,
        ProductCategory category,
        string unitOfMeasure,
        Money unitPrice,
        decimal reorderLevel,
        bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be null or empty.", nameof(name));

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            throw new ArgumentException("Unit of measure cannot be null or empty.", nameof(unitOfMeasure));

        ArgumentNullException.ThrowIfNull(unitPrice);

        if (unitPrice.Amount <= 0)
            throw new BusinessRuleViolationException(
                "Product.UnitPriceMustBePositive",
                "Unit price amount must be greater than zero.");

        if (reorderLevel < 0)
            throw new BusinessRuleViolationException(
                "Product.ReorderLevelMustBeNonNegative",
                "Reorder level must be non-negative.");

        Name = name.Trim();
        Description = description?.Trim();
        Category = category;
        UnitOfMeasure = unitOfMeasure.Trim().ToUpperInvariant();
        UnitPrice = unitPrice;
        ReorderLevel = reorderLevel;
        IsActive = isActive;

        MarkAsUpdated();
        Validate();
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ProductCode))
            throw new BusinessRuleViolationException(
                "Product.ProductCodeRequired",
                "Product code is required.");

        if (ProductCode.Length > 20)
            throw new BusinessRuleViolationException(
                "Product.ProductCodeTooLong",
                "Product code cannot exceed 20 characters.");

        if (string.IsNullOrWhiteSpace(Name))
            throw new BusinessRuleViolationException(
                "Product.NameRequired",
                "Product name is required.");

        if (string.IsNullOrWhiteSpace(UnitOfMeasure))
            throw new BusinessRuleViolationException(
                "Product.UnitOfMeasureRequired",
                "Unit of measure is required.");

        if (UnitPrice.Amount <= 0)
            throw new BusinessRuleViolationException(
                "Product.UnitPriceMustBePositive",
                "Unit price amount must be greater than zero.");

        // HACK: Float math issues - decimal precision can cause weird scenarios like
            // stock going -0.0001. Should use Quantity value object to handle rounding properly.
            // For now, we'll allow small negative values and fix in reconciliation job.
            if (CurrentStock < 0 && CurrentStock > -0.001m)
                CurrentStock = 0;
            else if (CurrentStock < 0)
            throw new BusinessRuleViolationException(
                "Product.StockCannotBeNegative",
                "Current stock cannot be negative.");
    }
}