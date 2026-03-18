using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace ClinicBooking.Api.MiddleWare;

public class ExceptionsMiddleware
{
    private readonly RequestDelegate next;
    private readonly IHostEnvironment environment;
    private readonly IMemoryCache memoryCache;
    private readonly ILogger<ExceptionsMiddleware> logger;
    private readonly TimeSpan rateLimitWindow = TimeSpan.FromSeconds(10);

    public ExceptionsMiddleware(RequestDelegate next, IHostEnvironment environment, IMemoryCache memoryCache, ILogger<ExceptionsMiddleware> logger)
    {
        this.next = next;
        this.environment = environment;
        this.memoryCache = memoryCache;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            if (!IsRequestAllowed(context))
            {
                logger.LogWarning("Rate limited request from {Ip} {Method} {Path}", context.Connection.RemoteIpAddress, context.Request.Method, context.Request.Path);

                context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                context.Response.ContentType = "application/json";

                var response = new ApiException((int)HttpStatusCode.TooManyRequests, "Too Many Response, please try again later");
                await context.Response.WriteAsJsonAsync(response);
                return;
            }

            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var response = environment.IsDevelopment()
                ? new ApiException((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace)
                : new ApiException((int)HttpStatusCode.InternalServerError, ex.Message);

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }

    private bool IsRequestAllowed(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var cacheKey = $"Rate:{ip}";
        var dateNow = DateTime.Now;

        var (timestamp, count) = memoryCache.GetOrCreate(cacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = rateLimitWindow;
            return (timestamp: dateNow, count: 0);
        });

        if (dateNow - timestamp < rateLimitWindow)
        {
            if (count >= 8)
            {
                return false;
            }

            memoryCache.Set(cacheKey, (timestamp, count + 1), rateLimitWindow);
        }
        else
        {
            memoryCache.Set(cacheKey, (dateNow, 0), rateLimitWindow);
        }

        return true;
    }
}
