namespace ERP.Domain.Core.Exceptions;

public class BusinessRuleViolationException : DomainException
{
    public BusinessRuleViolationException(string code, string message)
        : base(code, message)
    {
    }
}