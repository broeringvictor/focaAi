using System.Security.Claims;
using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Contracts
{
    public interface IJwtTokenService
    {
        string GenerateJwtToken(ExtendIdentityUser user, IList<string> roles, int refreshExpire);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }

}
