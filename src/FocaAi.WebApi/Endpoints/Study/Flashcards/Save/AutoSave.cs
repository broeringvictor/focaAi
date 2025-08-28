using FocaAi.WebApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
// Importante para usar o método de extensão .GetUserId()



using AutoSaveFlashcard = FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Save;

public static partial class StudyEndpoints
{
    

    internal static void MapAutoSaveEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapPut("{id:guid}/content", AutosaveFlashcardEndpoint)
            .WithName("Autosave")
            .WithSummary("Auto-save")
            .WithDescription("Atualiza o statement do FlashCard de forma idempotente; retorna ETag do conteúdo")
            .Produces<AutoSaveFlashcard.Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status412PreconditionFailed)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    public static async Task<Results<Ok<AutoSaveFlashcard.Response>, ProblemHttpResult>>
        AutosaveFlashcardEndpoint(
            [FromRoute] Guid id,
            [FromBody] AutoSaveFlashcard.AutoSaveFlashCardDto dto,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        
        var userId = httpContext.User.GetUserId();
        if (userId is null)
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");

        if (string.IsNullOrWhiteSpace(dto.Statement))
            return TypedResults.Problem(statusCode: 400, detail: "O statement não pode ser vazio.");

        var etag = httpContext.Request.Headers["If-Match"].ToString();

        var request = new AutoSaveFlashcard.Request(
            Id: id,
            Statement: dto.Statement,
            UserId: userId.Value, // Usamos .Value porque userId agora é um long?
            ETag: etag);

        var result = await mediator.Send(request);

        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

        if (!string.IsNullOrEmpty(result.ETag))
            httpContext.Response.Headers.ETag = result.ETag;

        return TypedResults.Ok(result);
    }
}