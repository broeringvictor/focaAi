using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ardalis.GuardClauses;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Requests;
using FocaAi.Domain.IdentityContext.UseCases.Responses;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using ShareMemories.Application.Resources;

namespace FocaAi.Infrastructure.IdentityContext.InternalServices
{
    #region Summary
    /// <summary>
    /// Serviço central para gerenciar toda a lógica de autenticação e identidade de usuário.
    /// Responsabilidades incluem:
    /// - Registro, login e logout de usuários.
    /// - Gerenciamento de tokens JWT (criação, atualização e revogação).
    /// - Processos de confirmação de e-mail e redefinição de senha.
    /// - Bloqueio e desbloqueio de contas de usuário.
    /// - Visualização e atualização de perfis de usuário.
    /// </summary>
    #endregion
    public class AuthService : IAuthService
    {
        #region Fields & Constructor

        private readonly UserManager<ExtendIdentityUser> _userManager;
        private readonly SignInManager<ExtendIdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole<long>> _roleManager;
        private readonly IOptions<IdentityOptions> _identityOptions;
        private readonly IConfiguration _config;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailSender _emailSender;
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<AuthService> _logger;
        private bool _isRefreshing = false;

        public AuthService(
            ILogger<AuthService> logger,
            IMemoryCache memoryCache,
            IOptions<IdentityOptions> identityOptions,
            RoleManager<IdentityRole<long>> roleManager,
            UserManager<ExtendIdentityUser> userManager,
            IConfiguration config,
            IJwtTokenService jwtTokenService,
            SignInManager<ExtendIdentityUser> signInManager,
            IHttpContextAccessor httpContextAccessor,
            IEmailSender emailSender)
        {
            _logger = logger;
            _memoryCache = memoryCache;
            _identityOptions = identityOptions;
            _roleManager = roleManager;
            _userManager = userManager;
            _config = config;
            _jwtTokenService = jwtTokenService;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
            _emailSender = emailSender;
        }

        #endregion

        #region Core Authentication APIs

        public async Task<RefrashTokenResponse> RegisterUserAsync(RegisterUserModel user)
        {
            Guard.Against.Null(user, nameof(user), "User credentials are not valid");

            const string defaultRole = "User";
            var registerResponse = new RefrashTokenResponse { Message = $"Username: {user.UserName} registered successfully. You can now login" };

            if (await IsUsernameOrEmailTakenAsync(user.UserName, user.Email))
            {
                registerResponse.Message = $"Username {user.UserName} or Email {user.Email}, already exists within the system";
                return registerResponse;
            }

            var identityUser = new ExtendIdentityUser
            {
                UserName = user.UserName,
                Email = user.Email,
                FullName = user.FullName,
                LastUpdated = DateTime.UtcNow,
                EmailConfirmed = !_identityOptions.Value.SignIn.RequireConfirmedEmail,
            };

            if (!await _roleManager.RoleExistsAsync(defaultRole))
            {
                registerResponse.Message = $"Role: {defaultRole} - doesn't exist.";
                return registerResponse;
            }

            var result = await _userManager.CreateAsync(identityUser, user.Password);
            if (!result.Succeeded)
            {
                var errors = new StringBuilder();
                result.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                registerResponse.Message = errors.ToString();
                return registerResponse;
            }

            var roleAssignResult = await _userManager.AddToRoleAsync(identityUser, "User");
            if (!roleAssignResult.Succeeded)
            {
                var roleErrors = new StringBuilder();
                roleAssignResult.Errors.ToList().ForEach(err => roleErrors.AppendLine(err.Description));
                registerResponse.Message = $"Username: {user.UserName} registered, but there was an issue assigning roles: {roleErrors}";
                return registerResponse;
            }

            if (_identityOptions.Value.SignIn.RequireConfirmedEmail)
            {
                string verificationCode = await _userManager.GenerateEmailConfirmationTokenAsync(identityUser);
                await SendEmailTaskAsync(identityUser, verificationCode, EmailType.ConfirmationEmail);
                registerResponse.Message = $"Username: {user.UserName} registered successfully. A confirmation email has been sent to {identityUser.Email}.";
            }

            registerResponse.IsStatus = true;
            return registerResponse;
        }

