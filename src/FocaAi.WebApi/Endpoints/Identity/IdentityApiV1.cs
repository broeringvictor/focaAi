using AuthEndpoints = FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints;
using EmailEndpoints = FocaAi.WebApi.Endpoints.Identity.Email.IdentityEndpoints;
using PasswordGroupEndpoints = FocaAi.WebApi.Endpoints.Identity.Password.IdentityEndpoints;
using TokensEndpoints = FocaAi.WebApi.Endpoints.Identity.Tokens.IdentityEndpoints;
using TwoFactorEndpoints = FocaAi.WebApi.Endpoints.Identity.TwoFactor.IdentityEndpoints;
using AccountEndpoints = FocaAi.WebApi.Endpoints.Identity.Account.IdentityEndpoints;
using ProfileEndpoints = FocaAi.WebApi.Endpoints.Identity.Profile.IdentityEndpoints;

namespace FocaAi.WebApi.Endpoints.Identity
{
    public static partial class IdentityEndpoints
    {
        public static IEndpointRouteBuilder MapIdentityApiV1(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/v1/identity")
                .WithOpenApi();

            // Auth
            var authGroup = group.MapGroup("/auth").WithTags("Identity - Auth");
            AuthEndpoints.MapRegisterEndpoint(authGroup);
            AuthEndpoints.MapLoginEndpoint(authGroup);
            AuthEndpoints.MapLogoutEndpoint(authGroup);

            // Profile
            var profileGroup = group.MapGroup("/profile").WithTags("Identity - Profile");
            ProfileEndpoints.MapProfileGetEndpoint(profileGroup);
            ProfileEndpoints.MapProfileUpdateEndpoint(profileGroup);

            // Email
            var emailGroup = group.MapGroup("/email").WithTags("Identity - Email");
            EmailEndpoints.MapEmailConfirmEndpoint(emailGroup);
            EmailEndpoints.MapEmailResendConfirmationEndpoint(emailGroup);
            EmailEndpoints.MapEmailRequestConfirmationEndpoint(emailGroup);

            // Tokens
            var tokensGroup = group.MapGroup("/tokens").WithTags("Identity - Tokens");
            TokensEndpoints.MapTokensRefreshEndpoint(tokensGroup);
            TokensEndpoints.MapTokensRevokeEndpoint(tokensGroup);

            // Password
            var passwordGroup = group.MapGroup("/password").WithTags("Identity - Password");
            PasswordGroupEndpoints.MapPasswordRequestResetEndpoint(passwordGroup);
            PasswordGroupEndpoints.MapPasswordVerifyResetEndpoint(passwordGroup);
            PasswordGroupEndpoints.MapPasswordForgotRequestByEmailEndpoint(passwordGroup);
            PasswordGroupEndpoints.MapPasswordForgotVerifyEndpoint(passwordGroup);

            // 2FA
            var twoFactorGroup = group.MapGroup("/2fa").WithTags("Identity - TwoFactor");
            TwoFactorEndpoints.MapTwoFactorEnableEndpoint(twoFactorGroup);
            TwoFactorEndpoints.MapTwoFactorVerifyEndpoint(twoFactorGroup);
            TwoFactorEndpoints.MapTwoFactorDisableEndpoint(twoFactorGroup);
            TwoFactorEndpoints.MapTwoFactorRequestCodeEndpoint(twoFactorGroup);

            // Account
            var accountGroup = group.MapGroup("/account").WithTags("Identity - Account");
            AccountEndpoints.MapAccountLockEndpoint(accountGroup);
            AccountEndpoints.MapAccountRequestUnlockEndpoint(accountGroup);
            AccountEndpoints.MapAccountUnlockVerifyEndpoint(accountGroup);
            AccountEndpoints.MapAccountUnlockByAdminEndpoint(accountGroup);

            return routes;
        }
    }
}
