using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.IdentityModel.Tokens;
using FocaAi.WebApp.Components;
using FocaAi.WebApp.Components.Account;
using FocaAi.WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Enable static web assets resolution when running the exe directly (outside dotnet run)
if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.UseStaticWebAssets();
}

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents()
    .AddAuthenticationStateSerialization();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();

// Cookie authentication that validates JWT from the jwtToken cookie
var jwtKey = builder.Configuration["Jwt:PrivateKey"] ?? "";
var jwtIssuers = builder.Configuration.GetSection("Jwt:Issuers").Get<string[]>() ?? [];
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "";

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = context =>
            {
                var token = context.Request.Cookies["jwtToken"];
                if (string.IsNullOrEmpty(token))
                {
                    context.RejectPrincipal();
                    return Task.CompletedTask;
                }

                // If no JWT key is configured, trust the cookie principal
                // (it was created by the server itself during login)
                if (string.IsNullOrEmpty(jwtKey))
                {
                    return Task.CompletedTask;
                }

                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var validationParams = new TokenValidationParameters
                    {
                        ValidateIssuer = jwtIssuers.Length > 0 && !string.IsNullOrEmpty(jwtIssuers[0]),
                        ValidIssuers = jwtIssuers,
                        ValidateAudience = !string.IsNullOrEmpty(jwtAudience),
                        ValidAudience = jwtAudience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(1)
                    };

                    handler.ValidateToken(token, validationParams, out _);
                }
                catch
                {
                    context.RejectPrincipal();
                }

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// HttpClient for backend API communication
builder.Services.AddHttpClient<BackendApiClient>(client =>
{
    var baseUrl = builder.Configuration["BackendApi:BaseUrl"]
                  ?? throw new InvalidOperationException("BackendApi:BaseUrl not configured.");
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(FocaAi.WebApp.Client._Imports).Assembly);

app.MapAdditionalIdentityEndpoints();

app.Run();
