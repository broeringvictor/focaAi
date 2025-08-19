using Serilog;

namespace FocaAi.WebApi.Extensions.ServiceBuilder
{
    public static class ServiceExtensionsBuilderLogging
    {
        public static void AddServicesLogging(this IServiceCollection services, WebApplicationBuilder builder)
        {
            // Configure Serilog
            builder.Services.AddSerilog(lc => lc
                .WriteTo.Console()
                .ReadFrom.Configuration(builder.Configuration));

            // Load configuration from appsettings.json
            Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .CreateLogger();

            // Clear default logging providers and use Serilog
            builder.Logging.ClearProviders();
            builder.Logging.AddSerilog();
        }
    }
}
