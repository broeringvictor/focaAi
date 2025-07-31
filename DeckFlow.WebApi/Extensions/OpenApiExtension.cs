using Scalar.AspNetCore;

namespace DeckFlow.WebApi.Extensions;

public static class OpenApiExtension
{
    public static void AddDefaultOpenApi(this WebApplicationBuilder builder)
    {
        builder.ScalarOptions();
    }

    public static void UseDefaultOpenApi(this WebApplication app)
    {
        app.MapOpenApi().CacheOutput();
        app.MapScalarApiReference();
    }    
    public static void UseRedirect(this WebApplication app)
    {
        app.MapGet("/", () => Results.Redirect("/scalar/v1"))
            .ExcludeFromDescription();
    }
    private static void ScalarOptions(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, _) =>
            {
                document.Info = new()
                {
                    Title = "DeckFlow API",
                    Version = "v1",
                    Description = """
                                  Modern API for managing product catalogs.
                                  Supports JSON and XML responses.
                                  Rate limited to 1000 requests per hour.
                                  """,
                    Contact = new()
                    {
                        Name = "API Support",
                        Email = "victorbroerings@gmail.com",
                        Url = new Uri("https://api.example.com/support")
                    }
                };
                return Task.CompletedTask;
            });
        });
    }
    
}