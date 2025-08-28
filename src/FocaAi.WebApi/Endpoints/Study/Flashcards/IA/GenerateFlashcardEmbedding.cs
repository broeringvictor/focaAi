using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.IA;

public static partial class StudyEndpoints
{
    internal static void MapGenerateFlashcardEmbeddingEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapPost("/{id:guid}/generate-embeddings", GenerateFlashcardEmbeddingEndpoint)
            .WithName("GenerateFlashcardEmbedding")
            .WithSummary("GenerateFlashcardEmbedding")
            .WithDescription("Calcula e salva o embedding vetorial para o conteúdo de um FlashCard específico.")
      
            .Produces<FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Response>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Response>, ProblemHttpResult>>
        GenerateFlashcardEmbeddingEndpoint(
            [FromRoute] Guid id,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");

        if (userIdClaim is null || !long.TryParse(userIdClaim.Value, out var userId))
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status401Unauthorized, 
                detail: "UserId não encontrado ou inválido no token.");
        }

        var request = new FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Request(userId, id);
        var response = await mediator.Send(request);

        if (response.StatusCode != 200)
        {
            return TypedResults.Problem(
                statusCode: response.StatusCode, 
                detail: response.Message);
        }
        return TypedResults.Ok(response);
    }
}

