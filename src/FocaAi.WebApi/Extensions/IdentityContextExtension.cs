
using System.Security.Claims;
using System.Text;
using Amazon;
using Amazon.SimpleEmail;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Infrastructure.Data;
using FocaAi.WebApi.Services;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FocaAi.WebApi.Extensions;

public static class IdentityContextExtension
{
    // Service registration for Identity + JWT + Email
    public static WebApplicationBuilder AddIdentityContext(this WebApplicationBuilder builder)
    {
        // DbContext already registered in BuilderExtension.AddDatabase

        // Authentication with JWT
        builder.Services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = builder.Environment.IsProduction();
                options.SaveToken = true;

                var issuer = builder.Configuration["Jwt:Issuer"];
                var audience = builder.Configuration["Jwt:Audience"];
                var hasIssuerAudience = !string.IsNullOrWhiteSpace(issuer) && !string.IsNullOrWhiteSpace(audience);

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(StringConfiguration.Secrets.JwtPrivateKey)),
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = hasIssuerAudience && builder.Environment.IsProduction(),
                    ValidateAudience = hasIssuerAudience && builder.Environment.IsProduction(),
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(2)
                };
            });

        builder.Services.AddAuthorization();

        // ASP.NET Core Identity with EF
        builder.Services
            .AddIdentityApiEndpoints<User>()
            .AddEntityFrameworkStores<AppDbContext>();

        builder.Services.Configure<IdentityOptions>(options =>
        {
            options.SignIn.RequireConfirmedEmail = true;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 8;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;
            options.User.RequireUniqueEmail = true;
        });

        // Email sender (AWS SES)
        var regionName = builder.Configuration.GetSection("AWS").GetValue<string>("Region");
        var region = string.IsNullOrWhiteSpace(regionName) ? RegionEndpoint.USEast1 : RegionEndpoint.GetBySystemName(regionName);
        builder.Services.AddSingleton<IAmazonSimpleEmailService>(_ => new AmazonSimpleEmailServiceClient(region));
        builder.Services.AddTransient<Microsoft.AspNetCore.Identity.IEmailSender<User>, SesEmailSender>();
        builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, SesEmailSender>();

        builder.Services.Configure<DataProtectionTokenProviderOptions>(o =>
            o.TokenLifespan = TimeSpan.FromHours(3));

        return builder;
    }

    // Endpoint mapping
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        // Group in the same style as Study
        var api = app.MapGroup("api/v1/identity")
            .WithTags("Identity")
            .WithOpenApi();

        // Map default Identity minimal API endpoints within the group
        api.MapIdentityApi<User>();

        // Google sign-in endpoint
        api.MapPost("/auth/google", GoogleLogin)
            .WithName("GoogleLogin")
            .WithSummary("Autentica com Google (ID token)")
            .WithDescription("Recebe o ID token do Google, valida, cria/atualiza usuário no Identity e retorna JWT.")
            .WithTags("Identity.Auth")
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return app;
    }

    private static async Task<IResult> GoogleLogin(
        [FromBody] GoogleLoginRequest body,
        IConfiguration configuration,
        UserManager<User> userManager,
        IJwtTokenService tokenService,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(body.IdToken))
            return Results.BadRequest(new { message = "idToken é obrigatório" });

        var clientId = configuration["Authentication:Google:ClientId"]
                       ?? configuration["Google:ClientId"];
        var settings = new GoogleJsonWebSignature.ValidationSettings();
        if (!string.IsNullOrWhiteSpace(clientId))
            settings.Audience = [clientId];

        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(body.IdToken, settings);
        }
        catch (Exception ex)
        {
            return Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "ID token inválido", detail: ex.Message);
        }

        var email = payload.Email;
        if (string.IsNullOrWhiteSpace(email))
            return Results.BadRequest(new { message = "E-mail não presente no token" });

        var provider = "Google";
        var providerKey = payload.Subject;

        var user = await userManager.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
        if (user == null)
        {
            user = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = payload.EmailVerified
            };
            var createRes = await userManager.CreateAsync(user);
            if (!createRes.Succeeded)
                return Results.Problem(statusCode: 400, title: "Falha ao criar usuário", detail: string.Join("; ", createRes.Errors.Select(e => e.Description)));
        }

        var logins = await userManager.GetLoginsAsync(user);
        if (!logins.Any(l => l.LoginProvider == provider && l.ProviderKey == providerKey))
        {
            var addLoginRes = await userManager.AddLoginAsync(user, new UserLoginInfo(provider, providerKey, provider));
            if (!addLoginRes.Succeeded)
                return Results.Problem(statusCode: 400, title: "Falha ao vincular login Google", detail: string.Join("; ", addLoginRes.Errors.Select(e => e.Description)));
        }

        var displayName = body.FullName ?? payload.Name ?? email;
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, displayName),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            new Claim("amr", provider)
        };
        var token = tokenService.CreateToken(user, claims);

        return Results.Ok(new
        {
            token,
            user = new { id = user.Id, name = user.FullName, email = user.Email }
        });
    }

    public sealed class GoogleLoginRequest
    {
        public string IdToken { get; set; } = string.Empty;
        public string? FullName { get; set; }
    }
}