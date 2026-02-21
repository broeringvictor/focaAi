using Amazon;
using Amazon.SimpleEmail;
using FocaAi.Application;
using FocaAi.Application.PaymentContext.Payments.Geteway;
using FocaAi.Application.Shared.Contracts;
using FocaAi.Application.StudyContext.FlashCard.IA.GenerateEmbeddings.Contracts;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Infrastructure.IdentityContext.UseCases.Auth.JwtToken;
using FocaAi.Infrastructure.PaymentContext.UseCases.Payments;
using FocaAi.Infrastructure.SharedContext.Services;
using FocaAi.WebApi.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

// Usings para os serviços de infraestrutura
// Usings para os contratos do domínio

// Usings para os serviços de envio de e-mail da WebApi


namespace FocaAi.WebApi.Extensions.ServiceBuilder;

/// <summary>
///     Centraliza o registro de serviços da aplicação seguindo uma ordem específica
///     para garantir que as convenções possam ser sobrescritas por registros manuais.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Registra todos os serviços da aplicação, como repositórios, serviços de e-mail e autenticação.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddServicesByConvention()
            .AddSpecializedServices(configuration);

        return services;
    }

    /// <summary>
    ///     Registra serviços básicos por convenção usando o Scrutor.
    /// </summary>
    private static IServiceCollection AddServicesByConvention(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(
                typeof(Application.AssemblyReference).Assembly,
                typeof(Infrastructure.AssemblyReference).Assembly)

            // FINAL CORRECTION: Add filters to ignore DTOs and other specific types.
            .AddClasses(classes => classes.Where(c =>
            {
                // Basic rule: must not be abstract or an interface
                if (c.IsAbstract || c.IsInterface) return false;

                // Rule 1: Ignore MediatR requests
                if (typeof(IBaseRequest).IsAssignableFrom(c)) return false;

                // Rule 2: Ignore classes ending in "Dto"
                if (c.Name.EndsWith("Dto")) return false;

                // Rule 3: Only include actual services and repositories by convention
                return c.Name.EndsWith("Repository") || c.Name.EndsWith("Service");
            }))
            .AsImplementedInterfaces()
            .WithTransientLifetime());

        return services;
    }

    /// <summary>
    ///     Registra serviços especializados ou que exigem um ciclo de vida diferente do padrão.
    /// </summary>
    private static IServiceCollection AddSpecializedServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        var useMailosaur = configuration.GetValue<bool>("Mailosaur:Enabled");
        if (useMailosaur)
        {
            services.AddTransient<IEmailSender<ExtendIdentityUser>, MailosaurSmtpEmailSender>();
            services.AddTransient<IEmailSender, MailosaurSmtpEmailSender>();
        }
        else
        {
            var regionName = configuration["AWS:Region"];
            var region = string.IsNullOrWhiteSpace(regionName)
                ? RegionEndpoint.USEast1
                : RegionEndpoint.GetBySystemName(regionName);

            var accessKey = configuration["AWS:AccessKey"];
            var secretKey = configuration["AWS:SecretKey"];

            if (!string.IsNullOrWhiteSpace(accessKey) && !string.IsNullOrWhiteSpace(secretKey))
            {
                services.AddSingleton<IAmazonSimpleEmailService>(_ =>
                    new AmazonSimpleEmailServiceClient(accessKey, secretKey, region));
            }
            else
            {
                services.AddSingleton<IAmazonSimpleEmailService>(_ => new AmazonSimpleEmailServiceClient(region));
            }

            services.AddTransient<IEmailSender<ExtendIdentityUser>, SesEmailSender>();
            services.AddTransient<IEmailSender, SesEmailSender>();
        }

        // --- SERVIÇOS DE AUTENTICAÇÃO (Ciclo de Vida Específico) ---


        services.AddScoped<IJwtTokenService, Service>();

        services.AddScoped<IJwtWebTokenService, JwtWebTokenService>();
        // Removido: IAuthService e AuthService (arquitetura migrada para MediatR por caso de uso)

        services.AddScoped<IService, Infrastructure.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Service>();

        // Sobrescreve IEmailService para Scoped.
        services.AddScoped<IEmailService, EmailService>();

        // DateTime provider singleton
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        // Payment resolver explicit registration
        services.AddTransient<IPaymentGatewayResolver,
            PaymentGatewayResolver>();

        return services;
    }
}