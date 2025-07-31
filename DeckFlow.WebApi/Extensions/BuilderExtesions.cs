using DeckFlow.Domain.ObjectiveValue;
using DeckFlow.Infrastructure;
using DeckFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace DeckFlow.WebApi.Extensions;

public static class BuilderExtension
{
    public static void AddBuilderConfiguration(this WebApplicationBuilder builder)
    {
        builder.LoadSecrets();
        builder.AddDatabaseConfiguration();
    }

    private static void LoadSecrets(this WebApplicationBuilder builder)
    {
        Configuration.MongoDbSettings.AtlasURI =
            builder.Configuration.GetSection("MongoDb").GetValue<string>("AtlasURI") ?? string.Empty;

        Configuration.MongoDbSettings.DatabaseName =
            builder.Configuration.GetSection("MongoDb").GetValue<string>("DatabaseName") ?? string.Empty;
    }
    
    private static void AddDatabaseConfiguration(this WebApplicationBuilder builder)
    { 
        // 1. Registra o DbContext para o EF Core (se você o utiliza)
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseMongoDB(
                Configuration.MongoDbSettings.AtlasURI,
                Configuration.MongoDbSettings.DatabaseName
            ));
            
        // 2. Registra as interfaces nativas do Driver do MongoDB (ESTA É A CORREÇÃO)
        builder.Services.AddSingleton<IMongoClient>(sp => 
            new MongoClient(Configuration.MongoDbSettings.AtlasURI));

        builder.Services.AddScoped<IMongoDatabase>(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            return client.GetDatabase(Configuration.MongoDbSettings.DatabaseName);
        });


        
    }


    
}