        public async Task<RefrashTokenResponse> LoginAsync(LoginUserModel user)
        {
            Guard.Against.Null(user, nameof(user), "User credentials are not valid");

            var response = new RefrashTokenResponse();
            var identityUser = await _userManager.FindByNameAsync(user.UserName);

            if (identityUser is null)
            {
                response.Message = "Credentials are not valid";
                return response;
            }

            if (_identityOptions.Value.SignIn.RequireConfirmedEmail && !await _userManager.IsEmailConfirmedAsync(identityUser))
            {
                response.Message = "User has not yet confirmed their email address. Check your Spam folder";
                return response;
            }

            if (await _userManager.IsLockedOutAsync(identityUser))
            {
                response.Message = $"Account is locked. Please wait {_identityOptions.Value.Lockout.DefaultLockoutTimeSpan.TotalMinutes} minutes before trying again.";
                return response;
            }

            await _signInManager.SignOutAsync();
            var loginResult = await _signInManager.PasswordSignInAsync(identityUser, user.Password, user.IsPersistent, lockoutOnFailure: true);

            if (loginResult.Succeeded)
            {
                IList<string> roles = await VerifyUserRolesAsync(identityUser);
                await AssignJwtTokensResponse(response, identityUser, roles);
            }
            else if (loginResult.IsLockedOut || loginResult.IsNotAllowed)
            {
                response.Message = $"Account is either locked (wait {_identityOptions.Value.Lockout.DefaultLockoutTimeSpan} minutes) or you are not allowed to sign-in.";
            }
            else
            {
                response.Message = "Invalid login attempt. Please check your username and password.";
            }

            return response;
        }

        public async Task<RefrashTokenResponse> LogoutAsync(string jwtToken)
        {
            Guard.Against.NullOrEmpty(jwtToken, nameof(jwtToken), "Token is not valid");

            var response = new RefrashTokenResponse { Message = "Successfully logged out" };
            var principal = _jwtTokenService.GetPrincipalFromExpiredToken(jwtToken);

            if (principal?.Identity?.Name is not null)
            {
                var identityUser = await _userManager.FindByNameAsync(principal.Identity.Name);
                if (identityUser is not null)
                {
                    identityUser.RefreshToken = null;
                    identityUser.RefreshTokenExpiry = null;
                    identityUser.LastUpdated = DateTime.UtcNow;
                    await _userManager.UpdateAsync(identityUser);
                }
            }

            await _signInManager.SignOutAsync();
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete("jwtToken");
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete("jwtRefreshToken");
            response.IsStatus = true;

            return response;
        }

