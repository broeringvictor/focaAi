using System.Text;
using FocaAi.Domain;
using FocaAi.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenAI;
using OpenAI.Embeddings;

namespace FocaAi.WebApi.Extensions;

public static class BuilderExtension
{
    public static void AddBuilderHandler(this WebApplicationBuilder builder)
    {
        builder.AddConfiguration();
        // Data Annotations
        builder.Services.AddValidation();
        builder.AddDatabase();
        builder.AddJwtAuthentication();
        builder.AddMediator();
        builder.AddOpenAi();
        // removed AddSingleton(builder.Environment) (environment already registered by framework)
    }
    private static void AddConfiguration(this WebApplicationBuilder builder)
    {
        StringConfiguration.Database.ConnectionString =
            builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;

        StringConfiguration.Secrets.ApiKey =
            builder.Configuration.GetSection("Secrets").GetValue<string>("ApiKey") ?? string.Empty;
        StringConfiguration.Secrets.JwtPrivateKey =
            builder.Configuration.GetSection("Secrets").GetValue<string>("JwtPrivateKey") ?? string.Empty;
        StringConfiguration.Secrets.PasswordSaltKey =
            builder.Configuration.GetSection("Secrets").GetValue<string>("PasswordSaltKey") ?? string.Empty;

        StringConfiguration.SendGrid.ApiKey =
            builder.Configuration.GetSection("SendGrid").GetValue<string>("ApiKey") ?? string.Empty;
        
        StringConfiguration.OpenAi.ApiKey =
            builder.Configuration.GetSection("OpenAiConfiguration").GetValue<string>("ApiKey") ?? string.Empty;
        
        StringConfiguration.Email.DefaultFromName =
            builder.Configuration.GetSection("Email").GetValue<string>("DefaultFromName") ?? string.Empty;
        StringConfiguration.Email.DefaultFromEmail =
            builder.Configuration.GetSection("Email").GetValue<string>("DefaultFromEmail") ?? string.Empty;
        
        StringConfiguration.WebApp.DefaultUrl =
            builder.Configuration.GetSection("WebApp").GetValue<string>("DefaultUrl") ?? string.Empty;
    }

    private static void AddDatabase(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(x =>
            x.UseSqlServer(
                StringConfiguration.Database.ConnectionString,
                b => b.MigrationsAssembly("FocaAi.WebApi")));
    }

    private static void AddJwtAuthentication(this WebApplicationBuilder builder)
    {
        // Validate JWT secret early to avoid silent 401 due to empty key
        if (string.IsNullOrWhiteSpace(StringConfiguration.Secrets.JwtPrivateKey) || StringConfiguration.Secrets.JwtPrivateKey.Length < 32)
        {
            throw new InvalidOperationException("JwtPrivateKey missing or too short (min 32 chars) in configuration Secrets:JwtPrivateKey.");
        }
        builder.Services
            .AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(StringConfiguration.Secrets.JwtPrivateKey)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(10) // reduzir efeito de diferença de relógio
                };
                // Allow both standard Authorization header (default behavior) and optional fallback cookie "Key"
                x.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // If default logic already set a token (Authorization: Bearer ...) keep it
                        if (!string.IsNullOrWhiteSpace(context.Token))
                            return Task.CompletedTask;

                        var cookieToken = context.Request.Cookies["Key"];
                        if (!string.IsNullOrWhiteSpace(cookieToken))
                        {
                            context.Token = cookieToken;
                        }
                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetService<ILoggerFactory>()?
                            .CreateLogger("JWTAuth");
                        logger?.LogWarning(context.Exception, "JWT authentication failed: {Message}", context.Exception.Message);
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        // Evita esconder erros de validação; log básico
                        var logger = context.HttpContext.RequestServices
                            .GetService<ILoggerFactory>()?
                            .CreateLogger("JWTAuth");
                        logger?.LogInformation("JWT challenge invoked. Error={Error} Desc={ErrorDescription}", context.Error, context.ErrorDescription);
                        return Task.CompletedTask;
                    }
                };
            });
        builder.Services.AddAuthorization();
    }

    private static void AddMediator(this WebApplicationBuilder builder)
    {
        builder.Services.AddMediatR(x =>
        {
            x.RegisterServicesFromAssembly(typeof(StringConfiguration).Assembly);
            x.RegisterServicesFromAssembly(typeof(Program).Assembly); 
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