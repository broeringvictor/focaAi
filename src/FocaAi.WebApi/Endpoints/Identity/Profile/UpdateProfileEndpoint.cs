using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Profile.Update; // added for UpdateDto and Request

using FocaAi.Domain.IdentityContext.DTOs; // added for LoginRegisterRefreshResponseDto
using MediatR;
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
                async Task<Results<Ok<LoginRegisterRefreshResponseDto>, BadRequest<string>>>(
                    [FromBody] UpdateDto userUpdateDetails,
                    [FromServices] IMediator mediator,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] IJwtTokenService jwtTokenService,
                    [FromServices] IConfiguration config,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    HttpContext context) =>
                {
                    var userName = context.User.Identity?.Name;
                    if (string.IsNullOrWhiteSpace(userName))
                        return TypedResults.BadRequest("Usuário não autenticado.");

                    // Delegate update to domain use case
                    var updateResp = await mediator.Send(new FocaAi.Domain.IdentityContext.UseCases.Profile.Update.Request(userName, userUpdateDetails));
                    if (!updateResp.IsSuccess)
                        return TypedResults.BadRequest(updateResp.Message);

                    // Load updated user to issue fresh tokens and send email
                    var user = await userManager.FindByNameAsync(userName);
                    if (user is null)
                        return TypedResults.BadRequest("Usuário não encontrado.");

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
