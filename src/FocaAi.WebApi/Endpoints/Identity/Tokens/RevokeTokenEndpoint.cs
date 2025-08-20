using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using MediatR;
using FocaAi.Domain.IdentityContext.UseCases.Tokens.Revoke;

namespace FocaAi.WebApi.Endpoints.Identity.Tokens
{
    public static partial class IdentityEndpoints
    {
        public static void MapTokensRevokeEndpoint(RouteGroupBuilder identity)
        {
            var tokens = identity.MapGroup("/tokens")
                .WithOpenApi()
                .WithTags("Identity", "Identity - Tokens");

            // POST /api/v1/identity/tokens/revoke
            tokens.MapPost("/revoke", async Task<IResult> (HttpContext context, IMediator mediator) =>
            {
                var jwt = context.Request.Cookies["jwtToken"];
                if (string.IsNullOrWhiteSpace(jwt))
                    return Results.BadRequest("JWT não encontrado nos cookies.");

                var resp = await mediator.Send(new Request(jwt));
                if (!resp.IsSuccess)
                    return Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);

                // Clear auth cookies on success
                context.Response.Cookies.Delete("jwtToken");
                context.Response.Cookies.Delete("jwtRefreshToken");
                return Results.Ok(resp.Message);
            })
            .WithName("Identity.Tokens.Revoke")
            .WithSummary("Revoga o JWT atual e efetua logout.");
        }
    }
}
