using FocaAi.Domain.StudyContext.UseCases.FlashCard.SaveQuestions;
using FocaAi.WebApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Study.Flashcards.Save;



public static partial class StudyEndpoints
{


    internal static void MapSaveQuestionsEndpoint(RouteGroupBuilder flashcardsGroup)
    {
        flashcardsGroup.MapPut("questions", SaveQuestionsFlashcardEndpoint)
            .WithName("Save Questions")
            .WithSummary("Save Questions")
            .WithDescription("Salva um lista de questions relacionadas a um FlashCard")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status412PreconditionFailed)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
    }
    
    private static async Task<Results<Ok<Response>, ProblemHttpResult>>
        SaveQuestionsFlashcardEndpoint(
            [FromBody] SaveQuestionsDto dto, 
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userId = httpContext.User.GetUserId();
        if (userId is null)
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");
        
        var request = new Request(dto, userId.Value); 

        var result = await mediator.Send(request);

        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        
        return TypedResults.Ok(result);
        
    }
}