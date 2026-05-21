using ERP.Domain.Enums;
using ERP.Domain.Interfaces;
using Inventory.Domain.Entities;

namespace Inventory.Domain.Interfaces;
public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByCodeAsync(string productCode, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetByCategoryAsync(ProductCategory category, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetReorderNeededAsync(CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string productCode, CancellationToken cancellationToken = default);
}
