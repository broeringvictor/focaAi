using FocaAi.Domain.IdentityContext.UseCases.Requests;
using userRegister = FocaAi.Domain.IdentityContext.UseCases.Auth.Register;
using userLogin = FocaAi.Domain.IdentityContext.UseCases.Auth.Login;

namespace FocaAi.Domain.IdentityContext.UseCases.Contracts
{
    public interface IAuthService
    {
        Task<RefrashTokenResponse> LoginAsync(userLogin.Request user);
        Task<RefrashTokenResponse> RefreshTokenAsync(string jwtToken, string refreshToken);
        Task<userRegister.Response> RegisterUserAsync(userRegister.Request user);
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