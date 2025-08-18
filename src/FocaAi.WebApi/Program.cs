using FocaAi.WebApi.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Text.Json; // added for export
using System.Text;
using FocaAi.Domain.IdentityContext.Entities; // added for file write encoding
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.WebApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services; // Question entity


var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.OpenApiServices();
builder.AddBuilderHandler();
builder.AddIdentityContext();
builder.Services.AddStudyContext();
builder.Services.AddInternalContext();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(FocaAi.Infrastructure.Data.AppDbContext).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Request).Assembly);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("dev",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000", "http://192.168.160.1:3000")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
                .WithExposedHeaders("ETag", "X-Correlation-Id");
        });
});


var app = builder.Build();

// Executa migrations automaticamente em Development para manter o schema atualizado



app.UseCors("dev");

app.UseAuthentication();
app.UseAuthorization();

// Extension method to add OpenAPI services. Look for the OpenApiExtensions class in the Extensions folder.
app.AppOpenApiConfig();
app.UseHttpsRedirection();



app.MapIdentityEndpoints();
app.MapStudyApiV1();
app.MapInternalDevEndpoints();




app.Run();

public partial class Program {}
