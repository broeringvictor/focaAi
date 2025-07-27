using AlphaApi.Extensions;


var builder = WebApplication.CreateSlimBuilder(args);


// Extension method to add OpenAPI services. Look for the OpenApiExtensions class in the Extensions folder.
builder.Services.OpenApiServices();

var app = builder.Build();

// Extension method to add OpenAPI services. Look for the OpenApiExtensions class in the Extensions folder.
app.AppOpenApiConfig();

app.Run();




