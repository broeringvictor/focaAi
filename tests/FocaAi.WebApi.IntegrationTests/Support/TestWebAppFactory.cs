using System.Collections.Generic;
using FocaAi.Infrastructure.Data; // still referenced for potential other services
using FocaAi.WebApi.IntegrationTests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc.Testing;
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
        // Set test flag for InMemory DB before building host so AddDatabase picks it up
        Environment.SetEnvironmentVariable("FOCA_TEST_INMEMORY", "1");

        builder.ConfigureAppConfiguration((ctx, cfg) =>
        {
            var solutionRoot = Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName; // project root
            var webApiPath = Path.Combine(solutionRoot, "src", "FocaAi.WebApi");
            var tempConfig = new ConfigurationBuilder()
                .AddJsonFile(Path.Combine(webApiPath, "appsettings.json"), optional: true)
                .AddJsonFile(Path.Combine(webApiPath, "appsettings.Development.json"), optional: true)
                .AddEnvironmentVariables()
                .Build();

            var apiKey = tempConfig["Mailosaur:ApiKey"]; var serverId = tempConfig["Mailosaur:ServerId"]; var serverDomain = tempConfig["Mailosaur:ServerDomain"]; if (!string.IsNullOrWhiteSpace(apiKey)) Environment.SetEnvironmentVariable("MAILOSAUR_API_KEY", apiKey); if (!string.IsNullOrWhiteSpace(serverId)) Environment.SetEnvironmentVariable("MAILOSAUR_SERVER_ID", serverId); if (!string.IsNullOrWhiteSpace(serverDomain)) Environment.SetEnvironmentVariable("MAILOSAUR_SERVER_DOMAIN", serverDomain);
        });

        builder.ConfigureServices(services =>
        {
            // Replace email sender when Mailosaur not configured
            var enabled = Environment.GetEnvironmentVariable("MAILOSAUR_API_KEY");
            if (string.IsNullOrWhiteSpace(enabled))
            {
                var emailSenderDescriptors = services.Where(s => s.ServiceType == typeof(IEmailSender) ||
                                                                 s.ServiceType == typeof(Microsoft.AspNetCore.Identity.IEmailSender<ExtendIdentityUser>))
                                                     .ToList();
                foreach (var d in emailSenderDescriptors) services.Remove(d);
                services.AddSingleton<IEmailSender, TestEmailSender>();
                services.AddSingleton<Microsoft.AspNetCore.Identity.IEmailSender<ExtendIdentityUser>, TestEmailSender>();
            }
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);
        return base.CreateHost(builder);
    }
}
