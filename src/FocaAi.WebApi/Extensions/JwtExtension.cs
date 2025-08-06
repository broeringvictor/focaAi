using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.UseCases.Authenticate;
using Microsoft.IdentityModel.Tokens;

namespace FocaAi.WebApi.Extensions;

public static class JwtExtension
{
    public static string Generate(ResponseData data)
    {
        var handler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(StringConfiguration.Secrets.JwtPrivateKey);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = GenerateClaims(data),
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = credentials,
        };
        var token = handler.CreateToken(tokenDescriptor);
        return handler.WriteToken(token);
    }
    
// No JwtExtension.cs - Gerando com nomes personalizados
    private static ClaimsIdentity GenerateClaims(ResponseData user)
    {
        var ci = new ClaimsIdentity();
        ci.AddClaim(new Claim("id", user.Id));           // minúsculo
        ci.AddClaim(new Claim("fullName", user.FullName)); // camelCase
        ci.AddClaim(new Claim("email", user.Email));       // minúsculo
        foreach (var role in user.Roles)
            ci.AddClaim(new Claim("role", role));          // minúsculo

        return ci;
    }
}