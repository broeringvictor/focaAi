using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Login;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Login.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;
using Handler = FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject.Handler;

namespace TestxUnit.IdentityContext.Auth;

public class LoginTests
{
    private static Handler CreateHandler(
        Mock<IRepository> repoMock,
        Mock<IJwtTokenService> jwtMock,
        IConfiguration config)
    {
        return new Handler(repoMock.Object, jwtMock.Object, config);
    }

    private static IConfiguration CreateConfig(int accessMins = 15, int refreshDays = 7)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:JWT_TOKEN_EXPIRE_MINS"] = accessMins.ToString(),
                ["Jwt:REFRESH_TOKEN_EXPIRE_DAYS"] = refreshDays.ToString()
            })
            .Build();
    }

    private static ExtendIdentityUser NewUser(string email = "user@test.com")
    {
        return new ExtendIdentityUser
        {
            Id = 1,
            Email = email,
            UserName = email,
            EmailConfirmed = true
        };
    }

    [Fact]
    public async Task Handle_Returns400_WhenUserNotFound()
    {
        var repo = new Mock<IRepository>();
        var jwt = new Mock<IJwtTokenService>();
        var config = CreateConfig();

        repo.Setup(r => r.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync((ExtendIdentityUser?)null);

        var handler = CreateHandler(repo, jwt, config);
        var dto = new LoginDto { Email = "no@user.com", Password = "pwd" };
        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.False(resp.IsSuccess);
        Assert.Equal(400, resp.StatusCode);
        Assert.Contains("inválidos", resp.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Handle_Returns403_WhenEmailNotConfirmed()
    {
        var repo = new Mock<IRepository>();
        var jwt = new Mock<IJwtTokenService>();
        var config = CreateConfig();
        var user = NewUser();
        user.EmailConfirmed = false;

        repo.Setup(r => r.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        repo.Setup(r => r.IsEmailConfirmedAsync(user)).ReturnsAsync(false);

        var handler = CreateHandler(repo, jwt, config);
        var dto = new LoginDto { Email = user.Email!, Password = "pwd" };
        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.False(resp.IsSuccess);
        Assert.Equal(403, resp.StatusCode);
        Assert.Contains("não foi confirmado", resp.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Handle_Returns403_WhenUserLockedOut()
    {
        var repo = new Mock<IRepository>();
        var jwt = new Mock<IJwtTokenService>();
        var config = CreateConfig();
        var user = NewUser();

        repo.Setup(r => r.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        repo.Setup(r => r.IsEmailConfirmedAsync(user)).ReturnsAsync(true);
        repo.Setup(r => r.IsLockedOutAsync(user)).ReturnsAsync(true);
        repo.Setup(r => r.GetDefaultLockoutTimeSpan()).Returns(TimeSpan.FromMinutes(5));

        var handler = CreateHandler(repo, jwt, config);
        var dto = new LoginDto { Email = user.Email!, Password = "pwd" };
        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.False(resp.IsSuccess);
        Assert.Equal(403, resp.StatusCode);
        Assert.Contains("bloqueada", resp.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Handle_Returns403_WhenLoginResultLockedOut()
    {
        var repo = new Mock<IRepository>();
        var jwt = new Mock<IJwtTokenService>();
        var config = CreateConfig();
        var user = NewUser();

        repo.Setup(r => r.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        repo.Setup(r => r.IsEmailConfirmedAsync(user)).ReturnsAsync(true);
        repo.Setup(r => r.IsLockedOutAsync(user)).ReturnsAsync(false);
        repo.Setup(r => r.CheckPasswordSignInAsync(user, It.IsAny<string>(), It.IsAny<bool>()))
            .ReturnsAsync(SignInResult.LockedOut);

        var handler = CreateHandler(repo, jwt, config);
        var dto = new LoginDto { Email = user.Email!, Password = "pwd" };
        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.False(resp.IsSuccess);
        Assert.Equal(403, resp.StatusCode);
        Assert.Contains("bloqueada devido", resp.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Handle_Returns403_WhenLoginNotAllowed()
    {
        var repo = new Mock<IRepository>();
        var jwt = new Mock<IJwtTokenService>();
        var config = CreateConfig();
        var user = NewUser();

        repo.Setup(r => r.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        repo.Setup(r => r.IsEmailConfirmedAsync(user)).ReturnsAsync(true);
        repo.Setup(r => r.IsLockedOutAsync(user)).ReturnsAsync(false);
        repo.Setup(r => r.CheckPasswordSignInAsync(user, It.IsAny<string>(), It.IsAny<bool>()))
            .ReturnsAsync(SignInResult.NotAllowed);

        var handler = CreateHandler(repo, jwt, config);
        var dto = new LoginDto { Email = user.Email!, Password = "pwd" };
        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.False(resp.IsSuccess);
        Assert.Equal(403, resp.StatusCode);
        Assert.Contains("não permitido", resp.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Handle_Returns400_WhenInvalidCredentials()
    {
        var repo = new Mock<IRepository>();
        var jwt = new Mock<IJwtTokenService>();
        var config = CreateConfig();
        var user = NewUser();

        repo.Setup(r => r.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        repo.Setup(r => r.IsEmailConfirmedAsync(user)).ReturnsAsync(true);
        repo.Setup(r => r.IsLockedOutAsync(user)).ReturnsAsync(false);
        repo.Setup(r => r.CheckPasswordSignInAsync(user, It.IsAny<string>(), It.IsAny<bool>()))
            .ReturnsAsync(SignInResult.Failed);

        var handler = CreateHandler(repo, jwt, config);
        var dto = new LoginDto { Email = user.Email!, Password = "bad" };
        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.False(resp.IsSuccess);
        Assert.Equal(400, resp.StatusCode);
        Assert.Contains("inválidos", resp.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Handle_Succeeds_IssuesTokens_AndUpdatesRefreshToken()
    {
        var repo = new Mock<IRepository>(MockBehavior.Strict);
        var jwt = new Mock<IJwtTokenService>(MockBehavior.Strict);
        var config = CreateConfig(10, 2);
        var user = NewUser();

        repo.Setup(r => r.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        repo.Setup(r => r.IsEmailConfirmedAsync(user)).ReturnsAsync(true);
        repo.Setup(r => r.IsLockedOutAsync(user)).ReturnsAsync(false);
        repo.Setup(r => r.CheckPasswordSignInAsync(user, It.IsAny<string>(), It.IsAny<bool>()))
            .ReturnsAsync(SignInResult.Success);
        repo.Setup(r => r.GetRolesAsync(user)).ReturnsAsync(new List<string> { "User", "Admin" });
        repo.Setup(r => r.UpdateUserRefreshTokenAsync(user.Id.ToString(), It.IsAny<string>(), It.IsAny<DateTime>()))
            .Returns(Task.CompletedTask);

        jwt.Setup(j => j.GenerateJwtToken(user, It.IsAny<IList<string>>(), 10))
            .Returns("jwt_access");
        jwt.Setup(j => j.GenerateRefreshToken()).Returns("jwt_refresh");

        var before = DateTime.UtcNow;
        var handler = CreateHandler(repo, jwt, config);
        var dto = new LoginDto { Email = user.Email!, Password = "good" };
        var resp = await handler.Handle(new Request(dto), CancellationToken.None);
        var after = DateTime.UtcNow;

        Assert.True(resp.IsSuccess);
        Assert.Equal(201, resp.StatusCode);
        Assert.NotNull(resp.Data);
        Assert.Equal("jwt_access", resp.Data!.AccessToken);
        Assert.Equal("jwt_refresh", resp.Data.RefreshToken);
        Assert.Contains("Login realizado", resp.Message);

        // Expirations within expected windows
        Assert.InRange(resp.Data.AccessTokenExpires, before.AddMinutes(9.9), after.AddMinutes(10.1));
        Assert.InRange(resp.Data.RefreshTokenExpires, before.AddDays(1.9), after.AddDays(2.1));

        repo.Verify(r => r.UpdateUserRefreshTokenAsync(user.Id.ToString(), "jwt_refresh", It.IsAny<DateTime>()),
            Times.Once);
        repo.VerifyAll();
        jwt.VerifyAll();
    }
}