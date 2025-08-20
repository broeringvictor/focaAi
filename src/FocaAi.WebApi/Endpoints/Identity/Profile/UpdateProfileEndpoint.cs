using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Requests;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Profile
{
    public static partial class IdentityEndpoints
    {
        public static void MapProfileUpdateEndpoint(RouteGroupBuilder profile)
        {
            profile.MapPut("/",
                async Task<Results<Ok<RefrashTokenResponse>, BadRequest<string>>> (
                    [FromBody] RegisterUserModel userUpdateDetails,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] IJwtTokenService jwtTokenService,
                    [FromServices] IConfiguration config,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    HttpContext context) =>
                {
                    var userName = context.User.Identity?.Name;
                    if (userName is null)
                        return TypedResults.BadRequest("Usuário não autenticado.");

                    var user = await userManager.FindByNameAsync(userName);
                    if (user is null)
                        return TypedResults.BadRequest("Usuário não encontrado.");

                    user.FullName = userUpdateDetails.FullName;
                    user.Email = userUpdateDetails.Email;

                    var result = await userManager.UpdateAsync(user);
                    if (!result.Succeeded)
                        return TypedResults.BadRequest("Falha ao atualizar o usuário.");

                    await Auth.IdentityEndpoints.SendEmailAsync(user, string.Empty, EmailType.DetailsUpdated, httpContextAccessor, config, emailSender);

                    var response = await Auth.IdentityEndpoints.CreateTokensAndCookies(user, userManager, jwtTokenService, config, context);
                    response.Message = "Detalhes atualizados com sucesso.";
                    return TypedResults.Ok(response);
                })
            .RequireAuthorization()
            .WithName("Identity.Profile.Update")
            .WithSummary("Atualiza os dados do perfil do usuário.");
        }
    }
}
