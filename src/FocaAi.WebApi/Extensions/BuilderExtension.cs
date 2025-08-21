using System.Text;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Infrastructure.Configuration;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using OpenAI;
using OpenAI.Embeddings;
using Microsoft.AspNetCore.Identity;
using FocaAi.WebApi.Services;

namespace FocaAi.WebApi.Extensions;

public static class BuilderExtension
{
    public static void AddBuilderHandler(this WebApplicationBuilder builder)
    {
        builder.AddConfiguration();
        builder.Services.AddValidation();
        builder.AddMediator();
        builder.AddDatabase();
        builder.AddOpenAi();

    }
    private static void AddConfiguration(this WebApplicationBuilder builder)
    {
        builder.Configuration.GetSection("Secrets").Bind(StringConfiguration.Secrets);
        builder.Configuration.GetSection("SendGrid").Bind(StringConfiguration.SendGrid);
        builder.Configuration.GetSection("OpenAiConfiguration").Bind(StringConfiguration.OpenAi);
        builder.Configuration.GetSection("Email").Bind(StringConfiguration.Email);
        builder.Configuration.GetSection("WebApp").Bind(StringConfiguration.WebApp);
        builder.Configuration.GetSection("Google").Bind(StringConfiguration.Google);
        builder.Configuration.GetSection("Database").Bind(StringConfiguration.Database);
        builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
    }

    private static void AddDatabase(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            options.UseSqlServer(
                connectionString,
                sql =>
                {
                    sql.MigrationsAssembly("FocaAi.WebApi");
                    sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
                    sql.CommandTimeout(30);
                });
            
            var isDev = builder.Environment.IsDevelopment();
            options.EnableDetailedErrors(isDev);
            options.EnableSensitiveDataLogging(isDev);
        });
    }

    private static void AddMediator(this WebApplicationBuilder builder)
    {
        builder.Services.AddMediatR(x =>
        {
            x.RegisterServicesFromAssembly(typeof(StringConfiguration).Assembly);
            x.RegisterServicesFromAssembly(typeof(Program).Assembly);
            // Ensure all loaded assemblies are scanned (guards against missing new handlers)
            x.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
        });
                
    }
    private static void AddValidation(this IServiceCollection services)
    {
        services.AddProblemDetails();
    }

    private static void AddOpenAi(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<EmbeddingClient>(provider =>
        {
            var apiKey = StringConfiguration.OpenAi.ApiKey;
            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("OpenAI API key not configured");

            var client = new OpenAIClient(apiKey);
            return client.GetEmbeddingClient("text-embedding-3-small");
        });

        builder.Services.AddSingleton<OpenAI.Chat.ChatClient>(provider =>
        {
            var apiKey = StringConfiguration.OpenAi.ApiKey;
            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("OpenAI API key not configured");
            var client = new OpenAIClient(apiKey);
            return client.GetChatClient("gpt-4o-mini");
        });
    }
}