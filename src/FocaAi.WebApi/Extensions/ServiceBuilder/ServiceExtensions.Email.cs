using Amazon;
using Amazon.SimpleEmail;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.WebApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace FocaAi.WebApi.Extensions.ServiceBuilder;

public static class ServiceExtensionsEmail
{
    public static void AddEmailSender(this IServiceCollection services, IConfiguration configuration)
    {
        // Email sender (AWS SES)
        var regionName = configuration.GetSection("AWS").GetValue<string>("Region");
        var region = string.IsNullOrWhiteSpace(regionName)
            ? RegionEndpoint.USEast1
            : RegionEndpoint.GetBySystemName(regionName);
        services.AddSingleton<IAmazonSimpleEmailService>(_ => new AmazonSimpleEmailServiceClient(region));
        services.AddTransient<IEmailSender<ExtendIdentityUser>, SesEmailSender>();
        services.AddTransient<IEmailSender, SesEmailSender>();

        // Register JWT token service for issuing access/refresh tokens
        services.AddScoped<IJwtTokenService, JwtTokenService>();
    }
}
