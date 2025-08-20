using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;

namespace FocaAi.Domain.IdentityContext.UseCases.Requests
{
    public class RefrashTokenResponse : RefreshTokenDto
    {
        public bool IsStatus { get; set; } = false;
        public string Message { get; set; } = string.Empty;
    }
}