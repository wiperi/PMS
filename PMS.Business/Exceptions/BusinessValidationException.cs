namespace PMS.Business.Exceptions;

public class BusinessValidationException : BusinessException
{
    public BusinessValidationException(string message)
        : base("VALIDATION_ERROR", message, 400)
    {
    }

    public BusinessValidationException(string field, string message)
        : base("VALIDATION_ERROR", $"Validation failed for field '{field}': {message}", 400)
    {
    }
}