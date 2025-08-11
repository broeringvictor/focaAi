using VectorSearch = FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;
using GenerateEmbeddinsInfrastructure = FocaAi.Infrastructure.StudyContext.UseCases.Questions.GenerateEmbeddings;
using GenerateEmbeddingsDomain = FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;

namespace FocaAi.WebApi.Extensions;

public static class StudyContextEndpoints
{
    public static void AddStudyContext(this IServiceCollection services)
    {
        services.AddTransient<
            VectorSearch.Contracts.IRepository,
            FocaAi.Infrastructure.StudyContext.UseCases.Questions.VectorSearch.Repository>();

        services
            .AddTransient<GenerateEmbeddingsDomain.Contracts.IRepository, GenerateEmbeddinsInfrastructure.Repository>();
        services.AddTransient<GenerateEmbeddingsDomain.Contracts.IService, GenerateEmbeddinsInfrastructure.Service>();

    }

    public static IEndpointRouteBuilder MapStudyApiV1(this IEndpointRouteBuilder routes)
    {
        var api = routes.MapGroup("api/v1/study")
            .WithTags("Study")
            .WithOpenApi();

        api.MapPost("/questions/vector-search", VectorSearchEndpoint)
            .WithName("VectorSearchQuestions")
            .WithSummary("Busca questões semelhantes por embedding")
            .WithDescription("Retorna as top K questões mais similares a um vetor de consulta")
            .Produces<VectorSearch.Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        
        api.MapPost("/questions/generate-embeddings", GenerateEmbeddingsEndpoint)
            .WithName("GenerateEmbeddingsForQuestions")
            .WithSummary("Gera embeddings OpenAI para questões sem embedding")
            .WithDescription(
                "Processa em batch as questões sem vetor e persiste embeddings normalizados em varbinary(6144)")
            .Produces<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response>(
                StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return routes;
    }

    private static async Task<Results<Ok<VectorSearch.Response>, ProblemHttpResult>> VectorSearchEndpoint(
        [FromBody] VectorSearch.VectorSearchDto dto,
        [FromServices] IMediator mediator)
    {
        var request = new VectorSearch.Request(dto.QuestionId, dto.TopK);
        var result = await mediator.Send(request);
        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        return TypedResults.Ok(result);
    }
    

    private static async Task<Results<Ok<GenerateEmbeddingsDomain.Response>, ProblemHttpResult>>
        GenerateEmbeddingsEndpoint(
            [FromBody] GenerateEmbeddingsDomain.Request request,
            [FromServices] IMediator mediator)
    {
        var resp = await mediator.Send(request);
        if (resp.StatusCode != 200)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);

        return TypedResults.Ok(resp);
    }



}