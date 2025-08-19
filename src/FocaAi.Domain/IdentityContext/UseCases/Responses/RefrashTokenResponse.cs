using FocaAi.Domain.IdentityContext.UseCases.Requests;

namespace FocaAi.Domain.IdentityContext.UseCases.Responses
{
    public class RefrashTokenResponse : RefreshTokenModel
    {
        public bool IsStatus { get; set; } = false;
        public string Message { get; set; } = string.Empty;
    }
}
