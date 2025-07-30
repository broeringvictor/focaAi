using Scalar.AspNetCore;

namespace AlphaApi.Extensions;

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
        
        app.MapOpenApi();
        app.MapScalarApiReference();
        app.MapGet("/", () => Results.Redirect("/scalar"));
        
        return (IApplicationBuilder)app;
    }
}