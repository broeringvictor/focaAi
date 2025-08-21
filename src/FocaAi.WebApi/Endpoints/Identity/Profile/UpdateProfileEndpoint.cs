using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Profile.Update; // added for UpdateDto and Request
using FocaAi.Domain.SharedContext.UseCases.Contracts; // IEmailService
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Profile
{
    public static partial class IdentityEndpoints
    {
        public static void MapProfileUpdateEndpoint(RouteGroupBuilder profile)
        {
            profile.MapPut("/",
                async Task<IResult>(
                    [FromBody] UpdateDto userUpdateDetails,
                    [FromServices] IMediator mediator,
                    [FromServices] IEmailService emailService,
                    HttpContext context) =>
                {
                    var userName = context.User.Identity?.Name;
                    if (string.IsNullOrWhiteSpace(userName))
                        return TypedResults.BadRequest("Usuário não autenticado.");

                    var updateResp = await mediator.Send(new FocaAi.Domain.IdentityContext.UseCases.Profile.Update.Request(userName, userUpdateDetails));
                    if (!updateResp.IsSuccess)
                        return TypedResults.BadRequest(updateResp.Message);

                    // Opcional: enviar e-mail de notificação
                    var user = context.User.Identity?.Name;
                    if (!string.IsNullOrWhiteSpace(user))
                    {
                        // Se necessário, você pode obter o usuário via outro endpoint/serviço.
                        // Aqui apenas demonstramos o envio sem token.
                        // Em cenários reais, resolva o ExtendIdentityUser conforme necessário.
                    }

                    return TypedResults.Ok(updateResp.Message);
                })
            .RequireAuthorization()
            .WithName("Identity.Profile.Update")
            .WithSummary("Atualiza os dados do perfil do usuário.");
        }
    }
}
