namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts
{
    public class RefreshTokenDto
    {
        public string JwtToken { get; set; } = string.Empty;    
        public string JwtRefreshToken { get; set; } = string.Empty;

        public DateTime JwtRefreshTokenExpire { get; set; } = DateTime.UtcNow;
        public DateTime JwtTokenExpire { get; set; } = DateTime.UtcNow;
    }
}
