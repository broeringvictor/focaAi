using System.Security.Claims;
using FocaAi.Application.StudyContext.Deck.StudyFlashcard;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Flashcard;

public static partial class StudyEndpoints
{
    internal static void MapStudyFlashcardEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapGet("/{id:guid}/study", HandleStudyFlashcard)
            .WithName("StudyFlashcard")
            .WithSummary("Estudar Flashcard")
            .WithDescription("Retorna uma questão do flashcard para estudo com instrução de recuperação do flashcard completo.")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>> HandleStudyFlashcard(
        [FromRoute] Guid id,
        [FromServices] IMediator mediator,
        HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "userId não encontrado no token");

        var request = new Request(userId, id);
        var resp = await mediator.Send(request);
        if (!resp.IsSuccess)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
}

