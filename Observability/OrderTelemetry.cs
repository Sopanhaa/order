using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace order.service.Observability;

public static class OrderTelemetry
{
    public const string ServiceName = "order.service";
    public const string ServiceVersion = "1.0.0";

    public static readonly string ServiceInstanceId = Guid.NewGuid().ToString();

    public static readonly ActivitySource Source = new(ServiceName, ServiceVersion);
    public static readonly Meter MeterSource = new(ServiceName, ServiceVersion);

    private static readonly Counter<long> HttpRequests = MeterSource.CreateCounter<long>(
        "order_service.http.requests",
        unit: "{request}",
        description: "Number of completed HTTP requests.");

    private static readonly Counter<long> HttpRequestErrors = MeterSource.CreateCounter<long>(
        "order_service.http.request.errors",
        unit: "{request}",
        description: "Number of HTTP requests completed with a 5xx response.");

    private static readonly Histogram<double> HttpRequestDuration = MeterSource.CreateHistogram<double>(
        "order_service.http.request.duration",
        unit: "s",
        description: "HTTP request duration in seconds.");

    private static readonly Counter<long> OrdersCreated = MeterSource.CreateCounter<long>(
        "order_service.orders.created",
        unit: "{order}",
        description: "Number of orders successfully created.");

    private static readonly Histogram<double> OrderProcessingDuration = MeterSource.CreateHistogram<double>(
        "order_service.orders.processing.duration",
        unit: "s",
        description: "Successful order-creation processing duration in seconds.");

    public static void RecordHttpRequest(
        string method,
        string route,
        int statusCode,
        TimeSpan duration)
    {
        var tags = new TagList
        {
            { "http.request.method", method },
            { "http.route", route },
            { "http.response.status_code", statusCode }
        };

        HttpRequests.Add(1, tags);
        HttpRequestDuration.Record(duration.TotalSeconds, tags);

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            HttpRequestErrors.Add(1, tags);
        }
    }

    public static void RecordOrderCreation(TimeSpan duration)
    {
        OrdersCreated.Add(1);
        OrderProcessingDuration.Record(duration.TotalSeconds);
    }
}
