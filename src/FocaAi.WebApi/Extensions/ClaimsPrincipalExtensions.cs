using System.Security.Claims;

namespace FocaAi.WebApi.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Obtém o ID do usuário a partir das claims (NameIdentifier, sub, ou id).
    /// </summary>
    /// <param name="principal">O ClaimsPrincipal (User).</param>
    /// <returns>O ID do usuário como long?, ou null se não for encontrado.</returns>
    public static long? GetUserId(this ClaimsPrincipal principal)
    {
        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)
                          ?? principal.FindFirst("sub")
                          ?? principal.FindFirst("id");

        if (userIdClaim is not null && long.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }

        return null;
    }
}