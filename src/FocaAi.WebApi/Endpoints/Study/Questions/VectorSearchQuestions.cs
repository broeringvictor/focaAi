using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using VectorSearchDomain = FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;

namespace FocaAi.WebApi.Endpoints.Study.Questions;

public static partial class StudyQuestionsEndpoints
{
    internal static void MapVectorSearchQuestionsEndpoint(RouteGroupBuilder questionsGroup)
    {
        questionsGroup.MapPost("/vector-search", VectorSearchEndpoint)
            .WithName("VectorSearchQuestions")
            .WithSummary("Busca questões semelhantes por embedding")
            .WithDescription("Retorna as top K questões mais similares a um vetor de consulta")
            .Produces<VectorSearchDomain.Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);
    }

    private static async Task<Results<Ok<VectorSearchDomain.Response>, ProblemHttpResult>> VectorSearchEndpoint(
        [FromBody] VectorSearchDomain.VectorSearchDto dto,
        [FromServices] IMediator mediator)
    {
        var request = new VectorSearchDomain.Request(dto);
        var result = await mediator.Send(request);
        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        return TypedResults.Ok(result);
    }
}

