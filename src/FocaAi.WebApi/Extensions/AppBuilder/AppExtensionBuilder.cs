using FocaAi.WebApi.Endpoints.Identity;
using FocaAi.WebApi.Endpoints.Internal;
using FocaAi.WebApi.Endpoints.Study;
using FocaAi.WebApi.Endpoints.ProductContext; // atualizado para expor MapProductApiV1
using FocaAi.WebApi.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Scalar.AspNetCore;

namespace FocaAi.WebApi.Extensions.AppBuilder;

public static class AppExtensionBuilder
{
    public static void ConfigureMiddleware(this IApplicationBuilder app, IHostEnvironment env)
    {
        // Em desenvolvimento, mostre detalhes de exceções
        if (env.IsDevelopment()) app.UseDeveloperExceptionPage();

        // Apply CORS as early as possible so headers are present even if later middleware short-circuits
        app.UseCors("AllowSpecificOrigins");

        // Correlation Id middleware (adiciona/enriquece CorrelationId em cada requisição)
        app.UseMiddleware<CorrelationIdMiddleware>();

        // add middleware for global (API) error handling
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // add middleware to verify JWT hasn't been revoked
        app.UseMiddleware<TokenRevocationMiddleware>();

        // request logging (timing + status) - ignores /health
        app.UseMiddleware<RequestLoggingMiddleware>();

        // add API Output Caching
        app.UseOutputCache();

        app.UseHttpsRedirection();

        // apply security middleware
        app.UseAuthentication(); // Authenticate the token
        app.UseAuthorization(); // Authorize based on roles/policies
    }

    public static void ConfigureEndpoints(this WebApplication app)
    {
        // Endpoint de health para verificar rapidamente se está respondendo
        app.MapGet("/health", () => Results.Ok("OK"));

        // Map all identity-related endpoints through IdentityApiV1
        app.MapIdentityApiV1();
        app.MapStudyApiV1();
        app.MapProductApiV1();
        app.MapInternalApiV1();
    }

    public static IApplicationBuilder AppOpenApiConfig(this IEndpointRouteBuilder app)
    {
        app.MapOpenApi();

        app.MapScalarApiReference(options =>
        {
            options
                .AddDocument("v1")
                .WithTheme(ScalarTheme.Moon)
                .WithDarkMode()
                .AddPreferredSecuritySchemes("Bearer")
                .AddHttpAuthentication(JwtBearerDefaults.AuthenticationScheme, auth => auth.Token = "")
                .WithTitle("FocaAi API")
                .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
                .WithPersistentAuthentication();
        });

        app.MapGet("/", () => Results.Redirect("/scalar"));
        return (IApplicationBuilder)app;
    }
}