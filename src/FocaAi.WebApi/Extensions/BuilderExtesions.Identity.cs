using System.Text;
using Amazon;
using Amazon.SimpleEmail;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Infrastructure.Data;
using FocaAi.WebApi.Common.Configuration;
using FocaAi.WebApi.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.BearerToken; // add bearer token scheme for Identity.Bearer
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FocaAi.WebApi.Extensions;

public static class BuilderExtesions // keep filename's class name
{
    public static WebApplicationBuilder AddIdentityContext(this WebApplicationBuilder builder)
    {
        // Bind options
        builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

        // Authentication with policy scheme to support JWT or Identity bearer
        var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

        builder.Services
            .AddAuthentication(options =>
            {
                options.DefaultScheme = "CombinedBearer";
                options.DefaultAuthenticateScheme = "CombinedBearer";
                options.DefaultChallengeScheme = "CombinedBearer";
            })
            .AddPolicyScheme("CombinedBearer", "Identity or JWT", options =>
            {
                options.ForwardDefaultSelector = context =>
                {
                    var authHeader = context.Request.Headers["Authorization"].ToString();
                    if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        return "JwtBearer";

                    // New: if token is provided via cookie, still use JwtBearer
                    if (context.Request.Cookies.ContainsKey("access_token"))
                        return "JwtBearer";

                    return IdentityConstants.BearerScheme; // forward to Identity.Bearer when no JWT present
                };
            })
            .AddBearerToken(IdentityConstants.BearerScheme) // register Identity.Bearer sign-in/auth handler
            .AddJwtBearer("JwtBearer", options =>
            {
                options.RequireHttpsMetadata = builder.Environment.IsProduction();
                options.SaveToken = true;

                var privateKey = !string.IsNullOrWhiteSpace(jwtOptions.PrivateKey)
                    ? jwtOptions.PrivateKey
                    : StringConfiguration.Secrets.JwtPrivateKey;
                var issuer = jwtOptions.Issuer;
                var audience = jwtOptions.Audience;
                var hasIssuerAudience = !string.IsNullOrWhiteSpace(issuer) && !string.IsNullOrWhiteSpace(audience);

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(privateKey)),
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = hasIssuerAudience && builder.Environment.IsProduction(),
                    ValidateAudience = hasIssuerAudience && builder.Environment.IsProduction(),
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(2),
                    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 }
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var authHeader = context.Request.Headers["Authorization"].ToString();
                        if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        {
                            context.Token = authHeader.Substring("Bearer ".Length).Trim();
                            return Task.CompletedTask;
                        }

                        var tokenFromCookie = context.Request.Cookies["access_token"];
                        if (!string.IsNullOrEmpty(tokenFromCookie))
                            context.Token = tokenFromCookie;

                        return Task.CompletedTask;
                    }
                };
            });

        builder.Services.AddAuthorization();

        builder.Services.AddIdentity<User, IdentityRole<long>>(options =>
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
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddApiEndpoints()
            .AddDefaultTokenProviders();

        // Email sender (AWS SES)
        var regionName = builder.Configuration.GetSection("AWS").GetValue<string>("Region");
        var region = string.IsNullOrWhiteSpace(regionName)
            ? RegionEndpoint.USEast1
            : RegionEndpoint.GetBySystemName(regionName);
        builder.Services.AddSingleton<IAmazonSimpleEmailService>(_ => new AmazonSimpleEmailServiceClient(region));
        builder.Services.AddTransient<IEmailSender<User>, SesEmailSender>();
        builder.Services.AddTransient<IEmailSender, SesEmailSender>();

        // Register JWT token service for issuing access/refresh tokens
        builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

        return builder;
    }
}