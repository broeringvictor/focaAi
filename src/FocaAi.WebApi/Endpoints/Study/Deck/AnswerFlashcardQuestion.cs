using System.Security.Claims;
using FocaAi.Application.StudyContext.Deck.AnswerFlashcardQuestion;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Response = FocaAi.Application.StudyContext.Deck.AnswerFlashcardQuestion.Response;

namespace FocaAi.WebApi.Endpoints.Study.Deck;

public static partial class StudyEndpoints
{
    internal static void MapAnswerFlashcardQuestionEndpoint(RouteGroupBuilder deckGroup)
    {
        deckGroup.MapPost("/flashcards/{flashcardId:guid}/questions/{questionId:guid}/answer", HandleAnswer)
            .WithName("Deck.AnswerFlashcardQuestion")
            .WithSummary("Responder questão de flashcard (Deck)")
            .WithDescription("Responde a questão (AnswerIndex 0-3) com QualityLevel opcional (0=Hard,1=Good,2=Easy se acertar). Atualiza flashcard e questão.")
            .Produces<Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private sealed record AnswerBody(int AnswerIndex, int? QualityLevel);

    private static async Task<Results<Ok<Response>, ProblemHttpResult>> HandleAnswer(
        [FromRoute] Guid flashcardId,
        [FromRoute] Guid questionId,
        [FromBody] AnswerBody body,
        [FromServices] IMediator mediator,
        HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "userId não encontrado no token");

        var request = new Command(userId, flashcardId, questionId, body.AnswerIndex, body.QualityLevel);
        var resp = await mediator.Send(request);
        if (!resp.IsSuccess)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
}
