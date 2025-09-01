using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

using Request = FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetByIdFlashCard.Request;
using Response = FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetByIdFlashCard.Response;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Flashcard;

public static partial class StudyEndpoints
{
    internal static void MapGetFlashcardByIdEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapGet("/{id:guid}", GetFlashcardByIdEndpoint)
            .WithName("GetFlashcardById")
            .WithSummary("GetById")
            .WithDescription("Retorna os detalhes completos de um FlashCard pertencente ao usuário")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>>
        GetFlashcardByIdEndpoint(
            [FromRoute] Guid id,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "userId não encontrado no token");

        var request = new Request(id, userId);
        var resp = await mediator.Send(request);
        if (!resp.IsSuccess)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
}