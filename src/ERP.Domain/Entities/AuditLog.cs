using ERP.Domain.Common;

namespace ERP.Domain.Entities;

// Tracks authentication attempts and sensitive operations for security monitoring
public class AuditLog : BaseEntity
{
    public string EntityName { get; private set; }
    public string EntityId { get; private set; }
    public string Action { get; private set; }
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public Guid? UserId { get; private set; }
    public string? UserEmail { get; private set; }
    public string IpAddress { get; private set; }
    public string UserAgent { get; private set; }
    public string? Details { get; private set; }

    private AuditLog() : base()
    {
        EntityName = string.Empty;
        EntityId = string.Empty;
        IpAddress = string.Empty;
        UserAgent = string.Empty;
    }

    public static AuditLog Create(
        string entityName,
        string entityId,
        string action,
        Guid? userId,
        string? userEmail,
        string ipAddress,
        string userAgent,
        string? oldValues = null,
        string? newValues = null,
        string? details = null)
    {
        return new AuditLog
        {
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            OldValues = oldValues,
            NewValues = newValues,
            UserId = userId,
            UserEmail = userEmail,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Details = details
        };
    }

    public static AuditLog CreateLoginAttempt(
        string email,
        bool success,
        string reason,
        Guid? userId,
        string ipAddress,
        string userAgent)
    {
        return new AuditLog
        {
            EntityName = "Authentication",
            EntityId = email,
            Action = success ? "LoginSuccess" : "LoginFailed",
            UserId = userId,
            UserEmail = email,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Details = reason
        };
    }

    public static AuditLog CreateSensitiveOperation(
        string entityName,
        string entityId,
        string action,
        Guid userId,
        string userEmail,
        string ipAddress,
        string userAgent,
        string? details = null)
    {
        return new AuditLog
        {
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            UserId = userId,
            UserEmail = userEmail,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Details = details
        };
    }
}