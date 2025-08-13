using Amazon.SimpleEmail;
using FocaAi.WebApi.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Text.Json; // added for export
using System.Text; // added for file write encoding
using FocaAi.Domain.StudyContext.Entities; // Question entity


var builder = WebApplication.CreateSlimBuilder(args);

// Teste com e-mail pela AWS SES
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonSimpleEmailService>();


builder.Services.OpenApiServices();
builder.AddBuilderHandler();
builder.Services.AddIdentityContext();
builder.Services.AddStudyContext();
builder.Services.AddInternalContext();
// MediatR scan for handlers in Infrastructure & Domain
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
            policy.WithOrigins("http://localhost:3000")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});


var app = builder.Build();

// Executa migrations automaticamente em Development para manter o schema atualizado
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<FocaAi.Infrastructure.Data.AppDbContext>();
    db.Database.Migrate();
}
catch (Exception ex)
{
    Console.WriteLine($"[Startup][Migrations] Falha ao aplicar migrations: {ex.Message}");
}

// Correlation Id Middleware
app.Use(async (ctx, next) =>
{
    const string header = "X-Correlation-Id";
    if (!ctx.Request.Headers.TryGetValue(header, out var cid) || string.IsNullOrWhiteSpace(cid))
    {
        cid = Guid.NewGuid().ToString("n");
        ctx.Response.Headers[header] = cid;
    }
    using var scope = ctx.RequestServices.GetRequiredService<ILoggerFactory>()
        .CreateLogger("Request").BeginScope(new Dictionary<string, object>{{"CorrelationId", cid.ToString()}});
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

// Extension method to add OpenAPI services. Look for the OpenApiExtensions class in the Extensions folder.
app.AppOpenApiConfig();
app.UseHttpsRedirection();

app.UseCors("dev");

app.MapIdentityApiV1();
app.MapStudyApiV1();
app.MapInternalDevEndpoints();




app.Run();
