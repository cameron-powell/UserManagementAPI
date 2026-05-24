using System.Diagnostics;

namespace UserManagementAPI.Middleware;

public class LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<LoggingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var httpMethod = context.Request.Method;
        var requestPath = context.Request.Path;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var statusCode = context.Response.StatusCode;

            _logger.LogInformation(
                "HTTP {HttpMethod} {RequestPath} responded with {StatusCode} in {ElapsedMilliseconds}ms",
                httpMethod,
                requestPath,
                statusCode,
                stopwatch.ElapsedMilliseconds
            );
        }
    }
}