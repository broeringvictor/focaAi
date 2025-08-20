using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.TwoFactor
{
    public static partial class IdentityEndpoints
    {
        public static void MapTwoFactorRequestCodeEndpoint(RouteGroupBuilder twofa)
        {
            twofa.MapPost("/request-code",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] IEmailSender emailSender) =>
                {
                    var user = await userManager.FindByNameAsync(dto.UserName);
                    if (user is null)
                        return Results.BadRequest("Usuário não encontrado.");

                    var providers = await userManager.GetValidTwoFactorProvidersAsync(user);
                    if (!providers.Contains(TokenOptions.DefaultEmailProvider))
                        return Results.BadRequest("Provedor de 2FA por e-mail não está configurado para este usuário.");

                    var code = await userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);

                    var subject = "Seu código de 2FA";
                    var message = $"Olá {user.FullName}, seu código de autenticação é: {code}";
                    await emailSender.SendEmailAsync(user.Email!, subject, message);

                    return Results.Ok("Código 2FA enviado por e-mail.");
                })
            .WithName("Identity.TwoFactor.RequestCode")
            .WithSummary("Solicita o reenvio do código de 2FA por e-mail.")
            .WithTags("Identity - TwoFactor");
        }
    }
}
