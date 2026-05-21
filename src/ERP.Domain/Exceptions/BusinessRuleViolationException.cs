namespace ERP.Domain.Exceptions;

public class BusinessRuleViolationException : DomainException
{
    public string RuleName => Code;

    public BusinessRuleViolationException(string code, string message)
        : base(code, message)
    {
    }
}