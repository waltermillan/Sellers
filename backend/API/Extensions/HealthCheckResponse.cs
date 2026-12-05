using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace API.Extensions;

// Writes the /health result as JSON. Only names, statuses and durations are
// returned: exception details stay out of the response.
public static class HealthCheckResponse
{
    public static Task WriteAsync(HttpContext context, HealthReport report)
    {
        var body = new
        {
            status = report.Status.ToString(),
            totalDurationMs = Math.Round(report.TotalDuration.TotalMilliseconds, 1),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                durationMs = Math.Round(entry.Value.Duration.TotalMilliseconds, 1)
            })
        };

        return context.Response.WriteAsJsonAsync(body);
    }
}
