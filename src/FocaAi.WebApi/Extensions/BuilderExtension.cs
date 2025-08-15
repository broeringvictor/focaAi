using System.Text;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenAI;
using OpenAI.Embeddings;
using Amazon;
using Amazon.SimpleEmail;
using Microsoft.AspNetCore.Identity;
using FocaAi.WebApi.Services;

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
        builder.AddEmailSender(); // added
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
                    IssuerSigningKey =
                        new SymmetricSecurityKey(Encoding.ASCII.GetBytes(StringConfiguration.Secrets.JwtPrivateKey)),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

        builder.Services.AddAuthorization();
        builder.Services
            .AddIdentityApiEndpoints<User>() 
            .AddEntityFrameworkStores<AppDbContext>();
    }

    private static void AddEmailSender(this WebApplicationBuilder builder)
    {
        // Resolve AWS region from configuration "AWS:Region", fallback to us-east-1
        var regionName = builder.Configuration.GetSection("AWS").GetValue<string>("Region");
        var region = string.IsNullOrWhiteSpace(regionName) ? RegionEndpoint.USEast1 : RegionEndpoint.GetBySystemName(regionName);

        builder.Services.AddSingleton<IAmazonSimpleEmailService>(_ => new AmazonSimpleEmailServiceClient(region));

        // Identity endpoints (generic)
        builder.Services.AddTransient<Microsoft.AspNetCore.Identity.IEmailSender<User>, SesEmailSender>();
        // Legacy Identity.UI (non-generic)
        builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, SesEmailSender>();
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