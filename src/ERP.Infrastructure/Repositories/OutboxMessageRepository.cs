using ERP.Domain.Interfaces;
using ERP.Domain.Outbox;
using ERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;
public class OutboxMessageRepository : IOutboxMessageRepository
{
    private readonly ErpDbContext _context;
    public OutboxMessageRepository(ErpDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
public async Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        await _context.OutboxMessages.AddAsync(message, cancellationToken);
    }
public async Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(
        CancellationToken cancellationToken = default)
    {
        var pendingMessages = await _context.OutboxMessages
            .Where(m => m.ProcessedOn == null)
            .OrderBy(m => m.OccurredOn)
            .ToListAsync(cancellationToken);

        return pendingMessages.AsReadOnly();
    }
public async Task MarkAsProcessedAsync(
        Guid messageId,
        DateTime processedOn,
        CancellationToken cancellationToken = default)
    {
        var message = await _context.OutboxMessages
            .FirstOrDefaultAsync(m => m.Id == messageId, cancellationToken);

        if (message is not null)
        {
            message.MarkAsProcessed(processedOn);
        }
    }
public async Task<int> RemoveProcessedBeforeAsync(
        DateTime cutoffDate,
        CancellationToken cancellationToken = default)
    {
        var processedMessages = await _context.OutboxMessages
            .Where(m => m.ProcessedOn != null && m.ProcessedOn < cutoffDate)
            .ToListAsync(cancellationToken);

        _context.OutboxMessages.RemoveRange(processedMessages);

        return processedMessages.Count;
    }
}
