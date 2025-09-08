using System.Security.Claims;
using FocaAi.Application.StudyContext.Deck.GetNextFlashcard;
using FocaAi.Domain.StudyContext.Enums;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Flashcard;

public static partial class StudyEndpoints
{
    internal static void MapGetNextFlashcardEndpoint(RouteGroupBuilder group)
    {
        group.MapGet("/next/{subject?}", Handle)
            .WithName("Flashcards.GetNextFlashcard")
            .WithSummary("Próximo flashcard (grupo flashcards)")
            .WithDescription("Retorna o próximo flashcard devido / novo / futuro. Opcional filtrar por subject int.")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>> Handle(
        [FromRoute] int? subject,
        [FromServices] IMediator mediator,
        HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "userId não encontrado no token");

        LawSubject? lawSubject = null;
        if (subject.HasValue)
        {
            if (!Enum.IsDefined(typeof(LawSubject), subject.Value))
                return TypedResults.Problem(statusCode: 400, detail: "Subject inválido");
            lawSubject = (LawSubject)subject.Value;
        }

        var request = new Command(userId, lawSubject);
        var resp = await mediator.Send(request);
        if (!resp.IsSuccess)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
}

