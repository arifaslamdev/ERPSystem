using ERP.Domain.Common;

namespace ERP.Domain.Events;
public abstract class DomainEventBase : IDomainEvent
{
public Guid Id { get; }
public DateTime OccurredAt { get; }

    protected DomainEventBase()
    {
        Id = Guid.NewGuid();
        OccurredAt = DateTime.UtcNow;
    }

    protected DomainEventBase(Guid id, DateTime occurredAt)
    {
        Id = id == Guid.Empty
            ? throw new ArgumentException("Domain event ID cannot be an empty GUID.", nameof(id))
            : id;
        OccurredAt = occurredAt;
    }
}
