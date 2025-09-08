using FocaAi.Application.IdentityContext.Password.PasswordVerifyReset;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Password;

public static partial class IdentityEndpoints
{
    public static void MapPasswordVerifyResetEndpoint(RouteGroupBuilder password)
    {
        // POST /api/v1/identity/password/reset/verify
        password.MapPost("/reset/verify", async (
                    [FromBody] VerifyPasswordResetDto dto,
                    [FromServices] IMediator mediator,
                    HttpContext context) =>
                {
                    var jwt = context.Request.Cookies["jwtToken"];
                    if (string.IsNullOrWhiteSpace(jwt))
                        return Results.BadRequest("JWT não encontrado nos cookies.");

                    var response = await mediator.Send(new Request(jwt, dto.Token, dto.NewPassword, dto.OldPassword));
                    return response.IsSuccess
                        ? Results.Ok(response.Message)
                        : Results.Problem(statusCode: response.StatusCode, detail: response.Message);
                })
            .WithName("Password.Reset.Verify")
            .RequireAuthorization()
            .WithSummary("Confirma o reset de senha autenticado.");
    }
}

public sealed record VerifyPasswordResetDto(string Token, string NewPassword, string OldPassword);