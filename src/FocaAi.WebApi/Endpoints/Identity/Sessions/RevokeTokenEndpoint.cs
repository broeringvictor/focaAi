using FocaAi.Application.IdentityContext.Tokens.Revoke;
using MediatR;

namespace FocaAi.WebApi.Endpoints.Identity.Tokens;

public static partial class IdentityEndpoints
{
    // Legacy revoke endpoint removed. Logic now in Sessions/SessionsEndpoints.cs (Sessions.RevokeCurrent)
    public static void MapTokensRevokeEndpoint(RouteGroupBuilder _) { /* intentionally no-op */ }
}