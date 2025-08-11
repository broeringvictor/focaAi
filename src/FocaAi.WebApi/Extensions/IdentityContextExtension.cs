using FocaAi.Domain.IdentityContext.UseCases.Authenticate;
using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;
using FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Extensions
{
    public static class IdentityEndpoints
    {
        public static void AddIdentityContext(this IServiceCollection services)
        {
            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts.IRepository,
                FocaAi.Infrastructure.IdentityContext.UseCases.User.CreateUser.Repository>();
            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts.IService,
                FocaAi.Infrastructure.IdentityContext.UseCases.User.CreateUser.Service>();

            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.Authenticate.Contracts.IRepository,
                FocaAi.Infrastructure.IdentityContext.UseCases.Authenticate.Repository>();

            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Contracts.IRepository,
                FocaAi.Infrastructure.IdentityContext.UseCases.User.EmailVerification.Repository>();
            
            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Contracts.IRepository,
                FocaAi.Infrastructure.IdentityContext.UseCases.User.ResendVerification.Repository>();
            
            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Contracts.IService,
                FocaAi.Infrastructure.IdentityContext.UseCases.User.ResendVerification.Service>();
            
            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Contracts.IRepository,
                FocaAi.Infrastructure.IdentityContext.UseCases.User.SendResetPasswordCode.Repository>();
            
            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Contracts.IService,
                FocaAi.Infrastructure.IdentityContext.UseCases.User.SendResetPasswordCode.Service>();

            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.Contracts.IRepository,
                FocaAi.Infrastructure.IdentityContext.UseCases.User.SetNewPassword.Repository>();

            services.AddSingleton(FocaAi.Domain.StringConfiguration.Email);

            services.AddSingleton(FocaAi.Domain.StringConfiguration.Secrets);

        }

        public static IEndpointRouteBuilder MapIdentityApiV1(this IEndpointRouteBuilder routes)
        {
            var api = routes.MapGroup("api/v1/identity")
                            .WithTags("Identity")
                            .WithOpenApi();

            api.MapPost("/create", CreateUser)
               .WithName("CreateUser")
               .WithSummary("Cria um novo usuário")
               .WithDescription("Cria um novo usuário no sistema e envia um e-mail com o código de ativação.")
               .Produces<Domain.IdentityContext.UseCases.User.CreateUser.Response>(StatusCodes.Status201Created)
               .ProducesProblem(StatusCodes.Status400BadRequest)
               .ProducesProblem(StatusCodes.Status500InternalServerError);

            api.MapPost("/authenticate", Authenticate)
               .WithName("Authenticate")
               .WithSummary("Autentica um usuário")
               .WithDescription("Autentica um usuário e retorna um token JWT.")
               .Produces<Domain.IdentityContext.UseCases.Authenticate.Response>(StatusCodes.Status200OK)
               .ProducesProblem(StatusCodes.Status400BadRequest)
               .ProducesProblem(StatusCodes.Status404NotFound)
               .ProducesProblem(StatusCodes.Status500InternalServerError);
            
            api.MapPost("/email-verification", EmailVerification)
                .WithName("EmailVerification")
                .WithSummary("Verifica o email do usuário")
                .WithDescription("Verifica o código de ativação enviado por email.")
                .Produces<Domain.IdentityContext.UseCases.User.EmailVerification.Response>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);
            
            api.MapPost("/resend-verification", ResendVerification)
                .WithName("ResendVerification")
                .WithSummary("Reenvia o código de verificação para o email do usuário")
                .WithDescription("Reenvia o código de ativação para o email informado, caso permitido.")
                .Produces<Domain.IdentityContext.UseCases.User.ResendVerification.Response>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status429TooManyRequests)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            api.MapPost("/send-reset-password-code", SendResetPasswordCode)
                .WithName("SendResetPasswordCode")
                .WithSummary("Envia o código de redefinição de senha para o email do usuário")
                .WithDescription("Envia um código para o email informado para permitir a redefinição de senha.")
                .Produces<Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Response>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            api.MapPost("/set-new-password", SetNewPassword)
                .WithName("SetNewPassword")
                .WithSummary("Define uma nova senha para o usuário")
                .WithDescription("Define uma nova senha para o usuário usando o código de verificação.")
                .Produces<Domain.IdentityContext.UseCases.User.SetNewPassword.Response>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);
                
            return routes;
        }

        private static async Task<Results<Created<Domain.IdentityContext.UseCases.User.CreateUser.Response>, ProblemHttpResult>>
            CreateUser(
                [FromBody] CreateUserDto createUserDto,
                [FromServices] IMediator mediator)
        {
            var request = new Domain.IdentityContext.UseCases.User.CreateUser.Request(createUserDto);
            var result = await mediator.Send(request);

            return result.IsSuccess && result.Data != null
                ? TypedResults.Created($"/api/v1/identity/users/{result.Data.Id}", result)
                : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        }

        private static async Task<Results<Ok<Domain.IdentityContext.UseCases.Authenticate.Response>, ProblemHttpResult>>
            Authenticate(
                [FromBody] AuthenticateDto authenticateDto,
                [FromServices] IMediator mediator)
        {
            var request = new Domain.IdentityContext.UseCases.Authenticate.Request(authenticateDto);
            var result = await mediator.Send(request);

            if (!result.IsSuccess)
                return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

            if (result.Data is null)
                return TypedResults.Problem(statusCode: 500, detail: "Authentication data is null.");

            result.Data = result.Data with { Token = JwtExtension.Generate(result.Data) };
            return TypedResults.Ok(result);
        }
        
        
        private static async Task<Results<Ok<Domain.IdentityContext.UseCases.User.EmailVerification.Response>, ProblemHttpResult>>
            EmailVerification(
                [FromBody] EmailVerificationDto emailVerificationDto,
                [FromServices] IMediator mediator)
        {
            var request = new Domain.IdentityContext.UseCases.User.EmailVerification.Request(emailVerificationDto);
            var result = await mediator.Send(request);

            if (!result.IsSuccess)
                return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
            return TypedResults.Ok(result);
        }
        
        private static async Task<Results<Ok<Domain.IdentityContext.UseCases.User.ResendVerification.Response>, ProblemHttpResult>>
            ResendVerification(
                [FromBody] Domain.IdentityContext.UseCases.User.ResendVerification.ResendVerificationDto resendVerificationDto,
                [FromServices] IMediator mediator)
        {
            var request = new Domain.IdentityContext.UseCases.User.ResendVerification.Request(resendVerificationDto);
            var result = await mediator.Send(request);

            if (!result.IsSuccess)
                return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

            return TypedResults.Ok(result);
        }

        private static async Task<Results<Ok<Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Response>, ProblemHttpResult>>
            SendResetPasswordCode(
                [FromBody] Domain.IdentityContext.UseCases.User.SendResetPasswordCode.SendResetPasswordCodeDto sendResetPasswordCodeDto,
                [FromServices] IMediator mediator)
        {
            var request = new Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Request(sendResetPasswordCodeDto);
            var result = await mediator.Send(request);

            if (!result.IsSuccess)
                return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

            return TypedResults.Ok(result);
        }

        private static async Task<Results<Ok<Domain.IdentityContext.UseCases.User.SetNewPassword.Response>, ProblemHttpResult>>
            SetNewPassword(
                [FromBody] Domain.IdentityContext.UseCases.User.SetNewPassword.SetNewPasswordDto setSetNewPasswordDto,
                [FromServices] IMediator mediator)
        {
            var request = new Domain.IdentityContext.UseCases.User.SetNewPassword.Request(setSetNewPasswordDto);
            var result = await mediator.Send(request);

            if (!result.IsSuccess)
                return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

            return TypedResults.Ok(result);
        }
        
    }
}