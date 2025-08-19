using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Requests;
using FocaAi.Infrastructure.IdentityContext.InternalServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace TestxUnit
{
    public class AuthServiceTests
    {
        private Mock<UserManager<ExtendIdentityUser>> _userManagerMock;
        private Mock<SignInManager<ExtendIdentityUser>> _signInManagerMock;
        private Mock<RoleManager<IdentityRole<long>>> _roleManagerMock;
        private Mock<IOptions<IdentityOptions>> _identityOptionsMock;
        private IConfiguration _config;
        private Mock<IJwtTokenService> _jwtTokenServiceMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IEmailSender> _emailSenderMock;
        private Mock<IMemoryCache> _memoryCacheMock;
        private Mock<ILogger<AuthService>> _loggerMock;

        private AuthService _authService;

        // xUnit: use constructor instead of [TestInitialize]
        public AuthServiceTests()
        {
            // Load configuration from WebApi appsettings files
            var webApiDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "FocaAi.WebApi"));
            var builder = new ConfigurationBuilder()
                .AddJsonFile(Path.Combine(webApiDir, "appsettings.json"), optional: true, reloadOnChange: false)
                .AddJsonFile(Path.Combine(webApiDir, "appsettings.Development.json"), optional: true, reloadOnChange: false);
            _config = builder.Build();

            _jwtTokenServiceMock = new Mock<IJwtTokenService>();
            _jwtTokenServiceMock.Setup(j => j.GenerateJwtToken(It.IsAny<ExtendIdentityUser>(), It.IsAny<IList<string>>(), It.IsAny<int>()))
                .Returns("dummy-access-token");
            _jwtTokenServiceMock.Setup(j => j.GenerateRefreshToken())
                .Returns("dummy-refresh-token");

            _userManagerMock = new Mock<UserManager<ExtendIdentityUser>>(
                new Mock<IUserStore<ExtendIdentityUser>>().Object, null, null, null, null, null, null, null, null);
            _signInManagerMock = new Mock<SignInManager<ExtendIdentityUser>>(
                _userManagerMock.Object, new Mock<IHttpContextAccessor>().Object,
                new Mock<IUserClaimsPrincipalFactory<ExtendIdentityUser>>().Object, null, null, null, null);
            _roleManagerMock = new Mock<RoleManager<IdentityRole<long>>>(
                new Mock<IRoleStore<IdentityRole<long>>>().Object, null, null, null, null);
            _identityOptionsMock = new Mock<IOptions<IdentityOptions>>();
            _identityOptionsMock.Setup(i => i.Value).Returns(new IdentityOptions
            {
                SignIn = new SignInOptions { RequireConfirmedEmail = true },
                Lockout = new LockoutOptions { DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5) }
            });
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _emailSenderMock = new Mock<IEmailSender>();
            _memoryCacheMock = new Mock<IMemoryCache>();
            _loggerMock = new Mock<ILogger<AuthService>>();

            _authService = new AuthService(
                _loggerMock.Object, _memoryCacheMock.Object, _identityOptionsMock.Object,
                _roleManagerMock.Object, _userManagerMock.Object, _config,
                _jwtTokenServiceMock.Object, _signInManagerMock.Object, _httpContextAccessorMock.Object,
                _emailSenderMock.Object);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnSuccess_WhenCredentialsAreValid()
        {
            // Mock UpdateAsync to return IdentityResult.Success
            _userManagerMock.Setup(u => u.UpdateAsync(It.IsAny<ExtendIdentityUser>())).ReturnsAsync(IdentityResult.Success);

            // Mock the roles for the user
            var roles = new List<string> { "Admin", "User" };
            _userManagerMock.Setup(u => u.GetRolesAsync(It.IsAny<ExtendIdentityUser>())).ReturnsAsync(roles);

            // Arrange
            var loginModel = new LoginUserModel
            {
                UserName = "testuser",
                Password = "Password123!",
                IsPersistent = true
            };

            var user = new ExtendIdentityUser { UserName = "testuser" };

            _userManagerMock.Setup(u => u.FindByNameAsync(It.IsAny<string>())).ReturnsAsync(user);
            _userManagerMock.Setup(u => u.IsEmailConfirmedAsync(It.IsAny<ExtendIdentityUser>())).ReturnsAsync(true);
            _userManagerMock.Setup(u => u.IsLockedOutAsync(It.IsAny<ExtendIdentityUser>())).ReturnsAsync(false);

            _signInManagerMock.Setup(s => s.PasswordSignInAsync(It.IsAny<ExtendIdentityUser>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .ReturnsAsync(SignInResult.Success);

            // Act
            var result = await _authService.LoginAsync(loginModel);

            // Assert
            Assert.True(result.IsStatus);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnFailure_WhenUserIsNotFound()
        {
            // Arrange
            var loginModel = new LoginUserModel
            {
                UserName = "testuser",
                Password = "Password123!",
                IsPersistent = false
            };

            // Mock that the user is not found
            _userManagerMock.Setup(u => u.FindByNameAsync(It.IsAny<string>()))
                .ReturnsAsync((ExtendIdentityUser)null!);

            // Act
            var result = await _authService.LoginAsync(loginModel);

            // Assert
            Assert.False(result.IsStatus);
            Assert.Equal("Credentials are not valid", result.Message);
        }
    }

    internal class JwtTokenPair
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }
}

