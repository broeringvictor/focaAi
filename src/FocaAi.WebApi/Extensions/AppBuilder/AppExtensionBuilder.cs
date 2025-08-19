using FocaAi.WebApi.Endpoints.Auth;
using FocaAi.WebApi.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Scalar.AspNetCore;
using ShareMemories.API.Middleware;

namespace FocaAi.WebApi.Extensions.AppBuilder
{
    public static class AppExtensionBuilder
    {
        public static void ConfigureMiddleware(this IApplicationBuilder app, IHostEnvironment env)
        {
            // Em desenvolvimento, mostre detalhes de exceções
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // add middleware for global (API) error handling
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // add middleware to verify JWT hasn't been revoked
            app.UseMiddleware<TokenRevocationMiddleware>();

            // add API Output Caching
            app.UseOutputCache();

            app.UseCors("AllowSpecificOrigins"); // apply our custom CORS policy

            app.UseHttpsRedirection();

            // apply security middleware
            app.UseAuthentication(); // Authenticate the token
            app.UseAuthorization();  // Authorize based on roles/policies
        }

        public static void ConfigureEndpoints(this WebApplication app)
        {
            // Endpoint de health para verificar rapidamente se está respondendo
            app.MapGet("/health", () => Results.Ok("OK"));
                      
            app.MapAdminEndpoints();
            app.MapLockoutEndpoints();
            app.MapLoginRegisterEndpoints();
            app.MapPasswordEndpoints();
            app.MapTokenEndpoints();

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
}
