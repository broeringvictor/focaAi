using FocaAi.WebApi;
using FocaAi.WebApi.Extensions;


var builder = WebApplication.CreateSlimBuilder(args);
builder.Services.OpenApiServices();
builder.AddBuilderHandler();
builder.Services.AddIdentityContext();


var app = builder.Build();

// Extension method to add OpenAPI services. Look for the OpenApiExtensions class in the Extensions folder.
app.AppOpenApiConfig();
app.UseHttpsRedirection();

app.MapIdentityApiV1();


app.Run();




