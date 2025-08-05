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

// Extension method to add OpenAPI services. Look for the OpenApiExtensions class in the Extensions folder.
app.AppOpenApiConfig();
app.UseHttpsRedirection();

app.UseCors("dev");

app.MapIdentityApiV1();


app.Run();
