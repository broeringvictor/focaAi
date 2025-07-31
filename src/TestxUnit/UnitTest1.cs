using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;
using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts;
using Moq;

namespace TestxUnit;

public class EmailServiceTests
{
    private readonly Mock<IRepository> _repositoryMock;
    private readonly Mock<IService> _serviceMock;
    private readonly Handler _handler;

    public EmailServiceTests()
    {
        _repositoryMock = new Mock<IRepository>();
        _serviceMock = new Mock<IService>();
        _handler = new Handler(_repositoryMock.Object, _serviceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateUserAndSendVerificationEmail_WhenValidRequest()
    {
        // Arrange
        var request = new Request(new CreateUserDto
        {
            FullName = "Victor Broering",
            Email = "victorbroerings@gmail.com",
            Password = "ValidPassword123"
        });

        _repositoryMock
            .Setup(x => x.AnyAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(x => x.SaveAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _serviceMock
            .Setup(x => x.SendVerificationEmailAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal("Conta criada", result.Message);
        Assert.NotNull(result.Data);
        Assert.Equal("Victor Broering", result.Data.FullName);
        Assert.Equal("victorbroerings@gmail.com", result.Data.Email);

        // Verify user was saved
        _repositoryMock.Verify(x => x.SaveAsync(
            It.Is<User>(u => u.FullName == "Victor Broering" && u.Email.Address == "victorbroerings@gmail.com"), 
            It.IsAny<CancellationToken>()), Times.Once);

        // Verify verification email was sent
        _serviceMock.Verify(x => x.SendVerificationEmailAsync(
            It.Is<User>(u => u.FullName == "Victor Broering"), 
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldNotSendEmail_WhenUserAlreadyExists()
    {
        // Arrange
        var request = new Request(new CreateUserDto
        {
            FullName = "Victor Broering",
            Email = "existing@test.com",
            Password = "ValidPassword123"
        });

        _repositoryMock
            .Setup(x => x.AnyAsync("existing@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsSuccess);
        Assert.Equal("Este E-mail já está em uso", result.Message);
        Assert.Equal(400, result.StatusCode);

        // Verify no user was saved
        _repositoryMock.Verify(x => x.SaveAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);

        // Verify no email was sent
        _serviceMock.Verify(x => x.SendVerificationEmailAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldCreateUser_EvenWhenEmailServiceFails()
    {
        // Arrange
        var request = new Request(new CreateUserDto
        {
            FullName = "Victor Broering",
            Email = "victorbroerings@gmail.com",
            Password = "ValidPassword123"
        });

        _repositoryMock
            .Setup(x => x.AnyAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(x => x.SaveAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _serviceMock
            .Setup(x => x.SendVerificationEmailAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Email service failed"));

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal("Conta criada", result.Message);

        // Verify user was still saved despite email failure
        _repositoryMock.Verify(x => x.SaveAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);

        // Verify email sending was attempted
        _serviceMock.Verify(x => x.SendVerificationEmailAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}