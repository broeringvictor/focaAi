using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FocaAi.WebApi.Services;

public interface IJwtWebTokenService
{
    string CreateToken(ExtendIdentityUser extendIdentityUser, IEnumerable<Claim> extraClaims);
    string CreateRefreshToken(ExtendIdentityUser extendIdentityUser, IEnumerable<Claim> extraClaims);
}

public class JwtWebTokenService(IOptions<JwtOptions> jwtOptionsAccessor) : IJwtWebTokenService
{
    private readonly JwtOptions _jwtOptions = jwtOptionsAccessor.Value;

    public string CreateToken(ExtendIdentityUser extendIdentityUser, IEnumerable<Claim>? extraClaims)
    {
        // CORRIGIDO: Usa a propriedade PrivateKey da sua nova classe.
        var privateKey = !string.IsNullOrWhiteSpace(_jwtOptions.PrivateKey)
            ? _jwtOptions.PrivateKey
            : StringConfiguration.Secrets.JwtPrivateKey; // Mantém o fallback

        var keyBytes = Encoding.ASCII.GetBytes(privateKey);
        var signingKey = new SymmetricSecurityKey(keyBytes);
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, extendIdentityUser.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, extendIdentityUser.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Name, string.IsNullOrWhiteSpace(extendIdentityUser.FullName) ? (extendIdentityUser.UserName ?? string.Empty) : extendIdentityUser.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("n"))
        };

        if (extraClaims != null)
        {
            claims.AddRange(extraClaims);
        }

        var expires = DateTime.UtcNow.AddHours(_jwtOptions.ExpiresHours > 0 ? _jwtOptions.ExpiresHours : 8);

        var token = new JwtSecurityToken(
            // CORRIGIDO: Usa a propriedade Issuers (string) diretamente.
            issuer: _jwtOptions.Issuers,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string CreateRefreshToken(ExtendIdentityUser extendIdentityUser, IEnumerable<Claim> extraClaims)
    {
        // CORRIGIDO: Usa a propriedade PrivateKey da sua nova classe.
        var privateKey = !string.IsNullOrWhiteSpace(_jwtOptions.PrivateKey)
            ? _jwtOptions.PrivateKey
            : StringConfiguration.Secrets.JwtPrivateKey;

        var keyBytes = Encoding.ASCII.GetBytes(privateKey);
        var signingKey = new SymmetricSecurityKey(keyBytes);
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            // ... claims
        };

        var expires = DateTime.UtcNow.AddDays(30);

        var token = new JwtSecurityToken(
            // CORRIGIDO: Usa a propriedade Issuers (string) diretamente.
            issuer: _jwtOptions.Issuers,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}