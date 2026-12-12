using TheTrace.Business.Shared;

namespace TheTrace.Presentation.Middleware;

/// <summary>Kthen përpërgjigje të qarta (pa stack trace) për gabimet e biznesit.</summary>
public sealed class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
            var (status, message) = Map(ex);
            if (status == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(ex, "Gabim i papritur gjatë {Method} {Path}", context.Request.Method, context.Request.Path);
            }
            if (context.Response.HasStarted)
            {
                throw;
            }
            context.Response.Clear();
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new { error = message });
        }
    }

    private static (int Status, string Message) Map(Exception ex) => ex switch
    {
        InvalidInputException => (StatusCodes.Status400BadRequest, ex.Message),
        ArgumentException => (StatusCodes.Status400BadRequest, "Të dhëna të pavlefshme."),
        NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
        ForbiddenException => (StatusCodes.Status403Forbidden, ex.Message),
        BusinessRuleException => (StatusCodes.Status409Conflict, ex.Message),
        AuthenticationFailedException => (StatusCodes.Status401Unauthorized, ex.Message),
        OperationCanceledException => (StatusCodes.Status400BadRequest, "Kërkesa u anulua."),
        _ => (StatusCodes.Status500InternalServerError, "Ndodhi një gabim i brendshëm.")
    };
}


