using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using FocaAi.Domain;
using FocaAi.WebApi;
using FocaAi.WebApi.Extensions;


var builder = WebApplication.CreateSlimBuilder(args);

// Teste com e-mail pela AWS SES
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonSimpleEmailService>();


builder.Services.OpenApiServices();
builder.AddBuilderHandler();
builder.Services.AddIdentityContext();
builder.Services.AddStudyContext();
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

app.UseAuthentication();
app.UseAuthorization();

// Extension method to add OpenAPI services. Look for the OpenApiExtensions class in the Extensions folder.
app.AppOpenApiConfig();
app.UseHttpsRedirection();

app.UseCors("dev");

app.MapIdentityApiV1();
app.MapStudyApiV1();


app.Run();
