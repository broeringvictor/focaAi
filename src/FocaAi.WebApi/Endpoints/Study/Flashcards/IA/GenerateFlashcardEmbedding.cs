using System.Security.Claims;
using FocaAi.Application.StudyContext.FlashCard.IA.GenerateEmbeddings;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.IA;

public static partial class StudyEndpoints
{
    internal static void MapGenerateFlashcardEmbeddingEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        // Only RESTful idempotent variant retained
        flashcardsGroup.MapPut("/{id:guid}/embedding", GenerateFlashcardEmbeddingEndpoint)
            .WithName("UpsertFlashcardEmbedding")
            .WithSummary("Upsert embedding")
            .WithDescription("Calcula (ou recalcula) e persiste o embedding do Flashcard. Idempotente.")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>>
        GenerateFlashcardEmbeddingEndpoint(
            [FromRoute] Guid id,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");

        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                detail: "userId não encontrado ou inválido no token.");

        var request = new Command(userId, id);
        var response = await mediator.Send(request);

        if (response.StatusCode != 200)
            return TypedResults.Problem(
                statusCode: response.StatusCode,
                detail: response.Message);
        return TypedResults.Ok(response);
    }
}