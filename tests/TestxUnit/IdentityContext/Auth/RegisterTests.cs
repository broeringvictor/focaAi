using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Register;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Register.Contracts;
using FocaAi.Domain.SharedContext.UseCases.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using Handler = FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject.Handler;

namespace TestxUnit.IdentityContext.Auth;

public class RegisterTests
{
    private static Handler CreateHandler(
        Mock<IRepository> repo,
        Mock<IEmailService> email,
        bool requireConfirmedEmail)
    {
        var identityOptions = new IdentityOptions
        {
            SignIn = { RequireConfirmedEmail = requireConfirmedEmail }
        };
        return new Handler(repo.Object, email.Object, Options.Create(identityOptions));
    }

    private static CreateUserDto NewDto(string email = "new@user.com", string name = "User Test")
    {
        return new CreateUserDto
        {
            Email = email,
            FullName = name,
            Password = "P@ssw0rd!",
            ConfirmPassword = "P@ssw0rd!"
        };
    }

    [Fact]
    public async Task Handle_Returns400_WhenEmailAlreadyExists()
    {
        var repo = new Mock<IRepository>(MockBehavior.Strict);
        var emailSvc = new Mock<IEmailService>(MockBehavior.Strict);
        var handler = CreateHandler(repo, emailSvc, true);
        var dto = NewDto("exists@test.com");

        repo.Setup(r => r.ExistsByEmailAsync(dto.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.False(resp.IsSuccess);
        Assert.Equal(400, resp.StatusCode);
        Assert.Contains("já está em uso", resp.Message, StringComparison.OrdinalIgnoreCase);

        repo.Verify(
            r => r.CreateUserAsync(It.IsAny<ExtendIdentityUser>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        repo.VerifyAll();
        emailSvc.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Handle_Returns500_WhenCreateUserFails()
    {
        var repo = new Mock<IRepository>(MockBehavior.Strict);
        var emailSvc = new Mock<IEmailService>(MockBehavior.Strict);
        var handler = CreateHandler(repo, emailSvc, false);
        var dto = NewDto();

        repo.Setup(r => r.ExistsByEmailAsync(dto.Email, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        repo.Setup(r => r.CreateUserAsync(It.IsAny<ExtendIdentityUser>(), dto.Password, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.False(resp.IsSuccess);
        Assert.Equal(500, resp.StatusCode);
        Assert.Contains("falha ao criar", resp.Message, StringComparison.OrdinalIgnoreCase);

        repo.VerifyAll();
        emailSvc.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Handle_Succeeds_NoEmail_WhenConfirmNotRequired()
    {
        var repo = new Mock<IRepository>(MockBehavior.Strict);
        var emailSvc = new Mock<IEmailService>(MockBehavior.Strict);
        var handler = CreateHandler(repo, emailSvc, false);
        var dto = NewDto();

        repo.Setup(r => r.ExistsByEmailAsync(dto.Email, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        repo.Setup(r => r.CreateUserAsync(It.IsAny<ExtendIdentityUser>(), dto.Password, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        repo.Setup(r => r.AddToRoleAsync(It.IsAny<ExtendIdentityUser>(), "User", It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.True(resp.IsSuccess);
        Assert.Equal(201, resp.StatusCode);
        Assert.Contains("registrado com sucesso", resp.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("e-mail de confirmação", resp.Message, StringComparison.OrdinalIgnoreCase);

        repo.Verify(r => r.GenerateEmailConfirmationTokenAsync(It.IsAny<ExtendIdentityUser>()), Times.Never);
        emailSvc.VerifyNoOtherCalls();
        repo.VerifyAll();
    }

    [Fact]
    public async Task Handle_Succeeds_SendsEmail_WhenConfirmRequired()
    {
        var repo = new Mock<IRepository>(MockBehavior.Strict);
        var emailSvc = new Mock<IEmailService>(MockBehavior.Strict);
        var handler = CreateHandler(repo, emailSvc, true);
        var dto = NewDto();

        repo.Setup(r => r.ExistsByEmailAsync(dto.Email, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        repo.Setup(r => r.CreateUserAsync(It.IsAny<ExtendIdentityUser>(), dto.Password, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        repo.Setup(r => r.AddToRoleAsync(It.IsAny<ExtendIdentityUser>(), "User", It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        repo.Setup(r => r.GenerateEmailConfirmationTokenAsync(It.IsAny<ExtendIdentityUser>()))
            .ReturnsAsync("token-123");

        emailSvc
            .Setup(s => s.SendTransactionalEmailAsync(It.Is<EmailRequest>(er =>
                er.EmailType == EmailType.ConfirmationEmail)))
            .Returns(Task.CompletedTask);

        var resp = await handler.Handle(new Request(dto), CancellationToken.None);

        Assert.True(resp.IsSuccess);
        Assert.Equal(201, resp.StatusCode);
        Assert.Contains("registrado com sucesso", resp.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("e-mail de confirmação", resp.Message, StringComparison.OrdinalIgnoreCase);

        repo.VerifyAll();
        emailSvc.VerifyAll();
    }
}