using ERP.Domain.Outbox;

namespace ERP.Domain.Interfaces;
public interface IOutboxMessageRepository
{
    Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(Guid messageId, DateTime processedOn, CancellationToken cancellationToken = default);
    Task<int> RemoveProcessedBeforeAsync(DateTime cutoffDate, CancellationToken cancellationToken = default);
}
