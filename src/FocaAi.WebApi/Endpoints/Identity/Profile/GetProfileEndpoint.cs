using System.Security.Claims;
using FocaAi.Application.IdentityContext.Profile.Get;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Profile;

public static partial class IdentityEndpoints
{
    public static void MapProfileGetEndpoint(RouteGroupBuilder profile)
    {
        // GET /api/v1/identity/users/me
        profile.MapGet("", async (
                    ClaimsPrincipal claimsPrincipal,
                    [FromServices] IMediator mediator) =>
                {
                    var userName = claimsPrincipal.Identity?.Name;
                    if (string.IsNullOrWhiteSpace(userName))
                        return Results.Problem(statusCode: 401, detail: "Usuário não autenticado.");

                    var resp = await mediator.Send(new Command(userName));
                    return resp.IsSuccess
                        ? Results.Ok(resp.Data)
                        : Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
                })
            .RequireAuthorization()
            .WithName("Users.Me.Get")
            .WithSummary("Obtém o perfil do usuário autenticado.");
    }
}