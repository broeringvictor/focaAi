using FocaAi.Domain.IdentityContext.UseCases.Requests;
using FocaAi.Domain.IdentityContext.UseCases.Responses;

namespace FocaAi.Domain.IdentityContext.UseCases.Contracts
{
    public interface IAuthService
    {
        Task<RefrashTokenResponse> LoginAsync(LoginUserModel user);
        Task<RefrashTokenResponse> RefreshTokenAsync(string jwtToken, string refreshToken);
        Task<RefrashTokenResponse> RegisterUserAsync(RegisterUserModel user);
        Task<RefrashTokenResponse> LogoutAsync(string jwtToken);
        Task<RefrashTokenResponse> RevokeTokenLogoutAsync(string jwtToken);
        Task<RefrashTokenResponse> VerifyEmailConfirmationAsync(string userName, string token);
        Task<RefrashTokenResponse> RequestPasswordResetAsync(string jwtToken);        
        Task<RefrashTokenResponse> VerifyPasswordResetAsync(string jwtToken, string token, string newPassword, string oldPassword);
        Task<RefrashTokenResponse> RequestConfirmationEmailAsync(string userName);
        Task<RefrashTokenResponse> Verify2FactorAuthenticationAsync(string userName, string verificationCode);
        Task<RefrashTokenResponse> Disable2FactorAuthenticationForUserAsync(string userName);        

        Task<RefrashTokenResponse> Enable2FactorAuthenticationForUserAsync(string userName);
        Task<RefrashTokenResponse> UnlockAccountVerifiedByEmailAsync(string userName, string token);
        Task<RefrashTokenResponse> UnlockAccountVerifiedByAdminAsync(string userName);
        Task<RefrashTokenResponse> LockAccountAsync(string userName);
        Task<RefrashTokenResponse> RequestUnlockAsync(string userName);
        Task<RefrashTokenResponse> UpdateUserDetailsAsync(string jwtToken, RegisterUserModel userUpdateDetails);
        Task<RefrashTokenResponse> ViewUserDetailsAsync(string userName);
    }
}