using FocaAi.WebApi;
using FocaAi.WebApi.Endpoints;
using FocaAi.WebApi.Extensions;


var builder = WebApplication.CreateSlimBuilder(args);
// Estava dando erro de referência circular, então foi adicionado o AppJsonContext
/*
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
});

// Desabilitar validation problemática para records
builder.Services.Configure<RouteHandlerOptions>(options =>
{
    options.ThrowOnBadRequest = false;
});
*/
// Extension method to add OpenAPI services. Look for the OpenApiExtensions class in the Extensions folder.

builder.Services.OpenApiServices();
builder.AddBuilderHandler();
builder.Services.AddIdentityContext();


var app = builder.Build();

// Extension method to add OpenAPI services. Look for the OpenApiExtensions class in the Extensions folder.
app.AppOpenApiConfig();
app.UseHttpsRedirection();

app.MapIdentityApiV1();


app.Run();




