namespace PMS.Business.Exceptions;

public class BusinessConflictException : BusinessException
{
    public BusinessConflictException(string message)
        : base("CONFLICT", message, 409)
    {
    }

    public BusinessConflictException(string resource, string reason)
        : base("CONFLICT", $"Conflict with {resource}: {reason}", 409)
    {
    }
}