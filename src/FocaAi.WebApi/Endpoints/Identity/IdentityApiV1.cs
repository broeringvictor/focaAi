using AuthEndpoints = FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints;
using EmailEndpoints = FocaAi.WebApi.Endpoints.Identity.Email.IdentityEndpoints;
using PasswordGroupEndpoints = FocaAi.WebApi.Endpoints.Identity.Password.IdentityEndpoints;
using SessionsEndpoints = FocaAi.WebApi.Endpoints.Identity.Sessions.IdentityEndpoints;
using TwoFactorEndpoints = FocaAi.WebApi.Endpoints.Identity.TwoFactor.IdentityEndpoints;
using AccountEndpoints = FocaAi.WebApi.Endpoints.Identity.Account.IdentityEndpoints;
using ProfileEndpoints = FocaAi.WebApi.Endpoints.Identity.Profile.IdentityEndpoints;

namespace FocaAi.WebApi.Endpoints.Identity;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityApiV1(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/v1/identity")
            .WithOpenApi();

        // Users (registration)
        var usersGroup = group.MapGroup("/users").WithTags("Identity - Users");
        AuthEndpoints.MapRegisterEndpoint(usersGroup); // POST /users

        // Profile (current user)
        var profileMeGroup = group.MapGroup("/users/me").WithTags("Identity - Profile");
        ProfileEndpoints.MapProfileGetEndpoint(profileMeGroup);   // GET /users/me
        ProfileEndpoints.MapProfileUpdateEndpoint(profileMeGroup); // PUT /users/me

        // Sessions (login/logout + token lifecycle)
        var sessionsGroup = group.MapGroup("/sessions").WithTags("Identity - Sessions");
        SessionsEndpoints.MapSessionCreateEndpoint(sessionsGroup);
        // "Delete current" logs out the current session (e.g., current device/browser).
        SessionsEndpoints.MapSessionDeleteCurrentEndpoint(sessionsGroup);
        SessionsEndpoints.MapSessionRefreshEndpoint(sessionsGroup);
        // "Revoke" invalidates all sessions/tokens for the user (global logout).
        SessionsEndpoints.MapSessionRevokeEndpoint(sessionsGroup);

        // Emails (confirmation flows)
        var emailsGroup = group.MapGroup("/emails").WithTags("Identity - Emails");
        EmailEndpoints.MapEmailConfirmEndpoint(emailsGroup);              // GET /emails/confirmation
        EmailEndpoints.MapEmailResendConfirmationEndpoint(emailsGroup);   // POST /emails/confirmation/resend
        EmailEndpoints.MapEmailRequestConfirmationEndpoint(emailsGroup);  // POST /emails/confirmation/request

        // Password flows
        var passwordGroup = group.MapGroup("/password").WithTags("Identity - Password");
        PasswordGroupEndpoints.MapPasswordRequestResetEndpoint(passwordGroup);       // POST /password/reset
        PasswordGroupEndpoints.MapPasswordVerifyResetEndpoint(passwordGroup);        // POST /password/reset/verify
        PasswordGroupEndpoints.MapPasswordForgotRequestByEmailEndpoint(passwordGroup); // POST /password/forgot
        PasswordGroupEndpoints.MapPasswordForgotVerifyEndpoint(passwordGroup);         // POST /password/forgot/verify

        // Two-Factor
        var twoFactorGroup = group.MapGroup("/2fa").WithTags("Identity - TwoFactor");
        TwoFactorEndpoints.MapTwoFactorEnableEndpoint(twoFactorGroup);   // PUT /2fa
        TwoFactorEndpoints.MapTwoFactorVerifyEndpoint(twoFactorGroup);   // POST /2fa/verify
        TwoFactorEndpoints.MapTwoFactorDisableEndpoint(twoFactorGroup);  // DELETE /2fa
        TwoFactorEndpoints.MapTwoFactorRequestCodeEndpoint(twoFactorGroup); // POST /2fa/code

        // Accounts (administrative & self-service lock/unlock)
        var accountsGroup = group.MapGroup("/accounts").WithTags("Identity - Accounts");
        AccountEndpoints.MapAccountLockEndpoint(accountsGroup);             // POST /accounts/{userName}/lock
        AccountEndpoints.MapAccountRequestUnlockEndpoint(accountsGroup);    // POST /accounts/{userName}/unlock/request
        AccountEndpoints.MapAccountUnlockVerifyEndpoint(accountsGroup);     // GET /accounts/{userName}/unlock/verify
        AccountEndpoints.MapAccountUnlockByAdminEndpoint(accountsGroup);    // POST /accounts/{userName}/unlock/admin

        return routes;
    }
}