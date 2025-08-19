namespace FocaAi.Domain.IdentityContext.UseCases.Requests
{
    public class RefreshTokenModel
    {
        public string JwtToken { get; set; } = string.Empty;    
        public string JwtRefreshToken { get; set; } = string.Empty;

        public DateTime JwtRefreshTokenExpire { get; set; } = DateTime.Now;
        public DateTime JwtTokenExpire { get; set; } = DateTime.Now;
    }
}
