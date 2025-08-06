using System.Security.Claims;

namespace FocaAi.WebApi.Extensions;

// No ClaimsPrincipalExtension.cs - Lendo com os mesmos nomes
public static class ClaimsPrincipalExtension
{
    public static string Id(this ClaimsPrincipal user) 
        => user.Claims.FirstOrDefault(c => c.Type == "id")?.Value ?? string.Empty;
    
    public static string FullName(this ClaimsPrincipal user) 
        => user.Claims.FirstOrDefault(c => c.Type == "fullName")?.Value ?? string.Empty;
    
    public static string Email(this ClaimsPrincipal user) 
        => user.Claims.FirstOrDefault(c => c.Type == "email")?.Value ?? string.Empty;
}