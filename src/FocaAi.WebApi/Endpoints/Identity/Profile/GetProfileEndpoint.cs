using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Profile
{
    public static partial class IdentityEndpoints
    {
        public static void MapProfileGetEndpoint(RouteGroupBuilder profile)
        {
            profile.MapGet("/",
                async (
                    ClaimsPrincipal claimsPrincipal,
                    [FromServices] IMediator mediator) =>
                {
                    var userName = claimsPrincipal.Identity?.Name;
                    if (string.IsNullOrWhiteSpace(userName))
                        return Results.Problem(statusCode: 401, detail: "Usuário não autenticado.");

                    var resp = await mediator.Send(new FocaAi.Domain.IdentityContext.UseCases.Profile.Get.Request(userName));
                    return resp.IsSuccess
                        ? Results.Ok(resp.Data)
                        : Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
                })
            .RequireAuthorization()
            .WithName("Identity.Profile.Get")
            .WithSummary("Obtém os detalhes do perfil do usuário.");
        }
    }
}
