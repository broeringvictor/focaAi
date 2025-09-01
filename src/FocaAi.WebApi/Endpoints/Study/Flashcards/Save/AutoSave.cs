using FocaAi.WebApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
// Importante para usar o método de extensão .GetuserId()

using AutoSaveFlashCardDto = FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.AutoSaveFlashCardDto;
using Request = FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Request;
using Response = FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Response;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Save;

public static partial class StudyEndpoints
{
    internal static void MapAutoSaveEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapPut("{id:guid}/content", AutosaveFlashcardEndpoint)
            .WithName("Autosave")
            .WithSummary("Auto-save")
            .WithDescription("Atualiza o statement do FlashCard de forma idempotente; retorna ETag do conteúdo")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status412PreconditionFailed)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }

    public static async Task<Results<Ok<Response>, ProblemHttpResult>>
        AutosaveFlashcardEndpoint(
            [FromRoute] Guid id,
            [FromBody] AutoSaveFlashCardDto dto,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        Guid? userId = httpContext.User.GetuserId();
        if (userId is null)
            return TypedResults.Problem(statusCode: 401, detail: "userId não encontrado no token");

        if (string.IsNullOrWhiteSpace(dto.Statement))
            return TypedResults.Problem(statusCode: 400, detail: "O statement não pode ser vazio.");

        var etag = httpContext.Request.Headers["If-Match"].ToString();

        var request = new Request(
            id,
            dto.Statement,
            userId, // Usamos .Value porque userId agora é um long?
            etag);

        var result = await mediator.Send(request);

        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

        if (!string.IsNullOrEmpty(result.ETag))
            httpContext.Response.Headers.ETag = result.ETag;

        return TypedResults.Ok(result);
    }
}