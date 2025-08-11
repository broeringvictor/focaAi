using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

namespace TestxUnit;

public class IdentityContextEndpointsTests
{
    [Fact]
    public async Task CreateUser_ReturnsCreated_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.CreateUserDto
        {
            FullName = "Teste da Silva",
            Email = "victorbroeringsilva@gmail.com",
            Password = "I8sgbf8f!@#"
        };
        var responseData = new FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.ResponseData(
            "1", "Teste da Silva", "victorbroeringsilva@gmail.com");
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Response(
            "Conta criada",
            responseData
        );
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeCreateUser(dto, mediator.Object);
        Assert.IsType<Created<FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Response>>(result.Result);
    }

    [Fact]
    public async Task CreateUser_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.CreateUserDto
        {
            FullName = "Teste da Silva",
            Email = "emailinvalido",
            Password = "i8sgbf8f"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Response(
            "Erro",
            400
        );
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeCreateUser(dto, mediator.Object);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task Authenticate_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.Authenticate.AuthenticateDto
        {
            Password = "senhaValida123",
            Email = "user@email.com"
        };
    // Configura chave para JWT no teste
    FocaAi.Domain.StringConfiguration.Secrets.JwtPrivateKey = "super-secret-key-for-tests-1234567890";
        var responseData = new FocaAi.Domain.IdentityContext.UseCases.Authenticate.ResponseData(
            "1", "name", "token", new string[] { }, "user@email.com");
        var response = new FocaAi.Domain.IdentityContext.UseCases.Authenticate.Response("", responseData);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.Authenticate.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);
        var httpContext = new DefaultHttpContext();

        var result = await InvokeAuthenticate(dto, mediator.Object, httpContext);
        Assert.IsType<Ok<FocaAi.Domain.IdentityContext.UseCases.Authenticate.Response>>(result.Result);
    }

    [Fact]
    public async Task Authenticate_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.Authenticate.AuthenticateDto
        {
            Password = "senhaInvalida",
            Email = "emailinvalido"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.Authenticate.Response("Erro", 400);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.Authenticate.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);
        var httpContext = new DefaultHttpContext();

        var result = await InvokeAuthenticate(dto, mediator.Object, httpContext);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task EmailVerification_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.EmailVerificationDto
        {
            VerificationCode = "123456",
            Email = "user@email.com"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Response("OK", 200);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeEmailVerification(dto, mediator.Object);
        Assert.IsType<Ok<FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Response>>(result.Result);
    }

    [Fact]
    public async Task EmailVerification_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.EmailVerificationDto
        {
            VerificationCode = "000000",
            Email = "emailinvalido"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Response("Erro", 400);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeEmailVerification(dto, mediator.Object);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task ResendVerification_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.ResendVerificationDto
        {
            Email = "user@email.com"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Response("OK", 200);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeResendVerification(dto, mediator.Object);
        Assert.IsType<Ok<FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Response>>(result.Result);
    }

    [Fact]
    public async Task ResendVerification_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.ResendVerificationDto
        {
            Email = "emailinvalido"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Response("Erro", 400);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeResendVerification(dto, mediator.Object);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task SendResetPasswordCode_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.SendResetPasswordCodeDto
        {
            Email = "user@email.com"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Response("OK", 200);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeSendResetPasswordCode(dto, mediator.Object);
        Assert.IsType<Ok<FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Response>>(result.Result);
    }

    [Fact]
    public async Task SendResetPasswordCode_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.SendResetPasswordCodeDto
        {
            Email = "emailinvalido"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Response("Erro", 400);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeSendResetPasswordCode(dto, mediator.Object);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task SetNewPassword_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.SetNewPasswordDto
        {
            VerificationCode = "123456",
            Email = "user@email.com",
            Password = "novaSenha123"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.Response("OK", 200);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeSetNewPassword(dto, mediator.Object);
        Assert.IsType<Ok<FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.Response>>(result.Result);
    }

    [Fact]
    public async Task SetNewPassword_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var dto = new FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.SetNewPasswordDto
        {
            VerificationCode = "000000",
            Email = "emailinvalido",
            Password = "senhaInvalida"
        };
        var response = new FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.Response("Erro", 400);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeSetNewPassword(dto, mediator.Object);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public void CheckAuthentication_ReturnsOk()
    {
        var mi = typeof(FocaAi.WebApi.Extensions.IdentityEndpoints)
            .GetMethod("CheckAuthentication", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, null);
        Assert.IsType<Ok>(result);
    }

    // Helper methods to call the endpoints
    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Created<FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeCreateUser(FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.CreateUserDto dto, IMediator mediator)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.IdentityEndpoints)
            .GetMethod("CreateUser", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { dto, mediator });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Created<FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result;
    }

    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.Authenticate.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeAuthenticate(FocaAi.Domain.IdentityContext.UseCases.Authenticate.AuthenticateDto dto, IMediator mediator, HttpContext httpContext)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.IdentityEndpoints)
            .GetMethod("Authenticate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { dto, mediator, httpContext });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.Authenticate.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result;
    }

    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeEmailVerification(FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.EmailVerificationDto dto, IMediator mediator)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.IdentityEndpoints)
            .GetMethod("EmailVerification", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { dto, mediator });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result;
    }

    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeResendVerification(FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.ResendVerificationDto dto, IMediator mediator)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.IdentityEndpoints)
            .GetMethod("ResendVerification", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { dto, mediator });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result;
    }

    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeSendResetPasswordCode(FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.SendResetPasswordCodeDto dto, IMediator mediator)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.IdentityEndpoints)
            .GetMethod("SendResetPasswordCode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { dto, mediator });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result;
    }

    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeSetNewPassword(FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.SetNewPasswordDto dto, IMediator mediator)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.IdentityEndpoints)
            .GetMethod("SetNewPassword", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { dto, mediator });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result;
    }
}

