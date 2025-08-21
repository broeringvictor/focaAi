using FocaAi.Domain.IdentityContext.UseCases.Password.Forgot.VerifyByEmail;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Password
{
    public static partial class IdentityEndpoints
    {
        public static void MapPasswordForgotVerifyEndpoint(RouteGroupBuilder password)
        {
            password.MapPost("/forgot-verify",
                async (
                    [FromBody] ForgotPasswordVerifyDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var response = await mediator.Send(new Request(dto));
                    return response.IsSuccess
                        ? Results.Ok(response.Message)
                        : Results.Problem(statusCode: response.StatusCode, detail: response.Message);
                })
            .WithName("Identity.Password.ForgotVerify")
            .AllowAnonymous()
            .WithSummary("Confirma o reset de senha por e-mail usando o token recebido.");
        }
    }
}
