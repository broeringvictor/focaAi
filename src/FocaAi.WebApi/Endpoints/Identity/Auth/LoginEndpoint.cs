using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Requests;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MediatR;
using userLogin = FocaAi.Domain.IdentityContext.UseCases.Auth.Login;

namespace FocaAi.WebApi.Endpoints.Identity.Auth
{
    public static partial class IdentityEndpoints
    {
        internal static void MapLoginEndpoint(RouteGroupBuilder identity)
        {
            identity.MapPost("/login",
                async (
                    [FromBody] userLogin.LoginDto dto,
                    [FromServices] IMediator mediator,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] IJwtTokenService jwtTokenService,
                    [FromServices] IConfiguration config,
                    [FromServices] IOptions<IdentityOptions> identityOptions,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    HttpContext httpContext) =>
                {
                    var response = await mediator.Send(new userLogin.Request(dto));
                    if (!response.IsSuccess)
                        return Results.BadRequest(response.Message);

                    // Using username (email) to load user and issue cookies
                    var user = await userManager.FindByEmailAsync(dto.Email);
                    if (user is null)
                        return Results.BadRequest("Credenciais inválidas.");

                    var cookieResponse = await CreateTokensAndCookies(user, userManager, jwtTokenService, config, httpContext);
                    return Results.Ok(cookieResponse);
                })
            .WithName("IdentityLogin")
            .WithSummary("Autentica um usuário e retorna tokens JWT.");
        }
    }
}
