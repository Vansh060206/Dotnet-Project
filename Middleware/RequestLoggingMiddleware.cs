using System.Diagnostics;
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext c)
    {
        var stopwatch = Stopwatch.StartNew();
        await _next(c);
        stopwatch.Stop();
        var correlationId = c.Items["CorrelationId"];
        _logger.LogInformation(
     "[{CorrelationId}] {Method} {Path} returned {StatusCode} in {ElapsedMs} ms",
     correlationId,
     c.Request.Method,
     c.Request.Path,
     c.Response.StatusCode,
     stopwatch.ElapsedMilliseconds
 );
    }
}
