using FocaAi.Domain.IdentityContext.UseCases.Password.RequestReset;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Password
{
    public static partial class IdentityEndpoints
    {
        public static void MapPasswordRequestResetEndpoint(RouteGroupBuilder password)
        {
            password.MapPost("/request-reset",
                async (
                    [FromServices] IMediator mediator,
                    HttpContext context) =>
                {
                    var jwt = context.Request.Cookies["jwtToken"];
                    if (string.IsNullOrWhiteSpace(jwt))
                        return Results.BadRequest("JWT não encontrado nos cookies.");

                    var response = await mediator.Send(new Request(jwt));
                    return response.IsSuccess
                        ? Results.Ok(response.Message)
                        : Results.Problem(statusCode: response.StatusCode, detail: response.Message);
                })
            .WithName("Identity.Password.RequestReset")
            .RequireAuthorization()
            .WithSummary("Solicita o reset de senha do usuário autenticado.");
        }
    }
}
