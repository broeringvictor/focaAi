using Amazon;
using Amazon.SimpleEmail;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using FocaAi.Infrastructure.IdentityContext.InternalServices;
using FocaAi.WebApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using IJwtTokenService = FocaAi.Domain.IdentityContext.UseCases.Contracts.IJwtTokenService;
using JwtTokenService = FocaAi.Infrastructure.IdentityContext.InternalServices.JwtTokenService;

namespace FocaAi.WebApi.Extensions.ServiceBuilder;

public static class ServiceExtensionsEmail
{
    public static void AddEmailSender(this IServiceCollection services, IConfiguration configuration)
    {
        // Prefer Mailosaur SMTP when enabled (useful for tests/demo)
        var useMailosaur = configuration.GetValue<bool>("Mailosaur:Enabled")
                           || string.Equals(Environment.GetEnvironmentVariable("MAILOSAUR_ENABLED"), "true", StringComparison.OrdinalIgnoreCase);
        if (useMailosaur)
        {
            services.AddTransient<IEmailSender<ExtendIdentityUser>, MailosaurSmtpEmailSender>();
            services.AddTransient<IEmailSender, MailosaurSmtpEmailSender>();
        }
        else
        {
            // Email sender (AWS SES)
            var regionName = configuration.GetSection("AWS").GetValue<string>("Region");
            var region = string.IsNullOrWhiteSpace(regionName)
                ? RegionEndpoint.USEast1
                : RegionEndpoint.GetBySystemName(regionName);
            services.AddSingleton<IAmazonSimpleEmailService>(_ => new AmazonSimpleEmailServiceClient(region));
            services.AddTransient<IEmailSender<ExtendIdentityUser>, SesEmailSender>();
            services.AddTransient<IEmailSender, SesEmailSender>();
        }

        // JWT token service required by AuthService
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // Register AuthService for endpoints
        services.AddScoped<IAuthService, AuthService>();
    }
}
