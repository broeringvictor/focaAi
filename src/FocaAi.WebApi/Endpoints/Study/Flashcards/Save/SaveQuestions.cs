using FocaAi.Application.StudyContext.FlashCard.Save.SaveQuestions;
using FocaAi.WebApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Save;

public static partial class StudyEndpoints
{
    internal static void MapSaveQuestionsEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        // Only RESTful nested resource variant retained
        flashcardsGroup.MapPut("/{id:guid}/questions", SaveQuestionsForFlashcardEndpoint)
            .WithName("SaveFlashcardQuestions")
            .WithSummary("Upsert flashcard questions")
            .WithDescription("Substitui ou atualiza o conjunto de questões associadas ao Flashcard indicado.")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status412PreconditionFailed)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>> SaveQuestionsForFlashcardEndpoint(
        [FromRoute] Guid id,
        [FromBody] SaveQuestionsDto dto,
        [FromServices] IMediator mediator,
        HttpContext httpContext)
    {
        Guid? userId = httpContext.User.GetuserId();
        if (userId is null)
            return TypedResults.Problem(statusCode: 401, detail: "userId não encontrado no token");

        if (dto.FlashCardId != Guid.Empty && dto.FlashCardId != id)
            return TypedResults.Problem(statusCode: 400, detail: "FlashCardId do corpo difere do id da rota.");

        dto.FlashCardId = id; // garante consistência

        var request = new Command(dto, userId);
        var result = await mediator.Send(request);
        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

        return TypedResults.Ok(result);
    }
}