using FocaAi.Domain;
using FocaAi.Infrastructure.Configuration;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;

namespace FocaAi.WebApi.Extensions;

public static class BuilderExtension
{
    private static readonly InMemoryDatabaseRoot _testDbRoot = new(); // for tests

    public static void AddBuilderHandler(this WebApplicationBuilder builder)
    {
        builder.Services.AddValidation();
        builder.AddConfiguration();
        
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
        builder.Configuration.GetSection("AsaasPayment").Bind(StringConfiguration.Secrets);
        builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
    }

    private static void AddDatabase(this WebApplicationBuilder builder)
    {
        // NEW: If test flag set, use shared InMemory DB and return early
        if (Environment.GetEnvironmentVariable("FOCA_TEST_INMEMORY") == "1")
        {
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase("TestDb", _testDbRoot);
            });
            return; // prevent SqlServer provider registration
        }

        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            options.UseSqlServer(
                connectionString,
                sql =>
                {
                    sql.MigrationsAssembly("FocaAi.WebApi");
                    sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                    sql.CommandTimeout(30);
                });

            var isDev = builder.Environment.IsDevelopment();
            options.EnableDetailedErrors(isDev);

            // Não habilita SensitiveDataLogging automaticamente; ative definindo FOCA_DEBUG_SQL.
            var debugSql = Environment.GetEnvironmentVariable("FOCA_DEBUG_SQL");
            if (!string.IsNullOrWhiteSpace(debugSql))
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
                options.LogTo(msg =>
                {
                    if (msg.Contains("Executed DbCommand") || msg.Contains("Command executing") ||
                        msg.Contains("Failed executing"))
                        Console.WriteLine($"[EF-SQL] {msg}");
                });
            }

            // Sem supressão de warnings: queremos vê-los em desenvolvimento.
        });
    }

    private static void AddMediator(this WebApplicationBuilder builder)
    {
        builder.Services.AddMediatR(x =>
        {
            x.RegisterServicesFromAssembly(typeof(Domain.AssemblyReference).Assembly);
            x.RegisterServicesFromAssembly(typeof(Program).Assembly);
            x.RegisterServicesFromAssembly(typeof(Application.AssemblyReference).Assembly);
            x.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
        });
    }

    private static void AddValidation(this IServiceCollection services)
    {
        services.AddProblemDetails();
    }

    private static void AddOpenAi(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<EmbeddingClient>(_ =>
        {
            var apiKey = StringConfiguration.OpenAi.ApiKey;
            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("OpenAI API key not configured");
            var client = new OpenAIClient(apiKey);
            return client.GetEmbeddingClient("text-embedding-3-small");
        });

        builder.Services.AddSingleton<ChatClient>(_ =>
        {
            var apiKey = StringConfiguration.OpenAi.ApiKey;
            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("OpenAI API key not configured");
            var client = new OpenAIClient(apiKey);
            return client.GetChatClient("gpt-5");
        });
    }
}