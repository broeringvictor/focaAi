using System.Security.Claims;

using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using CreateFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard;
using CreateFlashCardDto = FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard.CreateFlashCardDto;
using Request = FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard.Request;
using Response = FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard.Response;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Flashcard;

public static partial class StudyEndpoints
{
    internal static void MapCreateFlashcardEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapPost("", CreateFlashcardEndpoint)
            .WithName("CreateFlashcard")
            .WithSummary("Cria um novo FlashCard em markdown")
            .WithDescription("Cria e retorna os dados básicos do FlashCard")
            .WithTags("Study.FlashCards")
            .Produces<Response>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    private static async Task<Results<Created<Response>, ProblemHttpResult>>
        CreateFlashcardEndpoint(
            [FromBody] CreateFlashCardDto input,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !long.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");

        // 2. Cria o DTO APENAS com os dados do corpo da requisição
        var dto = new CreateFlashCardDto
        {
            Statement = input.Statement,
            Title = input.Title,
            SubjectsId = input.SubjectsId
        };

        var request = new Request(userId, dto);
        var result = await mediator.Send(request);

        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

        return TypedResults.Created($"/api/v1/study/flashcards/{result.Data!.Id}", result);
    }
}