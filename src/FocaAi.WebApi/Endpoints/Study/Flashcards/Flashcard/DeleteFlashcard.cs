using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using DeleteFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.DeleteFlashCard;
using Request = FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.DeleteFlashCard.Request;
using Response = FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.DeleteFlashCard.Response;


namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Flashcard;

public static partial class StudyEndpoints
{
    internal static void MapDeleteFlashcardEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapDelete("/{id:guid}", DeleteFlashcardEndpoint)
            .WithName("DeleteFlashcard")
            .WithSummary("Deleta um FlashCard")
            .WithDescription("Remove definitivamente o FlashCard do usuário")
            .WithTags("Study.FlashCards")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>>
        DeleteFlashcardEndpoint(
            [FromRoute] Guid id,
            [FromServices] IMediator mediator)
    {
        var request = new Request(id);
        var result = await mediator.Send(request);
        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        return TypedResults.Ok(result);
    }
}