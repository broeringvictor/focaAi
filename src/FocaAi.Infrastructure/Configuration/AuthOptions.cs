namespace FocaAi.Infrastructure.Configuration;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuers { get; set; } = "development";
    public string Audience { get; set; } = "development";
    public string PrivateKey { get; set; } = string.Empty;
    public int ExpiresHours { get; set; }
}