        public async Task<RefrashTokenResponse> VerifyEmailConfirmationAsync(string userName, string token)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));
            Guard.Against.NullOrEmpty(token, nameof(token));

            var response = new RefrashTokenResponse { Message = "Email confirmation successful, you can now login." };
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid credentials or token";
                return response;
            }

            var result = await _userManager.ConfirmEmailAsync(identityUser, token);
            if (result.Succeeded)
            {
                response.IsStatus = true;
            }
            else
            {
                var errors = new StringBuilder();
                result.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                response.Message = errors.ToString();
            }

            return response;
        }

        public async Task<RefrashTokenResponse> RequestConfirmationEmailAsync(string userName)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));

            var response = new RefrashTokenResponse { Message = "A new confirmation email has been sent - check your Spam folder." };
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid credentials supplied.";
                return response;
            }

            if (identityUser.EmailConfirmed)
            {
                response.Message = "Email address has already been confirmed.";
            }
            else
            {
                string verificationCode = await _userManager.GenerateEmailConfirmationTokenAsync(identityUser);
                await SendEmailTaskAsync(identityUser, verificationCode, EmailType.ConfirmationEmail);
                response.IsStatus = true;
            }

            return response;
        }

        public async Task<RefrashTokenResponse> Verify2FactorAuthenticationAsync(string userName, string verificationCode)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));
            Guard.Against.NullOrEmpty(verificationCode, nameof(verificationCode));

            var response = new RefrashTokenResponse();
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid credentials supplied.";
                return response;
            }

            var provider = TokenOptions.DefaultEmailProvider;
            var isValid = await _userManager.VerifyTwoFactorTokenAsync(identityUser, provider, verificationCode);

            if (!isValid)
            {
                response.Message = "Invalid or expired verification code.";
                return response;
            }

            var enableResult = await _userManager.SetTwoFactorEnabledAsync(identityUser, true);
            if (!enableResult.Succeeded)
            {
                var errors = new StringBuilder();
                enableResult.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                response.Message = errors.ToString();
                return response;
            }

            identityUser.LastUpdated = DateTime.UtcNow;
            await _userManager.UpdateAsync(identityUser);

            response.IsStatus = true;
            response.Message = "Two-factor authentication has been enabled.";
            return response;
        }

        public async Task<RefrashTokenResponse> Disable2FactorAuthenticationForUserAsync(string userName)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));

            var response = new RefrashTokenResponse();
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid credentials supplied.";
                return response;
            }

            if (!identityUser.TwoFactorEnabled)
            {
                response.IsStatus = true;
                response.Message = "Two-factor authentication is already disabled.";
                return response;
            }

            var result = await _userManager.SetTwoFactorEnabledAsync(identityUser, false);
            if (!result.Succeeded)
            {
                var errors = new StringBuilder();
                result.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                response.Message = errors.ToString();
                return response;
            }

            identityUser.LastUpdated = DateTime.UtcNow;
            await _userManager.UpdateAsync(identityUser);

            response.IsStatus = true;
            response.Message = "Two-factor authentication has been disabled.";
            return response;
        }

        public async Task<RefrashTokenResponse> Enable2FactorAuthenticationForUserAsync(string userName)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));

            var response = new RefrashTokenResponse();
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid credentials supplied.";
                return response;
            }

            if (_identityOptions.Value.SignIn.RequireConfirmedEmail && !await _userManager.IsEmailConfirmedAsync(identityUser))
            {
                response.Message = "Email must be confirmed before enabling two-factor authentication.";
                return response;
            }

            if (identityUser.TwoFactorEnabled)
            {
                response.IsStatus = true;
                response.Message = "Two-factor authentication is already enabled.";
                return response;
            }

            var provider = TokenOptions.DefaultEmailProvider;
            var code = await _userManager.GenerateTwoFactorTokenAsync(identityUser, provider);

            // Send 2FA verification code via email
            await _emailSender.SendEmailAsync(identityUser.Email!, "2FA verification code", $"Your verification code is: {code}");

            response.IsStatus = true;
            response.Message = "A two-factor verification code has been sent to your email.";
            return response;
        }

        #endregion

        #region User Profile Management APIs

        public async Task<RefrashTokenResponse> UpdateUserDetailsAsync(string jwtToken, RegisterUserModel userUpdateDetails)
        {
            Guard.Against.Null(userUpdateDetails, nameof(userUpdateDetails));
            Guard.Against.NullOrEmpty(jwtToken, nameof(jwtToken));

            var response = new RefrashTokenResponse();
            var claimsPrincipal = _jwtTokenService.GetPrincipalFromExpiredToken(jwtToken);

            if (claimsPrincipal?.Identity?.Name is null)
            {
                response.Message = "JWT Bearer is not valid during update process.";
                return response;
            }

            var identityUser = await _userManager.FindByNameAsync(claimsPrincipal.Identity.Name);
            if (identityUser is null)
            {
                response.Message = $"User '{claimsPrincipal.Identity.Name}' not found.";
                return response;
            }

            if (!string.IsNullOrEmpty(userUpdateDetails.Email))
            {
                var userByEmail = await _userManager.FindByEmailAsync(userUpdateDetails.Email);
                if (userByEmail is not null && userByEmail.UserName != claimsPrincipal.Identity.Name)
                {
                    response.Message = "Email has already been assigned to another user.";
                    return response;
                }
            }

            identityUser.Email = !string.IsNullOrEmpty(userUpdateDetails.Email) ? userUpdateDetails.Email : identityUser.Email;
            identityUser.FullName = !string.IsNullOrEmpty(userUpdateDetails.FullName) ? userUpdateDetails.FullName : identityUser.FullName;

            var roles = await _userManager.GetRolesAsync(identityUser);
            await AssignJwtTokensResponse(response, identityUser, roles);

            if (response.IsStatus)
            {
                response.Message = "User details have been updated.";
                await SendEmailTaskAsync(identityUser, string.Empty, EmailType.DetailsUpdated);
            }

            return response;
        }

        public async Task<RefrashTokenResponse> ViewUserDetailsAsync(string userName)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));

            var response = new RefrashTokenResponse { Message = $"Details for {userName}" };
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid credentials supplied.";
                return response;
            }

            var roles = await _userManager.GetRolesAsync(identityUser);
            var userDetails = new StringBuilder();
            userDetails.AppendLine($"User ID: {identityUser.Id}");
            userDetails.AppendLine($"Username: {identityUser.UserName}");
            userDetails.AppendLine($"Email: {identityUser.Email}");
            userDetails.AppendLine($"Full Name: {identityUser.FullName}");
            userDetails.AppendLine("Roles: " + string.Join(", ", roles));

            response.IsStatus = true;
            response.Message = userDetails.ToString();
            return response;
        }

        #endregion

        #region Token Management APIs

        public async Task<RefrashTokenResponse> RefreshTokenAsync(string jwtToken, string refreshToken)
        {
            var response = new RefrashTokenResponse();
            if (_isRefreshing)
            {
                response.Message = "Token is already refreshing.";
                return response;
            }

            try
            {
                _isRefreshing = true;
                var principal = _jwtTokenService.GetPrincipalFromExpiredToken(jwtToken);

                if (principal?.Identity?.Name is null)
                {
                    await LogoutAsync(jwtToken);
                    response.Message = "JWT Bearer is not valid.";
                    return response;
                }

                var identityUser = await _userManager.FindByNameAsync(principal.Identity.Name);
                if (identityUser is null || identityUser.RefreshToken != refreshToken || identityUser.RefreshTokenExpiry < DateTime.Now)
                {
                    await LogoutAsync(jwtToken);
                    response.Message = "Invalid or expired Refresh Token. Please login again.";
                    return response;
                }

                var roles = await _userManager.GetRolesAsync(identityUser);
                await AssignJwtTokensResponse(response, identityUser, roles);

                return response;
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        public async Task<RefrashTokenResponse> RevokeTokenLogoutAsync(string jwtToken)
        {
            Guard.Against.NullOrEmpty(jwtToken, nameof(jwtToken));

            var response = new RefrashTokenResponse { Message = "Successfully revoked JWT. Please login again.", IsStatus = true };
            var claimsPrincipal = _jwtTokenService.GetPrincipalFromExpiredToken(jwtToken);

            if (claimsPrincipal?.Identity?.Name is null)
            {
                response.IsStatus = false;
                response.Message = "JWT Bearer is not valid during revoke process.";
                return response;
            }

            var identityUser = await _userManager.FindByNameAsync(claimsPrincipal.Identity.Name);
            if (identityUser is null)
            {
                response.IsStatus = false;
                response.Message = $"User '{claimsPrincipal.Identity.Name}' not found.";
                return response;
            }

            identityUser.RefreshToken = null;
            identityUser.RefreshTokenExpiry = null;
            identityUser.LastUpdated = DateTime.UtcNow;
            var result = await _userManager.UpdateAsync(identityUser);

            if (!result.Succeeded)
            {
                response.IsStatus = false;
                var errors = new StringBuilder();
                result.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                response.Message = errors.ToString();
            }
            else
            {
                await _signInManager.SignOutAsync();
                _httpContextAccessor.HttpContext?.Response.Cookies.Delete("jwtToken");
                _httpContextAccessor.HttpContext?.Response.Cookies.Delete("jwtRefreshToken");
                CacheRevokedToken(jwtToken, response, claimsPrincipal);
            }

            return response;
        }

        #endregion

        #region Password Management APIs

        public async Task<RefrashTokenResponse> VerifyPasswordResetAsync(string jwtToken, string token, string newPassword, string oldPassword)
        {
            Guard.Against.NullOrEmpty(jwtToken, nameof(jwtToken));
            Guard.Against.NullOrEmpty(token, nameof(token));
            Guard.Against.NullOrEmpty(newPassword, nameof(newPassword));

            var response = new RefrashTokenResponse { Message = "Password was reset successfully." };
            var claimsPrincipal = _jwtTokenService.GetPrincipalFromExpiredToken(jwtToken);

            if (claimsPrincipal?.Identity?.Name is null)
            {
                response.Message = "JWT Bearer is not valid during password reset.";
                return response;
            }

            var identityUser = await _userManager.FindByNameAsync(claimsPrincipal.Identity.Name);
            if (identityUser == null)
            {
                response.Message = "Invalid credentials or token.";
                return response;
            }

            var passwordCheck = await _userManager.CheckPasswordAsync(identityUser, oldPassword);
            if (!passwordCheck)
            {
                response.Message = "Old password is incorrect.";
                return response;
            }

            var result = await _userManager.ResetPasswordAsync(identityUser, token, newPassword);
            if (result.Succeeded)
            {
                response.IsStatus = true;
            }
            else
            {
                var errors = new StringBuilder();
                result.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                response.Message = errors.ToString();
            }

            return response;
        }

        public async Task<RefrashTokenResponse> RequestPasswordResetAsync(string jwtToken)
        {
            Guard.Against.NullOrEmpty(jwtToken, nameof(jwtToken));

            var response = new RefrashTokenResponse();
            var claimsPrincipal = _jwtTokenService.GetPrincipalFromExpiredToken(jwtToken);

            if (claimsPrincipal?.Identity?.Name is null)
            {
                response.Message = "JWT Bearer is not valid during password request.";
                return response;
            }

            var identityUser = await _userManager.FindByNameAsync(claimsPrincipal.Identity.Name);
            if (identityUser == null)
            {
                response.Message = "Invalid user.";
                return response;
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(identityUser);
            await SendEmailTaskAsync(identityUser, token, EmailType.PasswordReset);
            response.IsStatus = true;
            response.Message = $"A password reset request has been sent to user - {claimsPrincipal.Identity.Name}.";

            return response;
        }

        #endregion

        #region Account Lockout APIs

        public async Task<RefrashTokenResponse> LockAccountAsync(string userName)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));

            int adminLockoutDuration = _config.GetValue<int>("SystemDefaults:AdminLocksAccountLifeSpan", 7);
            var response = new RefrashTokenResponse();
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid credentials supplied.";
                return response;
            }

            var result = await _userManager.SetLockoutEndDateAsync(identityUser, DateTimeOffset.UtcNow.AddDays(adminLockoutDuration));
            if (result.Succeeded)
            {
                response.IsStatus = true;
                response.Message = $"User {userName}'s account has been locked.";
                await SendEmailTaskAsync(identityUser, string.Empty, EmailType.AccountLocked);
            }
            else
            {
                var errors = new StringBuilder();
                result.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                response.Message = errors.ToString();
            }

            return response;
        }

        public async Task<RefrashTokenResponse> RequestUnlockAsync(string userName)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));

            var response = new RefrashTokenResponse();
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid user account.";
                return response;
            }

            var unlockToken = await _userManager.GenerateUserTokenAsync(identityUser, TokenOptions.DefaultProvider, "Default");
            await SendEmailTaskAsync(identityUser, unlockToken, EmailType.UnlocKAccountRequested);
            response.IsStatus = true;
            response.Message = $"An unlock email request has been sent to user - {userName}.";

            return response;
        }

        public async Task<RefrashTokenResponse> UnlockAccountVerifiedByEmailAsync(string userName, string token)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));
            Guard.Against.NullOrEmpty(token, nameof(token));

            var response = new RefrashTokenResponse();
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid credentials supplied.";
                return response;
            }

            var isTokenValid = await _userManager.VerifyUserTokenAsync(identityUser, TokenOptions.DefaultProvider, "Default", token);
            if (!isTokenValid)
            {
                response.Message = "Invalid or expired token.";
                return response;
            }

            var result = await _userManager.SetLockoutEndDateAsync(identityUser, DateTimeOffset.UtcNow);
            if (result.Succeeded)
            {
                response.IsStatus = true;
                response.Message = $"User {userName}'s account has been unlocked.";
            }
            else
            {
                var errors = new StringBuilder();
                result.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                response.Message = errors.ToString();
            }

            return response;
        }

        public async Task<RefrashTokenResponse> UnlockAccountVerifiedByAdminAsync(string userName)
        {
            Guard.Against.NullOrEmpty(userName, nameof(userName));

            var response = new RefrashTokenResponse();
            var identityUser = await _userManager.FindByNameAsync(userName);

            if (identityUser == null)
            {
                response.Message = "Invalid credentials supplied.";
                return response;
            }

            var result = await _userManager.SetLockoutEndDateAsync(identityUser, DateTimeOffset.UtcNow);
            if (result.Succeeded)
            {
                response.IsStatus = true;
                response.Message = $"User {userName}'s account has been unlocked.";
                await SendEmailTaskAsync(identityUser, string.Empty, EmailType.AdminUnlockAccount);
            }
            else
            {
                var errors = new StringBuilder();
                result.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                response.Message = errors.ToString();
            }

            return response;
        }

        #endregion

        #region Helper Methods

        private async Task AssignJwtTokensResponse(RefrashTokenResponse response, ExtendIdentityUser identityUser, IList<string> roles)
        {
            response.JwtToken = _jwtTokenService.GenerateJwtToken(identityUser, roles, _config.GetValue<int>("Jwt:JWT_TOKEN_EXPIRE_MINS"));
            response.JwtRefreshToken = _jwtTokenService.GenerateRefreshToken();
            response.JwtRefreshTokenExpire = DateTime.UtcNow.AddDays(_config.GetValue<int>("Jwt:REFRESH_TOKEN_EXPIRE_DAYS"));
            response.JwtTokenExpire = DateTime.UtcNow.AddMinutes(_config.GetValue<int>("Jwt:JWT_TOKEN_EXPIRE_MINS"));

            identityUser.RefreshToken = response.JwtRefreshToken;
            identityUser.RefreshTokenExpiry = response.JwtRefreshTokenExpire;
            identityUser.LastUpdated = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(identityUser);
            if (!result.Succeeded)
            {
                var errors = new StringBuilder();
                result.Errors.ToList().ForEach(err => errors.AppendLine(err.Description));
                response.Message = errors.ToString();
                response.IsStatus = false;
            }
            else
            {
                response.IsStatus = true;
                response.Message = "User logged in successfully";
                UpdateResponseTokens(response);
            }
        }

        private void CacheRevokedToken(string jwtToken, RefrashTokenResponse response, ClaimsPrincipal principal)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtTokenObject = tokenHandler.ReadJwtToken(jwtToken);
            var jti = jwtTokenObject?.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti)?.Value;

            if (jti == null)
            {
                response.IsStatus = false;
                response.Message = "Invalid JWT to revoke";
                return;
            }

            if (jwtTokenObject != null)
            {
                var expiration = jwtTokenObject.ValidTo - DateTime.UtcNow;
                _memoryCache.Set(jti, true, expiration);
                _logger.LogInformation("JWT Bearer {Jti} was revoked by user {UserName}. Expiration: {Expiration}", jti, principal.Identity?.Name, expiration);
            }
        }

        private async Task<IList<string>> VerifyUserRolesAsync(ExtendIdentityUser identityUser)
        {
            var roles = await _userManager.GetRolesAsync(identityUser); // retrieve role(s) to append to Claims in JWT bearer token
            Guard.Against.Null(roles.Any() ? (bool?)true : null, null, "No roles associated with user - contact Administration.");
            return roles;
        }

        private void UpdateResponseTokens(RefrashTokenResponse clientResponse)
        {
            GenerateCookieOptions(clientResponse.JwtTokenExpire, clientResponse.JwtRefreshTokenExpire, out var cookieOptionsJWT, out var cookieOptionsRefreshJWT);
            _httpContextAccessor.HttpContext?.Response.Cookies.Append("jwtToken", clientResponse.JwtToken, cookieOptionsJWT);
            _httpContextAccessor.HttpContext?.Response.Cookies.Append("jwtRefreshToken", clientResponse.JwtRefreshToken, cookieOptionsRefreshJWT);
        }

        private static void GenerateCookieOptions(DateTime jwtTokenExpire, DateTime? jwtRefreshTokenExpire, out CookieOptions cookieOptionsJWT, out CookieOptions cookieOptionsRefreshJWT)
        {
            cookieOptionsJWT = new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = jwtTokenExpire
            };
            cookieOptionsRefreshJWT = new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = jwtRefreshTokenExpire
            };
        }

        private async Task<bool> IsUsernameOrEmailTakenAsync(string username, string email)
        {
            var userByUsername = await _userManager.FindByNameAsync(username);
            var userByEmail = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email);
            return userByUsername != null || userByEmail != null;
        }

        private async Task SendEmailTaskAsync(ExtendIdentityUser identityUser, string verificationCode, EmailType emailType)
        {
            string token = Uri.EscapeDataString(verificationCode);
            string domain = $"{_httpContextAccessor.HttpContext?.Request.Scheme}://{_httpContextAccessor.HttpContext?.Request.Host}";

            (string Subject, string Message) emailDetails = emailType switch
            {
                EmailType.ConfirmationEmail => (
                    "Confirmation Email",
                    string.Format(ApplicationText.UnlockAccountTemplate, identityUser.FullName, $"{domain}{_config["EnvironmentConfirmApiUrl"]}{identityUser.UserName}&token={token}")
                ),
                EmailType.PasswordReset => (
                    "Password Reset Request",
                    string.Format(ApplicationText.ResetPasswordTemplate, identityUser.FullName, token)
                ),
                EmailType.UnlocKAccountRequested => (
                    "Request To Unlock Your Account",
                    string.Format(ApplicationText.UnlockAccountTemplate, identityUser.FullName, $"{domain}{_config["EnvironmentUnlockVerifyApiUrl"]}{identityUser.UserName}&token={token}")
                ),
                EmailType.DetailsUpdated => (
                    "User Details Updated",
                    string.Format(ApplicationText.UserDetailsUpdatedTemplate, identityUser.FullName)
                ),
                EmailType.AccountLocked => (
                    "Account Locked",
                    string.Format(ApplicationText.LockoutTemplate, identityUser.FullName)
                ),
                EmailType.AdminUnlockAccount => (
                    "Account Unlocked",
                    string.Format(ApplicationText.AdminUnlockedTemplate, identityUser.FullName)
                ),
                _ => (string.Empty, string.Empty)
            };

            await _emailSender.SendEmailAsync(identityUser.Email!, emailDetails.Subject, emailDetails.Message);
        }

        #endregion
    }
}

