using MediatR;
using Microsoft.AspNetCore.Mvc;
using userRegister = FocaAi.Application.IdentityContext.Auth.Register;

namespace FocaAi.WebApi.Endpoints.Identity.Auth;

public static partial class IdentityEndpoints
{
    internal static void MapRegisterEndpoint(RouteGroupBuilder usersGroup)
    {
        // POST /api/v1/identity/users
        usersGroup.MapPost("", async (
                    [FromBody] userRegister.CreateUserDto registerDto,
                    [FromServices] IMediator mediator) =>
                {
                    var request = new userRegister.Command(registerDto);
                    var response = await mediator.Send(request);
                    return response.StatusCode is >= 200 and <= 299
                        ? Results.Ok(response)
                        : Results.BadRequest(response);
                })
            .WithName("Users.Register")
            .WithSummary("Registra um novo usuário.");
    }
}