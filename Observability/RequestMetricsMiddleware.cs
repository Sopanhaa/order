using System.Diagnostics;
using Microsoft.AspNetCore.Routing;

namespace order.service.Observability;

public sealed class RequestMetricsMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var startedAt = Stopwatch.GetTimestamp();
        var matchedRoute = GetRoute(context);

        try
        {
            await next(context);
        }
        finally
        {
            var route = GetRoute(context) ?? matchedRoute ?? "unmatched";

            OrderTelemetry.RecordHttpRequest(
                context.Request.Method,
                route,
                context.Response.StatusCode,
                Stopwatch.GetElapsedTime(startedAt));
        }
    }

    private static string? GetRoute(HttpContext context)
    {
        return context.GetEndpoint() is RouteEndpoint routeEndpoint
            ? routeEndpoint.RoutePattern.RawText
            : null;
    }
}
