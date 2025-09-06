using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Caching.Memory;

namespace FocaAi.WebApi.Middleware;

public class TokenRevocationMiddleware
{
    private readonly ILogger<TokenRevocationMiddleware> _logger;
    private readonly IMemoryCache _memoryCache;
    private readonly RequestDelegate _next;

    private static readonly string[] _skipPrefixes =
    {
        "/scalar", "/swagger", "/static", "/assets", "/openapi", "/health"
    };

    public TokenRevocationMiddleware(RequestDelegate next, IMemoryCache memoryCache,
        ILogger<TokenRevocationMiddleware> logger)
    {
        _next = next;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = Normalize(context.Request.Path.Value ?? "/");

        var token = context.Request.Cookies["jwtToken"];

        // Skip logging entirely when no JWT cookie or static/docs paths
        if (string.IsNullOrEmpty(token) || ShouldSkip(path))
        {
            await _next(context);
            return;
        }

        _logger.LogDebug("Token check: {Method} {Path}", method, path);

        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(token);
            var jti = jwtToken?.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti)?.Value;

            if (!string.IsNullOrEmpty(jti) &&
                _memoryCache.TryGetValue(jti, out bool isRevoked) && isRevoked)
            {
                _logger.LogWarning("Revoked token blocked. jti={Jti}", jti);
                await JwtTokenMissingInvalidRequest(context,
                    "API request cancelled - Token has been revoked.");
                return;
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to parse JWT for revocation check");
        }

        await _next(context);
    }

    private static bool ShouldSkip(string path)
    {
        foreach (var p in _skipPrefixes)
            if (path.StartsWith(p, StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    private static string Normalize(string path)
    {
        if (string.IsNullOrEmpty(path)) return "/";
        if (path.Length > 1 && path.EndsWith('/')) return path.TrimEnd('/');
        return path;
    }

    private static async Task JwtTokenMissingInvalidRequest(HttpContext context, string message)
    {
        context.Response.Cookies.Delete("jwtToken");
        context.Response.Cookies.Delete("jwtRefreshToken");
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsync(message);
    }
}