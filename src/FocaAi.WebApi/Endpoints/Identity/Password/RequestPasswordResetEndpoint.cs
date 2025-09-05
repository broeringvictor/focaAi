using FocaAi.Application.IdentityContext.Password.RequestReset;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Password;

public static partial class IdentityEndpoints
{
    public static void MapPasswordRequestResetEndpoint(RouteGroupBuilder password)
    {
        // POST /api/v1/identity/password/reset
        password.MapPost("/reset", async (
                    [FromServices] IMediator mediator,
                    HttpContext context) =>
                {
                    var jwt = context.Request.Cookies["jwtToken"];
                    if (string.IsNullOrWhiteSpace(jwt))
                        return Results.BadRequest("JWT não encontrado nos cookies.");

                    var response = await mediator.Send(new Command(jwt));
                    return response.IsSuccess
                        ? Results.Ok(response.Message)
                        : Results.Problem(statusCode: response.StatusCode, detail: response.Message);
                })
            .WithName("Password.Reset.Request")
            .RequireAuthorization()
            .WithSummary("Solicita reset de senha do usuário autenticado.");
    }
}