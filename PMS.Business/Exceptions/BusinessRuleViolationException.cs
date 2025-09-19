namespace PMS.Business.Exceptions;

public class BusinessRuleViolationException : BusinessException
{
    public BusinessRuleViolationException(string rule, string message)
        : base("BUSINESS_RULE_VIOLATION", $"Business rule '{rule}' violated: {message}", 422)
    {
    }

    public BusinessRuleViolationException(string message)
        : base("BUSINESS_RULE_VIOLATION", message, 422)
    {
    }
}