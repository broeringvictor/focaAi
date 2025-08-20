using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
// 1. O using para o 'RegisterUserModel' foi removido pois não é mais necessário.
// using FocaAi.Domain.IdentityContext.UseCases.Requests; 

// 2. O apelido 'userRegister' que criamos agora será usado.
using userRegister = FocaAi.Domain.IdentityContext.UseCases.Auth.Register;

namespace FocaAi.WebApi.Endpoints.Identity.Auth
{
    public static partial class IdentityEndpoints
    {
        internal static void MapRegisterEndpoint(RouteGroupBuilder identity)
        {
            identity.MapPost("/register",
                    // 3. A assinatura foi alterada para retornar IResult e receber o DTO correto.
                    async Task<IResult> (
                        [FromBody] userRegister.CreateUserDto registerDto, 
                        [FromServices] IAuthService authService) =>
                    {
                        // 4. Criamos o objeto 'Request' que o serviço espera, passando o DTO.
                        var request = new userRegister.Request(registerDto);

                        // 5. Chamamos o serviço com o objeto 'request' correto.
                        var response = await authService.RegisterUserAsync(request);

                        // 6. Verificamos o StatusCode da resposta do serviço para decidir o que retornar.
                        if (response.StatusCode >= 200 && response.StatusCode <= 299)
                        {
                            return TypedResults.Ok(response);
                        }

                        return TypedResults.BadRequest(response);
                    })
                .WithName("IdentityRegister")
                .WithSummary("Registra um novo usuário.");
        }
    }
}