using MediatR;
using Microsoft.AspNetCore.Mvc;
using FocaAi.Application.IdentityContext.Password.Forgot.VerifyByEmail;

namespace FocaAi.WebApi.Endpoints.Identity.Password;

public static partial class IdentityEndpoints
{
    public static void MapPasswordForgotVerifyEndpoint(RouteGroupBuilder password)
    {
        // POST /api/v1/identity/password/forgot/verify
        password.MapPost("/forgot/verify", async (
                    [FromBody] ForgotPasswordVerifyDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var response = await mediator.Send(new Command(dto));
                    return response.IsSuccess
                        ? Results.Ok(response.Message)
                        : Results.Problem(statusCode: response.StatusCode, detail: response.Message);
                })
            .WithName("Password.Forgot.Verify")
            .AllowAnonymous()
            .WithSummary("Confirma reset de senha via e-mail (anônimo).");
    }
}