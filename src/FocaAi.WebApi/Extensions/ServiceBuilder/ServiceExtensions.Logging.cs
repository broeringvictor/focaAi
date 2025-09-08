using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace FocaAi.WebApi.Extensions.ServiceBuilder;

public static class ServiceExtensionsBuilderLogging
{
    public static void AddServicesLogging(this IServiceCollection services, WebApplicationBuilder builder)
    {
        // Ensure HttpContextAccessor available for enrichers BEFORE logger build
        services.AddHttpContextAccessor();

        // Remove default providers (Console, Debug, EventSource) to avoid duplicate output with Serilog sinks
        builder.Logging.ClearProviders();

        // Single Serilog registration reading entirely from configuration.
        // Remove explicit WriteTo.Console() (let config decide) and avoid double provider registration.
        builder.Host.UseSerilog((ctx, svcs, lc) =>
        {
            var httpAccessor = svcs.GetRequiredService<IHttpContextAccessor>();
            lc.ReadFrom.Configuration(ctx.Configuration)
              .Enrich.FromLogContext()
              .Enrich.With(new UserIdEnricher(httpAccessor))
              .Enrich.With(new FallbackLogEnricher());
        });
    }
}

internal sealed class UserIdEnricher : ILogEventEnricher
{
    private readonly IHttpContextAccessor _accessor;
    public UserIdEnricher(IHttpContextAccessor accessor) => _accessor = accessor;
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory factory)
    {
        if (logEvent.Properties.ContainsKey("UserId")) return; // already set
        var ctx = _accessor.HttpContext;
        string userId = "startup"; // fallback for startup (was 'system')
        if (ctx?.User?.Identity?.IsAuthenticated == true)
        {
            userId = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                     ?? ctx.User.FindFirst("sub")?.Value
                     ?? ctx.User.FindFirst("id")?.Value
                     ?? "anon";
        }
        logEvent.AddPropertyIfAbsent(factory.CreateProperty("UserId", string.IsNullOrWhiteSpace(userId) ? "anon" : userId));
    }
}

internal sealed class FallbackLogEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory factory)
    {
        if (!logEvent.Properties.ContainsKey("CorrelationId"))
            logEvent.AddPropertyIfAbsent(factory.CreateProperty("CorrelationId", "startup"));
        if (!logEvent.Properties.ContainsKey("RequestMethod"))
            logEvent.AddPropertyIfAbsent(factory.CreateProperty("RequestMethod", "-"));
        if (!logEvent.Properties.ContainsKey("RequestPath"))
            logEvent.AddPropertyIfAbsent(factory.CreateProperty("RequestPath", "-"));
    }
}