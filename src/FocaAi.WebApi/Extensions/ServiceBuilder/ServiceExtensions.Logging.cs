using Serilog;

namespace FocaAi.WebApi.Extensions.ServiceBuilder;

public static class ServiceExtensionsBuilderLogging
{
    public static void AddServicesLogging(this IServiceCollection services, WebApplicationBuilder builder)
    {
        // Remove default providers (Console, Debug, EventSource) to avoid duplicate output with Serilog sinks
        builder.Logging.ClearProviders();

        // Single Serilog registration reading entirely from configuration.
        // Remove explicit WriteTo.Console() (let config decide) and avoid double provider registration.
        builder.Host.UseSerilog((ctx, lc) =>
            lc.ReadFrom.Configuration(ctx.Configuration));
    }
}