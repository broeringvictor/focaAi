using FocaAi.Domain.IdentityContext.UseCases.Authenticate;
using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;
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
                FocaAi.Infrastructure.IdentityContext.UseCases.User.Repository>();
            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts.IService,
                FocaAi.Infrastructure.IdentityContext.UseCases.User.Service>();

            services.AddTransient<
                FocaAi.Domain.IdentityContext.UseCases.Authenticate.Contracts.IRepository,
                FocaAi.Infrastructure.IdentityContext.UseCases.Authenticate.Repository>();

            services.AddSingleton<SendGrid.ISendGridClient>(new SendGrid.SendGridClient(FocaAi.Domain.StringConfiguration.SendGrid.ApiKey));

            // Registrar as configurações que faltavam
            services.AddSingleton(FocaAi.Domain.StringConfiguration.Email);
            services.AddSingleton(FocaAi.Domain.StringConfiguration.SendGrid);
            services.AddSingleton(FocaAi.Domain.StringConfiguration.Secrets);
        }

        public static IEndpointRouteBuilder MapIdentityApiV1(this IEndpointRouteBuilder routes)
        {
            var api = routes.MapGroup("api/v1/identity")
                            .WithTags("Identity")
                            .WithOpenApi();

            api.MapPost("/users", CreateUser)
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
    }
}