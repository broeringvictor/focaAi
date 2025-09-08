using FocaAi.Application.IdentityContext.Password.Forgot.RequestByEmail;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Password;

public static partial class IdentityEndpoints
{
    public static void MapPasswordForgotRequestByEmailEndpoint(RouteGroupBuilder password)
    {
        // POST /api/v1/identity/password/forgot
        password.MapPost("/forgot", async (
                    [FromBody] ForgotPasswordRequestDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var response = await mediator.Send(new Command(dto));
                    return response.IsSuccess
                        ? Results.Ok(response.Message)
                        : Results.Problem(statusCode: response.StatusCode, detail: response.Message);
                })
            .WithName("Password.Forgot.Request")
            .AllowAnonymous()
            .WithSummary("Solicita reset de senha por e-mail (anônimo).");
    }
}