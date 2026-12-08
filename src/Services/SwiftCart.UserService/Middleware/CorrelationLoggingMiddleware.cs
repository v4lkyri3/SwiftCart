namespace SwiftCart.UserService.Middleware;

public class CorrelationLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationLoggingMiddleware> _logger;
    private const string _headerName = "X-Correlation-Id";

    public CorrelationLoggingMiddleware(RequestDelegate next, ILogger<CorrelationLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    } 

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[_headerName].FirstOrDefault()
            ?? Guid.NewGuid().ToString();

        context.Response.Headers[_headerName] = correlationId;

        using (_logger.BeginScope( new Dictionary<string,object>
        {
            ["CorrelationId"] = correlationId
        }))
        {
            await _next(context);
        }
    }
}