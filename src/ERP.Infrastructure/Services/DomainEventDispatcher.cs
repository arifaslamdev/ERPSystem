using ERP.Domain.Common;
using ERP.Domain.Events;
using ERP.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services;
public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly ILogger<DomainEventDispatcher> _logger;
    private readonly IPublisher _publisher;
    public DomainEventDispatcher(
        ILogger<DomainEventDispatcher> logger,
        IPublisher publisher)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
    }
public async Task DispatchAsync(
        IDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        var eventType = domainEvent.GetType();

        _logger.LogDebug(
            "Dispatching domain event {EventType} ({EventId})",
            eventType.Name,
            domainEvent is DomainEventBase de ? de.Id : "N/A");

        try
        {
            // Publish in-process via MediatR for immediate handlers
            await _publisher.Publish(domainEvent, cancellationToken);
            _logger.LogDebug(
                "Successfully published domain event {EventType} via MediatR.",
                eventType.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error publishing domain event {EventType} via MediatR. " +
                "The outbox message will still be persisted for reliable delivery.",
                eventType.Name);
        }
    }
public async Task DispatchAsync(
        IEnumerable<IDomainEvent> domainEvents,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(domainEvents);

        var eventList = domainEvents.ToList();

        _logger.LogDebug(
            "Dispatching batch of {EventCount} domain event(s).",
            eventList.Count);

        foreach (var domainEvent in eventList)
        {
            await DispatchAsync(domainEvent, cancellationToken);
        }

        _logger.LogDebug(
            "Completed dispatching batch of {EventCount} domain event(s).",
            eventList.Count);
    }
}
