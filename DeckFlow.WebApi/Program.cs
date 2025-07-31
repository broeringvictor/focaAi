using DeckFlow.WebApi.Endpoints;
using DeckFlow.WebApi.Endpoints.Cards;
using DeckFlow.WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Em Extensions 
builder.AddDefaultOpenApi();
builder.Services.AddValidation();
builder.AddBuilderConfiguration();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly); // Scans DeckFlow.WebApi
    cfg.RegisterServicesFromAssembly(typeof(DeckFlow.Domain.UseCases.UserConfig.Create.Handler).Assembly); // Scans DeckFlow.Domain
});

// Services dos endpoints
builder.Services.AddUserConfigContext();
builder.Services.AddCardCategoryContext();
builder.Services.AddCardQuestionContext();
builder.Services.AddStudyingContext();

var app = builder.Build();

app.UseDefaultOpenApi();
app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");
app.UseRedirect();


app.MapUserConfigApiV1();
app.MapCardCategoryApiV1();
app.MapCardQuestionApiV1();
app.MapStudyingApiV1();


app.Run();
