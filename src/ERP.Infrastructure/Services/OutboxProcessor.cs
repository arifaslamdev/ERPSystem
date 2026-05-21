using ERP.Domain.Common;
using ERP.Domain.Interfaces;
using ERP.Domain.Outbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ERP.Infrastructure.Services;
public class OutboxProcessorOptions
{
public const string SectionName = "OutboxProcessor";
public TimeSpan ProcessingInterval { get; set; } = TimeSpan.FromSeconds(5);
public int MaxRetries { get; set; } = 3;
public TimeSpan ProcessedMessageRetention { get; set; } = TimeSpan.FromDays(7);
}
public class OutboxProcessor : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxProcessor> _logger;
    private readonly OutboxProcessorOptions _options;
    public OutboxProcessor(
        IServiceProvider serviceProvider,
        ILogger<OutboxProcessor> logger,
        IOptions<OutboxProcessorOptions> options)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Outbox Processor started. Processing interval: {Interval}, Max retries: {MaxRetries}",
            _options.ProcessingInterval,
            _options.MaxRetries);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingMessagesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unhandled exception in outbox processing cycle. " +
                    "Processing will resume on the next interval.");
            }

            try
            {
                await Task.Delay(_options.ProcessingInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // Expected during shutdown — break the loop
                break;
            }
        }

        _logger.LogInformation("Outbox Processor stopped.");
    }
    private async Task ProcessPendingMessagesAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        var outboxRepository = scope.ServiceProvider.GetRequiredService<IOutboxMessageRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var pendingMessages = await outboxRepository.GetPendingAsync(cancellationToken);

        if (pendingMessages.Count == 0)
        {
            return;
        }

        _logger.LogDebug(
            "Processing {MessageCount} pending outbox message(s).",
            pendingMessages.Count);

        foreach (var message in pendingMessages)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            await ProcessSingleMessageAsync(scope, message, outboxRepository, cancellationToken);
        }

        // Commit all changes (processed marks, failure records) in one transaction
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Cleanup old processed messages
        await CleanupProcessedMessagesAsync(outboxRepository, unitOfWork, cancellationToken);
    }
private async Task ProcessSingleMessageAsync(
        IServiceScope scope,
        OutboxMessage message,
        IOutboxMessageRepository outboxRepository,
        CancellationToken cancellationToken)
    {
        // Skip messages that have exceeded max retries (dead-lettered)
        if (message.HasExceededMaxRetries(_options.MaxRetries))
        {
            _logger.LogWarning(
                "Skipping outbox message {MessageId} — exceeded max retries ({RetryCount}/{MaxRetries}). " +
                "Last error: {LastError}",
                message.Id,
                message.RetryCount,
                _options.MaxRetries,
                message.LastError);
            return;
        }

        try
        {
            var domainEvent = DeserializeDomainEvent(message.Type, message.Content);

            if (domainEvent is null)
            {
                message.RecordFailure(
                    $"Failed to deserialize domain event of type '{message.Type}'. " +
                    "The event content may be corrupted or the type may no longer exist.");
                _logger.LogError(
                    "Failed to deserialize outbox message {MessageId} of type {EventType}.",
                    message.Id,
                    message.Type);
                return;
            }

            // Dispatch the deserialized event via MediatR
            var domainEventDispatcher = scope.ServiceProvider
                .GetRequiredService<IDomainEventDispatcher>();

            await domainEventDispatcher.DispatchAsync(domainEvent, cancellationToken);

            // Mark as processed on success
            await outboxRepository.MarkAsProcessedAsync(
                message.Id,
                DateTime.UtcNow,
                cancellationToken);

            _logger.LogInformation(
                "Successfully processed outbox message {MessageId} of type {EventType}.",
                message.Id,
                message.Type);
        }
        catch (Exception ex)
        {
            message.RecordFailure(
                $"Processing failed: {ex.Message}");

            _logger.LogError(ex,
                "Failed to process outbox message {MessageId} of type {EventType}. " +
                "Retry count: {RetryCount}/{MaxRetries}",
                message.Id,
                message.Type,
                message.RetryCount,
                _options.MaxRetries);
        }
    }
private IDomainEvent? DeserializeDomainEvent(string typeName, string content)
    {
        try
        {
            var eventType = Type.GetType(typeName);
            if (eventType is null)
            {
                _logger.LogError(
                    "Could not resolve type '{TypeName}' for outbox message deserialization.",
                    typeName);
                return null;
            }

            var domainEvent = JsonSerializer.Deserialize(content, eventType) as IDomainEvent;

            if (domainEvent is null)
            {
                _logger.LogError(
                    "Deserialization returned null for type '{TypeName}'.",
                    typeName);
            }

            return domainEvent;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex,
                "JSON deserialization error for type '{TypeName}'.",
                typeName);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unexpected error deserializing type '{TypeName}'.",
                typeName);
            return null;
        }
    }
private async Task CleanupProcessedMessagesAsync(
        IOutboxMessageRepository outboxRepository,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        try
        {
            var cutoffDate = DateTime.UtcNow - _options.ProcessedMessageRetention;
            var removedCount = await outboxRepository.RemoveProcessedBeforeAsync(
                cutoffDate, cancellationToken);

            if (removedCount > 0)
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
                _logger.LogInformation(
                    "Cleaned up {RemovedCount} processed outbox message(s) older than {CutoffDate}.",
                    removedCount,
                    cutoffDate);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error during outbox message cleanup. Will retry on next cycle.");
        }
    }
}
