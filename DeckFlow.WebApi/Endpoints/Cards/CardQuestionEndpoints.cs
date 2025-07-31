using DeckFlow.Domain.Entities.Cards;
using DeckFlow.Domain.UseCases.CardsContext.CardQuestion.Create;
using DeckFlow.Domain.UseCases.CardsContext.CardQuestion.Create.Contracts;
using DeckFlow.Domain.UseCases.CardsContext.CardQuestion.Delete;
using DeckFlow.Domain.UseCases.CardsContext.CardQuestion.Get;
using DeckFlow.Domain.UseCases.CardsContext.CardQuestion.Update;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Request = DeckFlow.Domain.UseCases.CardsContext.CardQuestion.Create.Request;
using Response = DeckFlow.Domain.UseCases.CardsContext.CardQuestion.Get.Response;
using ResponseData = DeckFlow.Domain.UseCases.CardsContext.CardQuestion.Create.ResponseData;

namespace DeckFlow.WebApi.Endpoints.Cards;

public static class CardQuestionEndpoints
{
    public static void AddCardQuestionContext(this IServiceCollection services)
    {
        // create
        services.AddTransient<IRepository, Infrastructure.Context.Card.CardQuestion.Create.Repository>();
        // get
        services.AddTransient<Domain.UseCases.CardsContext.CardQuestion.Get.Contracts.IRepository, Infrastructure.Context.Card.CardQuestion.Get.Repository>();
        // update
        services.AddTransient<Domain.UseCases.CardsContext.CardQuestion.Update.Contracts.IRepository, Infrastructure.Context.Card.CardQuestion.Update.Repository>();
        // delete
        services.AddTransient<Domain.UseCases.CardsContext.CardQuestion.Delete.Contracts.IRepository, Infrastructure.Context.Card.CardQuestion.Delete.Repository>();
    }

    public static IEndpointRouteBuilder MapCardQuestionApiV1(this IEndpointRouteBuilder routes)
    {
        var api = routes.MapGroup("api/v1/card-question")
                        .WithTags("Card Question")
                        .WithOpenApi();

        api.MapPost("", CreateCardQuestion)
           .WithName("CreateCardQuestion")
           .WithSummary("Cria uma nova pergunta de carta")
           .WithDescription("Salva a pergunta de carta.")
           .Produces<ResponseData>(StatusCodes.Status201Created)
           .ProducesProblem(StatusCodes.Status400BadRequest)
           .ProducesProblem(StatusCodes.Status500InternalServerError);


        api.MapGet("/{id}", GetCardQuestionById)
            .WithName("GetCardQuestionById")
            .WithSummary("Busca uma pergunta de carta pelo ID")
            // CORREÇÃO: A resposta de sucesso agora é a própria entidade CardQuestion
            .Produces<CardQuestion>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        api.MapPut("/{id}", UpdateCardQuestion)
            .WithName("UpdateCardQuestion")
            .WithSummary("Atualiza uma pergunta de carta")
            .WithDescription("Atualiza uma pergunta de carta.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        api.MapDelete("/{id}", DeleteCardQuestion)
            .WithName("DeleteCardQuestion")
            .WithSummary("Deleta uma pergunta de carta")
            .WithDescription("Deleta uma pergunta de carta.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return routes;
    }

    private static async Task<Results<Created<ResponseData>, ProblemHttpResult>>
        CreateCardQuestion(
            [FromBody] CreateCardQuestionDto createCardQuestionDto,
            [FromServices] IMediator mediator)
    {
        var request = new Request(createCardQuestionDto);
        var result = await mediator.Send(request);

        return result.IsSuccess && result.Data != null
            ? TypedResults.Created($"/api/v1/card-question/{result.Data.Id}", result.Data)
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }




    private static async Task<Results<Ok<Domain.UseCases.CardsContext.CardQuestion.Get.ResponseData>, ProblemHttpResult>>
        GetCardQuestionById(
            [FromRoute] string? id,
            [FromServices] IRequestHandler
            <Domain.UseCases.CardsContext.CardQuestion.Get.Request, 
                Response> handler)
    {
    
        var getDto = new GetCardQuestionDto { Id = id };
        var request = new Domain.UseCases.CardsContext.CardQuestion.Get.Request(getDto);
        var result = await handler.Handle(request, CancellationToken.None);

        return result.IsSuccess && result.Data != null
            
            ? TypedResults.Ok(result.Data)
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        
    }

    private static async Task<Results<NoContent, ProblemHttpResult>>
        UpdateCardQuestion(
            [FromRoute] string id,
            [FromBody] UpdateCardQuestionDto updateCardQuestionDto,
            [FromServices] IMediator mediator)
    {
        var request = new Domain.UseCases.CardsContext.CardQuestion.Update.Request(id, updateCardQuestionDto);
        var result = await mediator.Send(request);

        return result.IsSuccess
            ? TypedResults.NoContent()
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }

    private static async Task<Results<NoContent, ProblemHttpResult>>
        DeleteCardQuestion(
            [FromRoute] string id,
            [FromServices] IMediator mediator)
    {

        var deleteDto = new DeleteCardQuestionDto{ Id = id };
        var request = new Domain.UseCases.CardsContext.CardQuestion.Delete.Request(deleteDto);


        var result = await mediator.Send(request);

        return result.IsSuccess
            ? TypedResults.NoContent()
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }
}