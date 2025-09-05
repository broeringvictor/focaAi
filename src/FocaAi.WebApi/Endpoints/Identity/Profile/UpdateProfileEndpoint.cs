using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.IdentityContext.Profile.Update;
using FocaAi.Application.Shared.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Profile;

public static partial class IdentityEndpoints
{
    public static void MapProfileUpdateEndpoint(RouteGroupBuilder profile)
    {
        // PUT /api/v1/identity/users/me
        profile.MapPut("", async Task<IResult> (
                    [FromBody] UpdateDto userUpdateDetails,
                    [FromServices] IMediator mediator,
                    [FromServices] IEmailService emailService,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    HttpContext context) =>
                {
                    var userName = context.User.Identity?.Name;
                    if (string.IsNullOrWhiteSpace(userName))
                        return TypedResults.BadRequest("Usuário não autenticado.");

                    var updateResp = await mediator.Send(new Command(userName, userUpdateDetails));
                    if (!updateResp.IsSuccess)
                        return TypedResults.BadRequest(updateResp.Message);

                    // Send notification email using EmailService
                    var user = await userManager.FindByNameAsync(userName);
                    if (user is not null)
                        await emailService.SendTransactionalEmailAsync(new EmailRequest(user,
                            EmailType.DetailsUpdated));

                    return TypedResults.Ok(updateResp.Message);
                })
            .RequireAuthorization()
            .WithName("Users.Me.Update")
            .WithSummary("Atualiza o perfil do usuário autenticado.");
    }
}