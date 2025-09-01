using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Request = FocaAi.Application.StudyContext.Questions.VectorSearch.Request;
using Response = FocaAi.Application.StudyContext.Questions.VectorSearch.Response;

using VectorSearchDto = FocaAi.Application.StudyContext.Questions.VectorSearch.VectorSearchDto;

namespace FocaAi.WebApi.Endpoints.Study.Questions;

public static partial class StudyQuestionsEndpoints
{
    internal static void MapVectorSearchQuestionsEndpoint(RouteGroupBuilder questionsGroup)
    {
        questionsGroup.MapPost("/vector-search", VectorSearchEndpoint)
            .WithName("VectorSearchQuestions")
            .WithSummary("Busca questões semelhantes por embedding")
            .WithDescription("Retorna as top K questões mais similares a um vetor de consulta")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>> VectorSearchEndpoint(
        [FromBody] VectorSearchDto dto,
        [FromServices] IMediator mediator)
    {
        var request = new Request(dto);
        var result = await mediator.Send(request);
        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        return TypedResults.Ok(result);
    }
}