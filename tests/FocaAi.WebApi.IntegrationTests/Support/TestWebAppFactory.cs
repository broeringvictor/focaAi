using System.Collections.Generic;
using FocaAi.Infrastructure.Data;
using FocaAi.WebApi.IntegrationTests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FocaAi.Domain.IdentityContext.Entities;
using System.IO;

namespace FocaAi.WebApi.IntegrationTests.Support;

public class TestWebAppFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((ctx, cfg) =>
        {
            // Build a temporary configuration including WebApi appsettings to read Mailosaur settings
            var solutionRoot = Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName; // project root
            var webApiPath = Path.Combine(solutionRoot, "src", "FocaAi.WebApi");
            var tempConfig = new ConfigurationBuilder()
                .AddJsonFile(Path.Combine(webApiPath, "appsettings.json"), optional: true)
                .AddJsonFile(Path.Combine(webApiPath, "appsettings.Development.json"), optional: true)
                .AddEnvironmentVariables()
                .Build();

            var apiKey = tempConfig["Mailosaur:ApiKey"];
            var serverId = tempConfig["Mailosaur:ServerId"];
            var serverDomain = tempConfig["Mailosaur:ServerDomain"];

            if (!string.IsNullOrWhiteSpace(apiKey))
                Environment.SetEnvironmentVariable("MAILOSAUR_API_KEY", apiKey);
            if (!string.IsNullOrWhiteSpace(serverId))
                Environment.SetEnvironmentVariable("MAILOSAUR_SERVER_ID", serverId);
            if (!string.IsNullOrWhiteSpace(serverDomain))
                Environment.SetEnvironmentVariable("MAILOSAUR_SERVER_DOMAIN", serverDomain);
        });

        builder.ConfigureServices(services =>
        {
            // Remove DbContext registrations (AppDbContext and its options)
            var toRemoveDb = services.Where(d =>
                d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                d.ServiceType == typeof(AppDbContext) ||
                (d.ServiceType.IsGenericType && d.ServiceType.GetGenericTypeDefinition() == typeof(DbContextOptions<>))
            ).ToList();
            foreach (var d in toRemoveDb) services.Remove(d);

            // Remove EF Core SQL Server provider services if present
            var providerRemovals = services.Where(d =>
                (d.ImplementationType != null && (d.ImplementationType.Namespace?.Contains("Microsoft.EntityFrameworkCore.SqlServer") == true || d.ImplementationType.Assembly.GetName().Name.Contains("Microsoft.EntityFrameworkCore.SqlServer"))) ||
                (d.ServiceType != null && (d.ServiceType.Namespace?.Contains("Microsoft.EntityFrameworkCore.SqlServer") == true || d.ServiceType.Assembly.GetName().Name.Contains("Microsoft.EntityFrameworkCore.SqlServer"))) ||
                (d.ImplementationInstance != null && d.ImplementationInstance.GetType().Assembly.GetName().Name.Contains("Microsoft.EntityFrameworkCore.SqlServer"))
            ).ToList();
            foreach (var d in providerRemovals) services.Remove(d);

            // Re-add AppDbContext using InMemory provider only
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase("TestDb");
                var efSp = new ServiceCollection()
                    .AddEntityFrameworkInMemoryDatabase()
                    .BuildServiceProvider();
                options.UseInternalServiceProvider(efSp);
            });

            // If Mailosaur is NOT enabled, replace IEmailSender with TestEmailSender to avoid real network
            var enabled = Environment.GetEnvironmentVariable("MAILOSAUR_API_KEY");
            if (string.IsNullOrWhiteSpace(enabled))
            {
                var emailSenderDescriptors = services.Where(s => s.ServiceType == typeof(IEmailSender) ||
                                                                 s.ServiceType == typeof(Microsoft.AspNetCore.Identity.IEmailSender<ExtendIdentityUser>))
                                                     .ToList();
                foreach (var d in emailSenderDescriptors)
                    services.Remove(d);

                services.AddSingleton<IEmailSender, TestEmailSender>();
                services.AddSingleton<Microsoft.AspNetCore.Identity.IEmailSender<ExtendIdentityUser>, TestEmailSender>();
            }
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Ensure environment is Development to load appsettings.Development.json
        builder.UseEnvironment(Environments.Development);
        return base.CreateHost(builder);
    }
}
