using MediatR;
using Microsoft.AspNetCore.Mvc;
using userRegister = FocaAi.Application.IdentityContext.UseCases.Auth.Register;

namespace FocaAi.WebApi.Endpoints.Identity.Auth;

public static partial class IdentityEndpoints
{
    internal static void MapRegisterEndpoint(RouteGroupBuilder identity)
    {
        identity.MapPost("/register",
                async (
                    [FromBody] userRegister.CreateUserDto registerDto,
                    [FromServices] IMediator mediator) => // Injetamos o Mediator
                {
                    // Criamos o request e enviamos para o handler correspondente
                    var request = new userRegister.Request(registerDto);
                    var response = await mediator.Send(request);

                    // Retornamos o resultado com base no status code da resposta
                    if (response.StatusCode is >= 200 and <= 299)
                        return Results.Ok(response);

                    return Results.BadRequest(response);
                })
            .WithName("IdentityRegister")
            .WithSummary("Registra um novo usuário.");
    }
}