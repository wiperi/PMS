using System.Net;
using System.Text.Json;
using PMS.Business.Exceptions;
using PMS.Business.Helpers;

namespace PMS.API.Middleware;

public class GlobalErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalErrorHandlingMiddleware> _logger;

    public GlobalErrorHandlingMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = CreateErrorResponse(exception);
        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = GetHttpStatusCode(exception);

        LogException(exception, context);

        await context.Response.WriteAsync(jsonResponse);
    }

    private ServiceMessage CreateErrorResponse(Exception exception)
    {
        return exception switch
        {
            BusinessException businessEx => new ServiceMessage
            {
                IsSucceed = false,
                Message = businessEx.Message
            },
            _ => new ServiceMessage
            {
                IsSucceed = false,
                Message = "An error occurred while processing your request."
            }
        };
    }

    private int GetHttpStatusCode(Exception exception)
    {
        return exception switch
        {
            BusinessException businessEx => businessEx.HttpStatusCode,
            _ => (int)HttpStatusCode.InternalServerError
        };
    }

    private void LogException(Exception exception, HttpContext context)
    {
        var requestPath = context.Request.Path;
        var requestMethod = context.Request.Method;

        switch (exception)
        {
            case BusinessException businessEx:
                _logger.LogWarning(businessEx,
                    "Business exception occurred. Path: {RequestPath}, Method: {RequestMethod}, ErrorCode: {ErrorCode}, Message: {Message}",
                    requestPath, requestMethod, businessEx.ErrorCode, businessEx.Message);
                break;
            default:
                _logger.LogError(exception,
                    "Unhandled exception occurred. Path: {RequestPath}, Method: {RequestMethod}, Message: {Message}",
                    requestPath, requestMethod, exception.Message);
                break;
        }
    }
}