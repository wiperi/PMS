using System;

namespace PMS.Business.Exceptions;

public abstract class BusinessException : Exception
{
    public string ErrorCode { get; }
    public int HttpStatusCode { get; }

    protected BusinessException(string errorCode, string message, int httpStatusCode)
        : base(message)
    {
        ErrorCode = errorCode;
        HttpStatusCode = httpStatusCode;
    }

    protected BusinessException(string errorCode, string message, int httpStatusCode, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        HttpStatusCode = httpStatusCode;
    }
}