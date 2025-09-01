using FocaAi.Application.IdentityContext.UseCases.Password.Forgot.RequestByEmail;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Request = FocaAi.Application.IdentityContext.UseCases.Password.Forgot.RequestByEmail.Request;

namespace FocaAi.WebApi.Endpoints.Identity.Password;

public static partial class IdentityEndpoints
{
    public static void MapPasswordForgotRequestByEmailEndpoint(RouteGroupBuilder password)
    {
        password.MapPost("/forgot-request",
                async (
                    [FromBody] ForgotPasswordRequestDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var response = await mediator.Send(new Request(dto));
                    return response.IsSuccess
                        ? Results.Ok(response.Message)
                        : Results.Problem(statusCode: response.StatusCode, detail: response.Message);
                })
            .WithName("Identity.Password.ForgotRequestByEmail")
            .AllowAnonymous()
            .WithSummary("Solicita o reset de senha por e-mail sem autenticação.");
    }
}