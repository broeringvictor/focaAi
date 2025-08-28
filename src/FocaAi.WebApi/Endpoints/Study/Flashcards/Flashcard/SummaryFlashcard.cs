using System.Security.Claims;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;



namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Flashcard;



public static partial class StudyEndpoints
{


    internal static void MapSummaryFlashcardEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapGet("/flashcards/summary", SummaryFlashcardsEndpoint)
            .WithName("SummaryFlashcards")
            .WithSummary("Summary")
            .WithDescription("Retorna contagem e última modificação por SubjectsId do usuário")
        
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
       
    }
    private static async Task<Results<Ok<Response>, ProblemHttpResult>>
        SummaryFlashcardsEndpoint(
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !long.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");

        var request = new Request(userId);
        var resp = await mediator.Send(request);
        if (!resp.IsSuccess)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
}