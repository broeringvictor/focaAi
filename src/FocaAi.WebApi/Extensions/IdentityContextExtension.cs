using FocaAi.Domain.IdentityContext.UseCases.Authenticate;
using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;
using FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification;
using MediatR;
using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Extensions
{
    public static class IdentityEndpoints
    {
        public static void AddIdentityContext(this IServiceCollection services)
        {
            services.AddTransient<
                Domain.IdentityContext.UseCases.User.CreateUser.Contracts.IRepository,
                Infrastructure.IdentityContext.UseCases.User.CreateUser.Repository>();
            services.AddTransient<
                Domain.IdentityContext.UseCases.User.CreateUser.Contracts.IService,
                Infrastructure.IdentityContext.UseCases.User.CreateUser.Service>();

            services.AddTransient<
                Domain.IdentityContext.UseCases.Authenticate.Contracts.IRepository,
                Infrastructure.IdentityContext.UseCases.Authenticate.Repository>();

            services.AddTransient<
                Domain.IdentityContext.UseCases.User.EmailVerification.Contracts.IRepository,
                Infrastructure.IdentityContext.UseCases.User.EmailVerification.Repository>();
            
            services.AddTransient<
                Domain.IdentityContext.UseCases.User.ResendVerification.Contracts.IRepository,
                Infrastructure.IdentityContext.UseCases.User.ResendVerification.Repository>();
            
            services.AddTransient<
                Domain.IdentityContext.UseCases.User.ResendVerification.Contracts.IService,
                Infrastructure.IdentityContext.UseCases.User.ResendVerification.Service>();
            
            services.AddTransient<
                Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Contracts.IRepository,
                Infrastructure.IdentityContext.UseCases.User.SendResetPasswordCode.Repository>();
            
            services.AddTransient<
                Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Contracts.IService,
                Infrastructure.IdentityContext.UseCases.User.SendResetPasswordCode.Service>();

            services.AddTransient<
                Domain.IdentityContext.UseCases.User.SetNewPassword.Contracts.IRepository,
                Infrastructure.IdentityContext.UseCases.User.SetNewPassword.Repository>();

            services.AddSingleton(Domain.StringConfiguration.Email);

            services.AddSingleton(Domain.StringConfiguration.Secrets);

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
                    .WithTags("Identity.Users")
               .Produces<Domain.IdentityContext.UseCases.User.CreateUser.Response>(StatusCodes.Status201Created)
               .ProducesProblem(StatusCodes.Status400BadRequest)
               .ProducesProblem(StatusCodes.Status500InternalServerError);

                api.MapPost("/authenticate", Authenticate)
               .WithName("Authenticate")
               .WithSummary("Autentica um usuário")
               .WithDescription("Autentica um usuário e retorna um token JWT.")
                    .WithTags("Identity.Auth")
               .Produces<Domain.IdentityContext.UseCases.Authenticate.Response>()
               .ProducesProblem(StatusCodes.Status400BadRequest)
               .ProducesProblem(StatusCodes.Status404NotFound)
               .ProducesProblem(StatusCodes.Status500InternalServerError);
            
            api.MapPost("/email-verification", EmailVerification)
                .WithName("EmailVerification")
                .WithSummary("Verifica o email do usuário")
                .WithDescription("Verifica o código de ativação enviado por email.")
                .WithTags("Identity.Users")
                .Produces<Domain.IdentityContext.UseCases.User.EmailVerification.Response>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);
            
            api.MapPost("/resend-verification", ResendVerification)
                .WithName("ResendVerification")
                .WithSummary("Reenvia o código de verificação para o email do usuário")
                .WithDescription("Reenvia o código de ativação para o email informado, caso permitido.")
                .WithTags("Identity.Users")
                .Produces<Domain.IdentityContext.UseCases.User.ResendVerification.Response>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status429TooManyRequests)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            api.MapPost("/send-reset-password-code", SendResetPasswordCode)
                .WithName("SendResetPasswordCode")
                .WithSummary("Envia o código de redefinição de senha para o email do usuário")
                .WithDescription("Envia um código para o email informado para permitir a redefinição de senha.")
                .WithTags("Identity.Password")
                .Produces<Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Response>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            api.MapPost("/set-new-password", SetNewPassword)
                .WithName("SetNewPassword")
                .WithSummary("Define uma nova senha para o usuário")
                .WithDescription("Define uma nova senha para o usuário usando o código de verificação.")
                .WithTags("Identity.Password")
                .Produces<Domain.IdentityContext.UseCases.User.SetNewPassword.Response>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            api.MapGet("/check-auth", CheckAuthentication)
                .WithName("CheckAuthentication")
                .WithSummary("Verifica se o usuário está autenticado")
                .WithDescription("Verifica se o token JWT do usuário é válido e retorna 200 se autenticado.")
                .WithTags("Identity.Auth")
                .Produces(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .RequireAuthorization();

            api.MapGet("/debug-claims", (ClaimsPrincipal user) =>
                Results.Ok(user.Claims.Select(c => new { c.Type, c.Value })))
                .WithName("DebugClaims")
                .WithSummary("Lista os claims do usuário autenticado")
                .WithDescription("Endpoint de depuração que retorna todos os claims presentes no token JWT.")
                .WithTags("Identity.Debug")
                .Produces<IEnumerable<object>>()
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .RequireAuthorization();
                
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
                [FromServices] IMediator mediator,
                HttpContext httpContext)
        {
            var request = new Domain.IdentityContext.UseCases.Authenticate.Request(authenticateDto);
            var result = await mediator.Send(request);

            if (!result.IsSuccess)
                return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

            if (result.Data is null)
                return TypedResults.Problem(statusCode: 500, detail: "Authentication data is null.");

            var token = JwtExtension.Generate(result.Data);
            result.Data = result.Data with { Token = token };

            // Grava cookie (opcional) para facilitar testes sem precisar copiar o token manualmente
            httpContext.Response.Cookies.Append("Key", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = false, // em produção use true (HTTPS)
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddHours(8)
            });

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

        private static Ok CheckAuthentication()
        {
            return TypedResults.Ok();
        }
        
    }
}