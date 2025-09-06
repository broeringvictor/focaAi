using System.Security.Claims;
using FocaAi.Application.StudyContext.FlashCard.IA.HasEmbeddings;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;


namespace FocaAi.WebApi.Endpoints.Study.Flashcards.IA;

public static partial class StudyEndpoints
{
    internal static void MapHasEmbeddingsEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        // Only current status endpoint retained
        flashcardsGroup.MapGet("/{id:guid}/embedding", GetFlashcardEmbeddingStatusEndpoint)
            .WithName("GetFlashcardEmbeddingStatus")
            .WithSummary("Verificar Embedding(bool)")
            .WithDescription("Retorna status de embedding do Flashcard")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>>
        GetFlashcardEmbeddingStatusEndpoint(
            [FromRoute] Guid id,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "userId não encontrado no token");

        var request = new Command(id, userId);
        var resp = await mediator.Send(request);
        if (!resp.IsSuccess)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
}