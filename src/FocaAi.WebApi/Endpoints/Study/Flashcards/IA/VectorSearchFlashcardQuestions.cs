using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using VectorSearchFlashcardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.VectorSearch;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.IA;

public static partial class StudyEndpoints
{
    internal static void MapVectorSearchFlashcardQuestionsEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapPost("/vector-search-questions", VectorSearchFlashcardQuestionsEndpoint)
            .WithName("VectorSearchFlashcardQuestions")
            .WithSummary("VectorSearchQuestions")
            .WithDescription("Retorna as Top K questões mais similares ao vetor de um FlashCard específico.")
            .Produces<VectorSearchFlashcardDomain.Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<VectorSearchFlashcardDomain.Response>, ProblemHttpResult>>
        VectorSearchFlashcardQuestionsEndpoint(
            [FromBody] VectorSearchFlashcardDomain.FlashcardVectorSearchDto dto,
            [FromServices] IMediator mediator)
    {
        var request = new VectorSearchFlashcardDomain.Request(dto);
        var response = await mediator.Send(request);

        if (response.StatusCode != 200)
            return TypedResults.Problem(statusCode: response.StatusCode, detail: response.Message);

        return TypedResults.Ok(response);
    }
}

