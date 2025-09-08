using FocaAi.Application.IdentityContext.Tokens.Refresh;
using MediatR;

namespace FocaAi.WebApi.Endpoints.Identity.Tokens;

public static partial class IdentityEndpoints
{
    // Legacy refresh endpoint removed. Logic now in Sessions/SessionsEndpoints.cs (Sessions.Refresh)
    public static void MapTokensRefreshEndpoint(RouteGroupBuilder _) { /* intentionally no-op */ }
}