using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Models.Interfaces;
using Scalar.AspNetCore;

namespace FocaAi.WebApi.Extensions;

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

                const string schemeName = "BearerAuth"; // consistent name reused in Scalar config
                if (!document.Components.SecuritySchemes.ContainsKey(schemeName))
                {
                    document.Components.SecuritySchemes[schemeName] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Name = "Authorization",
                        Description = "JWT Bearer token. Use the /login endpoint to obtain one."
                    };
                }
                return Task.CompletedTask;
            });
        });
        return services;
    }

    public static IApplicationBuilder AppOpenApiConfig(this IEndpointRouteBuilder app)
    {
        app.MapOpenApi();

        app.MapScalarApiReference(options =>
        {
            options
                .AddDocument("v1")
                .WithTheme(ScalarTheme.Moon)
                .WithDarkMode(true)
                .AddPreferredSecuritySchemes("BearerAuth")
                .AddHttpAuthentication("BearerAuth", auth =>
                {
                    // Placeholder token example (do NOT use in production). Users can paste real JWT here.
                    auth.Token = ""; 
                })
                .WithTitle("FocaAi API")
                .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
                .WithPersistentAuthentication();
        });

        app.MapGet("/", () => Results.Redirect("/scalar"));
        
        return (IApplicationBuilder)app;
    }
}