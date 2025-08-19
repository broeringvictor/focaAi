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

namespace FocaAi.WebApi.IntegrationTests.Support;

public class TestWebAppFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((ctx, cfg) =>
        {
            var mailosaurApiKey = Environment.GetEnvironmentVariable("MAILOSAUR_API_KEY");
            var mailosaurServerId = Environment.GetEnvironmentVariable("MAILOSAUR_SERVER_ID") ?? "a3tuvq9f";
            var mailosaurDomain = Environment.GetEnvironmentVariable("MAILOSAUR_SERVER_DOMAIN") ?? "a3tuvq9f.mailosaur.net";

            var inMemory = new Dictionary<string, string?>
            {
                ["Mailosaur:Enabled"] = string.IsNullOrWhiteSpace(mailosaurApiKey) ? "false" : "true",
                ["Mailosaur:SmtpHost"] = "smtp.mailosaur.net",
                ["Mailosaur:SmtpPort"] = "587",
                ["Mailosaur:SmtpUsername"] = mailosaurApiKey,
                ["Mailosaur:SmtpPassword"] = mailosaurApiKey,
                ["Mailosaur:ServerId"] = mailosaurServerId,
                ["Mailosaur:ServerDomain"] = mailosaurDomain,

                // Provide a dummy OpenAI key so service registration factories don't throw if resolved.
                ["OpenAiConfiguration:ApiKey"] = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "dummy-openai-key"
            };
            cfg.AddInMemoryCollection(inMemory!);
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
