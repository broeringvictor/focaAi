using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Email
{
    public static partial class IdentityEndpoints
    {
        internal static void MapEmailRequestConfirmationEndpoint(RouteGroupBuilder identity)
        {
            identity.MapPost("/email/request-confirmation",
                async Task<Results<Ok<string>, BadRequest<string>>> (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IConfiguration config,
                    [FromServices] IHttpContextAccessor httpContextAccessor) =>
                {
                    var user = await userManager.FindByNameAsync(dto.UserName);
                    if (user is null)
                        return TypedResults.BadRequest("Usuário não encontrado.");

                    if (user.EmailConfirmed)
                        return TypedResults.BadRequest("Este e-mail já foi confirmado.");

                    var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                    await global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.SendEmailAsync(
                        user, token, EmailType.ConfirmationEmail, httpContextAccessor, config, emailSender);

                    return TypedResults.Ok("Um novo e-mail de confirmação foi enviado.");
                })
            .WithName("IdentityEmailRequestConfirmation")
            .WithSummary("Solicita novo e-mail de confirmação (alias do reenvio).");
        }
    }
}

