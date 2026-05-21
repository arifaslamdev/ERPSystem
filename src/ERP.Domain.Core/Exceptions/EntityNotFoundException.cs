namespace ERP.Domain.Core.Exceptions;

public class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityName, Guid entityId)
        : base(
            $"{entityName}.NotFound",
            $"{entityName} with ID '{entityId}' was not found.")
    {
    }

    public EntityNotFoundException(string entityName, string key)
        : base(
            $"{entityName}.NotFound",
            $"{entityName} with key '{key}' was not found.")
    {
    }
}