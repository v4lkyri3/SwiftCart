using StackExchange.Redis;

namespace SwiftCart.Gateway.Middleware;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RateLimitingMiddleware> _logger;

    public RateLimitingMiddleware(RequestDelegate next, IConnectionMultiplexer redis, ILogger<RateLimitingMiddleware> logger)
    {
        _next = next;
        _redis = redis;
        _logger = logger;
    }

    private static string GetClientKey (HttpContext httpContext)
    {
        var userId = httpContext.User.FindFirst("sub")?.Value;
        if(userId is not null)
        {
            return $"user:{userId}";
        }

        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return $"ip:{ip}";
    }

    public async Task InvokeAsync(HttpContext context)
    {
        const int limit = 10;
        var window = TimeSpan.FromSeconds(60);

        var key = $"ratelimit:{GetClientKey(context)}";

        try
        {
            var db = _redis.GetDatabase();
            var count = await db.StringIncrementAsync(key);

            if (count == 1)
            {
                await db.KeyExpireAsync(key,window);
            }

            if(count > limit)
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.Response.WriteAsync("Too many Requests");
                return;
            }
        }
        catch (RedisException ex)
        {
            _logger.LogWarning(ex,"Redis unavailable, rate limiting skipped!");
        }

        await _next(context);
    }

}