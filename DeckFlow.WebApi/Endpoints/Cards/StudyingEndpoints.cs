
using DeckFlow.Domain.ObjectiveValue;
using DeckFlow.Domain.Shared.UseCases;
using DeckFlow.Domain.UseCases.CardsContext.Studying.StartStudy;
using DeckFlow.Domain.UseCases.CardsContext.Studying.StartStudy.Contracts;
using DeckFlow.Domain.UseCases.CardsContext.Studying.UpdateReview;
using DeckFlow.Infrastructure.Context.Card.Studying.StartStudy;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Request = DeckFlow.Domain.UseCases.CardsContext.Studying.StartStudy.Request;
using ResponseData = DeckFlow.Domain.UseCases.CardsContext.Studying.StartStudy.ResponseData;

namespace DeckFlow.WebApi.Endpoints.Cards;

public static class StudyingEndpoints
{
    public static void AddStudyingContext(this IServiceCollection services)
    {
        services.AddTransient<IRepository, Repository>();
        services.AddTransient<Domain.UseCases.CardsContext.Studying.UpdateReview.Contracts.IRepository, Infrastructure.Context.Card.Studying.UpdateReview.Repository>();
        services.AddSingleton<ISpacingAlgorithm, Sm2InspiredAlgorithm>();
    }
    public static IEndpointRouteBuilder MapStudyingApiV1(this IEndpointRouteBuilder routes)
    {
        var api = routes.MapGroup("api/v1/studying")
                        .WithTags("Studying")
                        .WithOpenApi();

        api.MapPost("/start", StartStudySession)
           .WithName("StartStudySession")
           .WithSummary("Inicia uma nova sessão de estudos")
           .WithDescription("Busca uma lista de cards para o usuário revisar com base nos critérios fornecidos.")
           .Produces<List<ResponseData>>(StatusCodes.Status200OK)
           .ProducesProblem(StatusCodes.Status400BadRequest)
           .ProducesProblem(StatusCodes.Status500InternalServerError);

        api.MapPut("/update-review", UpdateCardReview)
            .WithName("UpdateCardReview")
            .WithSummary("Atualiza o status de revisão de um card")
            .WithDescription("Atualiza as informações de revisão de um card com base na resposta do usuário.")
            .Produces<Domain.UseCases.CardsContext.Studying.UpdateReview.ResponseData>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return routes;
    }

    private static async Task<Results<Ok<List<ResponseData>>, ProblemHttpResult>>
        StartStudySession(
            [FromBody] StartStudyDto startStudyDto,
            [FromServices] IMediator mediator)
    {
        var request = new Request(startStudyDto);
        var result = await mediator.Send(request);

        return result.IsSuccess && result.Data != null
            ? TypedResults.Ok(result.Data)
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }

    private static async Task<Results<Ok<Domain.UseCases.CardsContext.Studying.UpdateReview.ResponseData>, ProblemHttpResult>>
        UpdateCardReview(
            [FromBody] UpdateReviewDto updateReviewDto,
            [FromServices] IMediator mediator)
    {
        var request = new Domain.UseCases.CardsContext.Studying.UpdateReview.Request(updateReviewDto);
        var result = await mediator.Send(request);

        return result.IsSuccess && result.Data != null
            ? TypedResults.Ok(result.Data)
            : TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
    }
}
