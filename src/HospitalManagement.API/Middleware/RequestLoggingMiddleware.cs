using System.Diagnostics;

namespace HospitalManagement.API.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        var sw = Stopwatch.StartNew();
        _logger.LogInformation(
            "→ {Method} {Path} from {IP}",
            ctx.Request.Method, ctx.Request.Path, ctx.Connection.RemoteIpAddress);

        await _next(ctx);

        sw.Stop();
        _logger.LogInformation(
            "← {StatusCode} in {Elapsed}ms",
            ctx.Response.StatusCode, sw.ElapsedMilliseconds);
    }
}