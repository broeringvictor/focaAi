using Scalar.AspNetCore;

namespace FocaAi.WebApi.Extensions;

public static class OpenApiExtensions
{
    public static IServiceCollection OpenApiServices(this IServiceCollection services)
    {
        services.AddOpenApi();
        services.AddEndpointsApiExplorer();
        return services;
    }
    
    public static IApplicationBuilder AppOpenApiConfig(this IEndpointRouteBuilder app)
    {
        
        app.MapOpenApi().CacheOutput();

        app.MapScalarApiReference();
        app.MapGet("/", () => Results.Redirect("/scalar"));
        
        return (IApplicationBuilder)app;
    }
}