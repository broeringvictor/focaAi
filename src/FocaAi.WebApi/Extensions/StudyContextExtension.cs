using VectorSearch = FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;
using UpdateFlashCard = FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard;
using GenerateEmbeddinsInfrastructure = FocaAi.Infrastructure.StudyContext.UseCases.Questions.GenerateEmbeddings;
using GenerateEmbeddingsDomain = FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CreateFlashCard = FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard;
using DeleteFlashCard = FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard;

namespace FocaAi.WebApi.Extensions;

public static class StudyContextEndpoints
{
    public static void AddStudyContext(this IServiceCollection services)
    {
        services.AddTransient<
            VectorSearch.Contracts.IRepository,
            FocaAi.Infrastructure.StudyContext.UseCases.Questions.VectorSearch.Repository>();

        services
            .AddTransient<GenerateEmbeddingsDomain.Contracts.IRepository, GenerateEmbeddinsInfrastructure.Repository>();
        services.AddTransient<GenerateEmbeddingsDomain.Contracts.IService, GenerateEmbeddinsInfrastructure.Service>();

        // FlashCard use cases
        services.AddTransient<
            FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Contracts.IRepository,
            FocaAi.Infrastructure.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Repository>();

        services.AddTransient<
            FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Contracts.IRepository,
            FocaAi.Infrastructure.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Repository>();

        services.AddTransient<
            FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Contracts.IRepository,
            FocaAi.Infrastructure.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Repository>();

    }

    public static IEndpointRouteBuilder MapStudyApiV1(this IEndpointRouteBuilder routes)
    {
        var api = routes.MapGroup("api/v1/study")
            .WithTags("Study")
            .WithOpenApi();

        api.MapPost("/questions/vector-search", VectorSearchEndpoint)
            .WithName("VectorSearchQuestions")
            .WithSummary("Busca questões semelhantes por embedding")
            .WithDescription("Retorna as top K questões mais similares a um vetor de consulta")
            .Produces<VectorSearch.Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        
        api.MapPost("/questions/generate-embeddings", GenerateEmbeddingsEndpoint)
            .WithName("GenerateEmbeddingsForQuestions")
            .WithSummary("Gera embeddings OpenAI para questões sem embedding")
            .WithDescription(
                "Processa em batch as questões sem vetor e persiste embeddings normalizados em varbinary(6144)")
            .Produces<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response>(
                StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        // Autosave de conteúdo do FlashCard (markdown)
        api.MapPut("/flashcards/{id:guid}/content", AutosaveFlashcardEndpoint)
            .WithName("AutosaveFlashcardContent")
            .WithSummary("Auto-save do conteúdo (markdown) do FlashCard")
            .WithDescription("Atualiza o statement do FlashCard de forma idempotente; retorna ETag do conteúdo")
            .Produces<UpdateFlashCard.Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status412PreconditionFailed)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        // Criação de FlashCard
        api.MapPost("/flashcards", CreateFlashcardEndpoint)
            .WithName("CreateFlashcard")
            .WithSummary("Cria um novo FlashCard em markdown")
            .WithDescription("Cria e retorna os dados básicos do FlashCard")
            .Produces<CreateFlashCard.Response>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        // Deleção de FlashCard
        api.MapDelete("/flashcards/{id:guid}", DeleteFlashcardEndpoint)
            .WithName("DeleteFlashcard")
            .WithSummary("Deleta um FlashCard")
            .WithDescription("Remove definitivamente o FlashCard do usuário")
            .Produces<DeleteFlashCard.Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        return routes;
    }

    private static async Task<Results<Ok<VectorSearch.Response>, ProblemHttpResult>> VectorSearchEndpoint(
        [FromBody] VectorSearch.VectorSearchDto dto,
        [FromServices] IMediator mediator)
    {
        var request = new VectorSearch.Request(dto);
        var result = await mediator.Send(request);
        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        return TypedResults.Ok(result);
    }
    

    private static async Task<Results<Ok<GenerateEmbeddingsDomain.Response>, ProblemHttpResult>>
        GenerateEmbeddingsEndpoint(
            [FromBody] GenerateEmbeddingsDomain.Request request,
            [FromServices] IMediator mediator)
    {
        var resp = await mediator.Send(request);
        if (resp.StatusCode != 200)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);

        return TypedResults.Ok(resp);
    }

    // DTO enxuto para autosave
    internal sealed record AutosaveDto([property: FromBody] string Statement, string? ContentHash = null);

    // Endpoint de autosave: aceita If-Match/Idempotency-Key e retorna ETag
    private static async Task<Results<Ok<UpdateFlashCard.Response>, ProblemHttpResult>>
        AutosaveFlashcardEndpoint(
            [FromRoute] Guid id,
            [FromBody] AutosaveDto dto,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        // Extrai userId do token (para futura validação de ownership, se necessário)
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier) ??
                          httpContext.User.FindFirst("sub") ??
                          httpContext.User.FindFirst("id");
        _ = userIdClaim?.Value; // reservado

        if (dto is null || string.IsNullOrWhiteSpace(dto.Statement))
            return TypedResults.Problem(statusCode: 400, detail: "O statement é obrigatório");

        // Idempotency-Key (opcional) – por ora não usado, mas aceito
        var idempotencyKey = httpContext.Request.Headers["Idempotency-Key"].ToString();
        var ifMatch = httpContext.Request.Headers["If-Match"].ToString();

        // Monta request para o handler de update
        var updateDto = new UpdateFlashCard.UpdateFlashCardDto
        {
            Id = id,
            Statement = dto.Statement
        };
        var request = new UpdateFlashCard.Request(updateDto);
        var result = await mediator.Send(request);

        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

        // Calcula ETag fraca baseada no conteúdo atual
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(dto.Statement));
        var contentHash = Convert.ToHexString(hashBytes);
        httpContext.Response.Headers.ETag = $"W/\"{contentHash}\"";

        return TypedResults.Ok(result);
    }

    private static async Task<Results<Created<CreateFlashCard.Response>, ProblemHttpResult>>
        CreateFlashcardEndpoint(
            [FromBody] WebApi.Contracts.Study.CreateFlashcardInput input,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        if (input is null)
            return TypedResults.Problem(statusCode: 400, detail: "Payload inválido");

        // Extração robusta do userId do token
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId) || userId == Guid.Empty)
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");

        var dto = new CreateFlashCard.CreateFlashCardDto
        {
            UserId = userId,
            Statement = input.Statement,
            Title = input.Title,
            SubjectsId = input.SubjectsId
        };

        var request = new CreateFlashCard.Request(dto);
        var result = await mediator.Send(request);
        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        return TypedResults.Created($"/api/v1/study/flashcards/{result.Data!.Id}", result);
    }

    private static async Task<Results<Ok<DeleteFlashCard.Response>, ProblemHttpResult>>
        DeleteFlashcardEndpoint(
            [FromRoute] Guid id,
            [FromServices] IMediator mediator)
    {
        var request = new DeleteFlashCard.Request(id);
        var result = await mediator.Send(request);
        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        return TypedResults.Ok(result);
    }



}