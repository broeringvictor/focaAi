using System.Security.Claims;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;

using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;



namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Flashcard;



public static partial class StudyEndpoints
{


    internal static void MapGetAllFlashcardEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapGet("get-all/{LawSubject:int}", GetAllFlashCardEndpoint)
            .WithName("GetAllFlashCard")
            .WithSummary("GetAll")
            .WithDescription("Busca por todas as FlashCards do usuário")
            .Produces<PaginedResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
       
    }
    private static async Task<Results<Ok<PaginedResponse>, ProblemHttpResult>>
        GetAllFlashCardEndpoint(
            [FromRoute] int? lawSubject,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !long.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");

        // Converte o LawSubject opcional (int) para o enum opcional do domínio
        LawSubject? subjectsId =
            lawSubject.HasValue
                ? (LawSubject)lawSubject.Value
                : null;


        var paginedRequest = new PaginedRequest(page ?? 1, pageSize ?? 10);

        var request = new Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.Request(subjectsId, userId, paginedRequest);
        var response = await mediator.Send(request);

        if (response.StatusCode != 200)
            return TypedResults.Problem(statusCode: response.StatusCode, detail: response.Message);

        return TypedResults.Ok(response);
    }
}