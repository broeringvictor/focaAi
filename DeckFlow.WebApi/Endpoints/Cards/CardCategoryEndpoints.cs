using DeckFlow.Domain.UseCases.CardsContext.CardCategory.Create;
using DeckFlow.Domain.UseCases.CardsContext.CardCategory.Create.Contracts;
using DeckFlow.Domain.UseCases.CardsContext.CardCategory.Delete;
using DeckFlow.Domain.UseCases.CardsContext.CardCategory.Get;
using DeckFlow.Domain.UseCases.CardsContext.CardCategory.GetAll;
using DeckFlow.Domain.UseCases.CardsContext.CardCategory.Update;
using DeckFlow.Infrastructure.Context.Card.CardCategory.Update;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Request = DeckFlow.Domain.UseCases.CardsContext.CardCategory.Create.Request;
using ResponseData = DeckFlow.Domain.UseCases.CardsContext.CardCategory.Create.ResponseData;

namespace DeckFlow.WebApi.Endpoints.Cards;

public static class CardCategoryEndpoints
{
    public static void AddCardCategoryContext(this IServiceCollection services)
    {
        // create
        services.AddTransient<IRepository, Infrastructure.Context.Card.CardCategory.Create.Repository>();
        // get
        services.AddTransient<Domain.UseCases.CardsContext.CardCategory.Get.Contracts.IRepository, Infrastructure.Context.Card.CardCategory.Get.Repository>();
        // get all
        services.AddTransient<Domain.UseCases.CardsContext.CardCategory.GetAll.Contracts.IRepository, Infrastructure.Context.Card.CardCategory.GetAll.Repository>();
        // update
        services.AddTransient<Domain.UseCases.CardsContext.CardCategory.Update.Contracts.IRepository, Repository>();
        // delete
        services.AddTransient<Domain.UseCases.CardsContext.CardCategory.Delete.Contracts.IRepository, Infrastructure.Context.Card.CardCategory.Delete.Repository>();
    }

    public static IEndpointRouteBuilder MapCardCategoryApiV1(this IEndpointRouteBuilder routes)
    {
        var api = routes.MapGroup("api/v1/card-category")
                        .WithTags("Card Category")
                        .WithOpenApi();

        api.MapPost("", CreateCardCategory)
           .WithName("CreateCardCategory")
           .WithSummary("Cria uma nova categoria de carta")
           .WithDescription("Salva a categoria de carta.")
           .Produces<ResponseData>(StatusCodes.Status201Created)
           .ProducesProblem(StatusCodes.Status400BadRequest)
           .ProducesProblem(StatusCodes.Status500InternalServerError);

        api.MapGet("/{id?}", GetCardCategory)
            .WithName("GetCardCategory")
            .WithSummary("Busca uma categoria de carta pelo Id")
            .WithDescription("Busca uma categoria de carta pelo Id")
            .Produces<Domain.UseCases.CardsContext.CardCategory.Get.ResponseData>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);
        
        api.MapGet("/all", GetAllCardCategory)
            .WithName("GetAllCardCategory")
            .WithSummary("Busca todas as categorias de carta")
            .WithDescription("Busca todas as categorias de carta.")
            .Produces<List<Domain.UseCases.CardsContext.CardCategory.Get.ResponseData>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);


        api.MapPut("/{id}", UpdateCardCategory)
            .WithName("UpdateCardCategory")
            .WithSummary("Atualiza uma categoria de carta")
            .WithDescription("Atualiza uma categoria de carta.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        api.MapDelete("/{id}", DeleteCardCategory)
            .WithName("DeleteCardCategory")
            .WithSummary("Deleta uma categoria de carta")
            .WithDescription("Deleta uma categoria de carta.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return routes;
    }

    private static async Task<Results<Created<ResponseData>, ProblemHttpResult>>
        CreateCardCategory(
            [FromBody] CreateCardDto createCardDto,
            [FromServices] IMediator mediator)
    {
        var request = new Request(createCardDto);
        var result = await mediator.Send(request);

        return result.IsSuccess && result.Data != null
            ? TypedResults.Created($"/api/v1/card-category/{result.Data.Id}", result.Data)
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }



    private static async Task<Results<Ok<Domain.UseCases.CardsContext.CardCategory.Get.ResponseData>, ProblemHttpResult>>
    GetCardCategory(
        [FromRoute] string? id,
        [FromServices] IMediator mediator)
    {
    if (string.IsNullOrEmpty(id))
    {
        return TypedResults.Problem(statusCode: StatusCodes.Status400BadRequest, detail: "O ID da categoria é obrigatório.");
    }

    var getDto = new GetCardCategoryDto { Id = id };
    var request = new Domain.UseCases.CardsContext.CardCategory.Get.Request(getDto);
    var result = await mediator.Send(request);

    // Check if the operation was successful and return the appropriate HTTP result.
    return result.IsSuccess && result.Data != null
        ? TypedResults.Ok(result.Data)
        : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }
    private static async Task<IResult> GetAllCardCategory(
        [AsParameters] GetAllCardCategoryDto getDto, 
        [FromServices] IMediator mediator)
    {
        var request = new Domain.UseCases.CardsContext.CardCategory.GetAll.Request(getDto);
        var result = await mediator.Send(request);

        return result.IsSuccess
            ? TypedResults.Ok(result)
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }

 

    private static async Task<Results<NoContent, ProblemHttpResult>>
        UpdateCardCategory(
            [FromRoute] string id,
            [FromBody] UpdateCardDto updateCardDto,
            [FromServices] IMediator mediator)
    {

        var request = new Domain.UseCases.CardsContext.CardCategory.Update.Request(id, updateCardDto.Title, updateCardDto.Description);
        var result = await mediator.Send(request);


        return result.IsSuccess
            ? TypedResults.NoContent()
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }

    private static async Task<Results<NoContent, ProblemHttpResult>>
        DeleteCardCategory(
            [FromRoute] string id,
            [FromServices] IMediator mediator)
    {
        var request = new Domain.UseCases.CardsContext.CardCategory.Delete.Request(new DeleteCardDto { Id = id });
        var result = await mediator.Send(request);

        return result.IsSuccess
            ? TypedResults.NoContent()
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }
}
