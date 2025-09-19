namespace PMS.Business.Exceptions;

public class ResourceNotFoundException : BusinessException
{
    public ResourceNotFoundException(string resourceType, object id)
        : base("RESOURCE_NOT_FOUND", $"{resourceType} with ID {id} was not found.", 404)
    {
    }

    public ResourceNotFoundException(string message)
        : base("RESOURCE_NOT_FOUND", message, 404)
    {
    }
}