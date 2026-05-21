using ERP.Domain.Interfaces;
using Inventory.Domain.Entities;

namespace Inventory.Domain.Interfaces;
public interface IWarehouseRepository : IRepository<Warehouse>
{
    Task<Warehouse?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
