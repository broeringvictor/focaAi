using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

using Request = FocaAi.Application.StudyContext.Questions.GenerateEmbeddings.Request;
using Response = FocaAi.Application.StudyContext.Questions.GenerateEmbeddings.Response;

namespace FocaAi.WebApi.Endpoints.Study.Questions;

public static partial class StudyQuestionsEndpoints
{
    internal static void MapGenerateEmbeddingsQuestionsEndpoint(RouteGroupBuilder questionsGroup)
    {
        questionsGroup.MapPost("/generate-embeddings", GenerateEmbeddingsEndpoint)
            .WithName("GenerateEmbeddingsForQuestions")
            .WithSummary("Gera embeddings OpenAI para questões sem embedding")
            .WithDescription(
                "Processa em batch as questões sem vetor e persiste embeddings normalizados em varbinary(6144)")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status500InternalServerError);
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>>
        GenerateEmbeddingsEndpoint(
            [FromBody] Request request,
            [FromServices] IMediator mediator)
    {
        var resp = await mediator.Send(request);
        if (resp.StatusCode != 200)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
}