


using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DeckFlow.WebApi.Endpoints;

public static class UserConfigEndpoints
{
    // Método para registrar a Injeção de Dependência
    // Por conta da minha arquitetura, o caminho deve ser completo.
    public static void AddUserConfigContext(this IServiceCollection services)
    {
        // create
        services.AddTransient<Domain.UseCases.UserConfig.Create.Contracts.IRepository, Infrastructure.Context.UserConfig.Create.Repository>();
        
        // get latest-by-provider
        services.AddTransient<Domain.UseCases.UserConfig.Get.Contracts.IRepository, Infrastructure.Context.UserConfig.Get.Repository>();
    }

    // Método para mapear as rotas da API
    public static IEndpointRouteBuilder MapUserConfigApiV1(this IEndpointRouteBuilder routes)
    {
        var api = routes.MapGroup("api/v1/user-config")
                        .WithTags("User Configuration")
                        .WithOpenApi();


        api.MapPost("api-key/create", CreateUserApiKey)
           .WithName("CreateUserApiKey")
           .WithSummary("Cria uma nova configuração de chave de API")
           .WithDescription("Salva a chave de API e o provedor de IA para o usuário.")
           .Produces<Domain.UseCases.UserConfig.Create.ResponseData>(StatusCodes.Status201Created) 
           .ProducesProblem(StatusCodes.Status400BadRequest)     
           .ProducesProblem(StatusCodes.Status500InternalServerError);
        
        api.MapGet("/api-key/get/latest", GetLatestKeysByProvider)
            .WithName("GetLatestKeysByProvider")
            .WithSummary("Lista a chave de API mais recente de cada provedor")
            .WithDescription("Retorna uma lista contendo a chave de API mais recentemente atualizada para cada provedor distinto.")
            .Produces<List<Domain.UseCases.UserConfig.Get.ResponseData>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return routes;
    }

    private static async Task<Results<Created<Domain.UseCases.UserConfig.Create.ResponseData>, ProblemHttpResult>>
        CreateUserApiKey(
            [FromBody] Domain.UseCases.UserConfig.Create.CreateUserConfigDto createUserConfigDto, // 1. Recebe o DTO validado automaticamente
            [FromServices] IMediator mediator) // 2. Injeta o Mediator
    {
   
        var request = new Domain.UseCases.UserConfig.Create.Request(createUserConfigDto);

    
        var result = await mediator.Send(request);

        return result.IsSuccess && result.Data != null
            ? TypedResults.Created($"/api/v1/user-config/api-key/{result.Data.Id}", result.Data)
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }
    
    private static async Task<Results<Ok<List<Domain.UseCases.UserConfig.Get.ResponseData>>, ProblemHttpResult>>
        GetLatestKeysByProvider([FromServices] IMediator mediator)
    {
        // O request para 'Get' não precisa de parâmetros
        var request = new Domain.UseCases.UserConfig.Get.Request();
        var result = await mediator.Send(request);

 
        return result.IsSuccess && result.Data != null
            ? TypedResults.Ok(result.Data)
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }
}