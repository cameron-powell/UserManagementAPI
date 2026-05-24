using System.Net;

namespace UserManagementAPI.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;

    public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for Swagger/OpenAPI endpoints
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/openapi"))
        {
            await _next(context);
            return;
        }

        var token = context.Request.Headers["Authorization"].ToString();

        if (!IsValidToken(token))
        {
            _logger.LogWarning("Unauthorized access attempt with invalid token");
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized" });
            return;
        }

        await _next(context);
    }

    private static bool IsValidToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token) || !token.StartsWith("Bearer "))
            return false;

        var tokenValue = token.Substring("Bearer ".Length).Trim();
        var validTokens = new[] { "test-token-123", "another-valid-token" };
        return validTokens.Contains(tokenValue);
    }
}