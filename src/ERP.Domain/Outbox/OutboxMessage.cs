using ERP.Domain.Common;

namespace ERP.Domain.Outbox;

// Outbox pattern for reliable event publishing - see https://docs.microsoft.com/en-us/architecture/patterns/transactional-outbox
public class OutboxMessage : BaseEntity, IAggregateRoot
{
    public string Type { get; private set; }
    public string Content { get; private set; }
    public DateTime OccurredOn { get; private set; }
    public DateTime? ProcessedOn { get; private set; }
    public int RetryCount { get; private set; }
    public string? LastError { get; private set; }
    public bool IsProcessed => ProcessedOn.HasValue;

    public OutboxMessage(string type, string content, DateTime occurredOn) : base()
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Message type is required.", nameof(type));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Message content is required.", nameof(content));

        Type = type;
        Content = content;
        OccurredOn = occurredOn;
        RetryCount = 0;
    }

    public void MarkAsProcessed(DateTime processedOn)
    {
        if (IsProcessed)
            throw new InvalidOperationException($"Message {Id} already processed.");

        ProcessedOn = processedOn;
        LastError = null;
        MarkAsUpdated();
    }

    public void RecordFailure(string error)
    {
        ArgumentNullException.ThrowIfNull(error);

        RetryCount++;
        LastError = error;
        MarkAsUpdated();
    }

    public bool HasExceededMaxRetries(int maxRetries) => RetryCount >= maxRetries;
}