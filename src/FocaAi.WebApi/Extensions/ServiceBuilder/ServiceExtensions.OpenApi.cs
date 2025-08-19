using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Models.Interfaces;
using Scalar.AspNetCore;

namespace FocaAi.WebApi.Extensions.ServiceBuilder;

public static class OpenApiExtensions
{
    public static IServiceCollection OpenApiServices(this IServiceCollection services)
    {
        
        services.AddEndpointsApiExplorer();
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                const string schemeName = "Bearer";
                if (!document.Components.SecuritySchemes.ContainsKey(schemeName))
                {
                    document.Components.SecuritySchemes[schemeName] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Name = "Authorization",
                        Description = "JWT Bearer token. Use the /login endpoint to obtain um token."
                    };
                }
                return Task.CompletedTask;
            });
        });
        return services;
    }


}