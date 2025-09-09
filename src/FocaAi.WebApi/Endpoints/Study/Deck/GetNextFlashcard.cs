using System.Security.Claims;
using FocaAi.Application.StudyContext.Deck.GetNextFlashcard;
using FocaAi.Domain.StudyContext.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Response = FocaAi.Application.StudyContext.Deck.GetNextFlashcard.Response;

namespace FocaAi.WebApi.Endpoints.Study.Deck;

public static partial class StudyEndpoints
{
    internal static void MapGetNextFlashcardEndpoint(RouteGroupBuilder deckGroup)
    {
        deckGroup.MapGet("/next/{subject?}", async ([FromRoute] int? subject, [FromQuery] bool? includeQuestion, [FromServices] IMediator mediator, HttpContext httpContext) =>
        {
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                              ?? httpContext.User.FindFirst("sub")
                              ?? httpContext.User.FindFirst("id");
            if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
                return Results.Problem(statusCode: 401, detail: "userId não encontrado no token");

            LawSubject? lawSubject = null;
            if (subject.HasValue)
            {
                if (!Enum.IsDefined(typeof(LawSubject), subject.Value))
                    return Results.Problem(statusCode: 400, detail: "Subject inválido");
                lawSubject = (LawSubject)subject.Value;
            }

            var command = new Command(userId, lawSubject, includeQuestion == true);
            var resp = await mediator.Send(command);
            return resp.IsSuccess
                ? Results.Ok(resp)
                : Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        })
        .WithName("GetNextFlashcard")
        .WithSummary("Próximo Flashcard")
        .WithDescription("Retorna o próximo flashcard (due -> novo -> próximo agendado). Filtro opcional por assunto.")
        .Produces<Response>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .RequireAuthorization();
    }
}
