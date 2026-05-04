using System.Net;
using System.Text.Json;
using NexCore.Shared.Exceptions;
namespace NexCore.Auth.Middleware;
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger) { _next = next; _logger = logger; }

    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex) { await HandleExceptionAsync(context, ex); }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            NexCoreValidationException ve => (422, ve.Message, ve.Errors),
            NotFoundException nfe => (404, nfe.Message, (List<string>?)null),
            UnauthorizedException ue => (401, ue.Message, (List<string>?)null),
            ForbiddenException fe => (403, fe.Message, (List<string>?)null),
            BusinessRuleException be => (400, be.Message, (List<string>?)null),
            NexCoreException ne => (ne.StatusCode, ne.Message, (List<string>?)null),
            _ => (500, "Beklenmedik bir hata olustu.", (List<string>?)null)
        };

        if (statusCode == 500) _logger.LogError(exception, "Unhandled exception");

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        var response = new { statusCode, message, errors };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
