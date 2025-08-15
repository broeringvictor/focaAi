// --- Bibliotecas e Frameworks ---
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FocaAi.Domain.SharedContext.ValueObjects;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Google.Apis.Auth;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Linq; // added

// --- Casos de Uso: Questions ---
using VectorSearchDomain = FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;
using VectorSearchInfrastructure = FocaAi.Infrastructure.StudyContext.UseCases.Questions.VectorSearch;

using GenerateEmbeddingsDomain = FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;
using GenerateEmbeddingsInfrastructure = FocaAi.Infrastructure.StudyContext.UseCases.Questions.GenerateEmbeddings;

using ClassifySubjectsDomain = FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects;
using ClassifySubjectsInfrastructure = FocaAi.Infrastructure.StudyContext.UseCases.Questions.ClassifySubjects; // Se existir

using CreateFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard;
using CreateFlashCardInfrastructure = FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.CreateFlashCard;

using UpdateFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard;
using UpdateFlashCardInfrastructure = FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.UpdateFlashCard;

using DeleteFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard;
using DeleteFlashCardInfrastructure = FocaAi.Infrastructure.StudyContext.UseCases.FlashCard;

using GetAllFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;
using GetAllFlashCardInfrastructure = FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.GetAllFlashCard;

namespace FocaAi.WebApi.Extensions;

public static class StudyContextEndpoints
{
    public static void AddStudyContext(this IServiceCollection services)
    {
        #region Vector Search and Generate Embeddings
        services.AddTransient<
            VectorSearchDomain.Contracts.IRepository,
            VectorSearchInfrastructure.Repository>();

        services.AddTransient<
            GenerateEmbeddingsDomain.Contracts.IRepository,
            GenerateEmbeddingsInfrastructure.Repository>();
        services.AddTransient<
            GenerateEmbeddingsDomain.Contracts.IService,
            GenerateEmbeddingsInfrastructure.Service>();
        #endregion

        #region FlashCard Use Cases
        services.AddTransient<
            CreateFlashCardDomain.Contracts.IRepository,
            CreateFlashCardInfrastructure.Repository>();

        services.AddTransient<
            UpdateFlashCardDomain.Contracts.IRepository,
            UpdateFlashCardInfrastructure.Repository>();

        services.AddTransient<
            DeleteFlashCardDomain.Contracts.IRepository,
            DeleteFlashCardInfrastructure.DeleteFlashCard.Repository>();

        services.AddTransient<GetAllFlashCardDomain.Contracts.IRepository, 
            GetAllFlashCardInfrastructure.Repository>();
        
        #endregion

        #region Question Use Case
        services.AddTransient<
            ClassifySubjectsDomain.Contracts.IRepository,
            ClassifySubjectsInfrastructure.Repository>();
        services.AddTransient<
            ClassifySubjectsDomain.Contracts.IService,
            ClassifySubjectsInfrastructure.Service>();
        #endregion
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
            .WithTags("Study.Questions")
            .Produces<VectorSearchDomain.Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        api.MapPost("/questions/generate-embeddings", GenerateEmbeddingsEndpoint)
            .WithName("GenerateEmbeddingsForQuestions")
            .WithSummary("Gera embeddings OpenAI para questões sem embedding")
            .WithDescription("Processa em batch as questões sem vetor e persiste embeddings normalizados em varbinary(6144)")
            .WithTags("Study.Questions")
            .Produces<GenerateEmbeddingsDomain.Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        api.MapPost("/questions/classify-subjects", ClassifySubjectsEndpoint)
            .WithName("ClassifyQuestionSubjects")
            .WithSummary("Classifica questões sem SubjectsId usando IA")
            .WithDescription("Utiliza modelo de chat para atribuir SubjectsId (LawSubject) às questões ainda não classificadas")
            .WithTags("Study.Questions")
            .Produces<ClassifySubjectsDomain.Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        // Autosave de conteúdo do FlashCard (markdown)
        api.MapPut("/flashcards/{id:guid}/content", AutosaveFlashcardEndpoint)
            .WithName("AutosaveFlashcardContent")
            .WithSummary("Auto-save do conteúdo (markdown) do FlashCard")
            .WithDescription("Atualiza o statement do FlashCard de forma idempotente; retorna ETag do conteúdo")
            .WithTags("Study.FlashCards")
            .Produces<UpdateFlashCardDomain.Response>(StatusCodes.Status200OK)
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
            .WithTags("Study.FlashCards")
            .Produces<CreateFlashCardDomain.Response>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        // Deleção de FlashCard
        api.MapDelete("/flashcards/{id:guid}", DeleteFlashcardEndpoint)
            .WithName("DeleteFlashcard")
            .WithSummary("Deleta um FlashCard")
            .WithDescription("Remove definitivamente o FlashCard do usuário")
            .WithTags("Study.FlashCards")
            .Produces<DeleteFlashCardDomain.Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
        
        api.MapGet("/flashcards/get-all/{LawSubject:int}", GetAllFlashCardEndpoint)
            .WithName("GetAllFlashcard")
            .WithSummary("Busca por todas as FlashCards")
            .WithDescription("Busca por todas as FlashCards do usuário")
            .WithTags("Study.FlashCards")
            .Produces<GetAllFlashCardDomain.PaginedResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

    // Google Sign-In moved to Identity endpoints

        return routes;
    }



    private static async Task<Results<Ok<VectorSearchDomain.Response>, ProblemHttpResult>> VectorSearchEndpoint(
        [FromBody] VectorSearchDomain.VectorSearchDto dto,
        [FromServices] IMediator mediator)
    {
        var request = new VectorSearchDomain.Request(dto);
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

    private static async Task<Results<Ok<ClassifySubjectsDomain.Response>, ProblemHttpResult>>
        ClassifySubjectsEndpoint(
            [FromBody] ClassifySubjectsDomain.Request request,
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
    private static async Task<Results<Ok<UpdateFlashCardDomain.Response>, ProblemHttpResult>>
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
        var updateDto = new UpdateFlashCardDomain.UpdateFlashCardDto
        {
            Id = id,
            Statement = dto.Statement
        };
        var request = new UpdateFlashCardDomain.Request(updateDto);
        var result = await mediator.Send(request);

        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);

        // Calcula ETag fraca baseada no conteúdo atual
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(dto.Statement));
        var contentHash = Convert.ToHexString(hashBytes);
        httpContext.Response.Headers.ETag = $"W/\"{contentHash}\"";

        return TypedResults.Ok(result);
    }

    private static async Task<Results<Created<CreateFlashCardDomain.Response>, ProblemHttpResult>>
        CreateFlashcardEndpoint(
            [FromBody] WebApi.Contracts.Study.CreateFlashcardInput input,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {

        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !long.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");

        // 2. Cria o DTO APENAS com os dados do corpo da requisição
        var dto = new CreateFlashCardDomain.CreateFlashCardDto
        {
            Statement = input.Statement,
            Title = input.Title,
            SubjectsId = input.SubjectsId
        };
        
        var request = new CreateFlashCardDomain.Request(userId, dto);
        var result = await mediator.Send(request);

        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
            
        return TypedResults.Created($"/api/v1/study/flashcards/{result.Data!.Id}", result);
    }

    private static async Task<Results<Ok<DeleteFlashCardDomain.Response>, ProblemHttpResult>>
        DeleteFlashcardEndpoint(
            [FromRoute] long id,
            [FromServices] IMediator mediator)
    {
        var request = new DeleteFlashCardDomain.Request(id);
        var result = await mediator.Send(request);
        if (!result.IsSuccess)
            return TypedResults.Problem(statusCode: result.StatusCode, detail: result.Message);
        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<GetAllFlashCardDomain.PaginedResponse>, ProblemHttpResult>> 
        GetAllFlashCardEndpoint(
            [FromRoute] int? lawSubject,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !long.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");

        // Converte o LawSubject opcional (int) para o enum opcional do domínio
        FocaAi.Domain.StudyContext.Enums.LawSubject? subjectsId =
            lawSubject.HasValue
                ? (FocaAi.Domain.StudyContext.Enums.LawSubject)lawSubject.Value
                : null;


        var paginedRequest = new PaginedRequest(page ?? 1, pageSize ?? 10);

        var request = new GetAllFlashCardDomain.Request(subjectsId, userId, paginedRequest);
        var response = await mediator.Send(request);

        if (response.StatusCode != 200)
            return TypedResults.Problem(statusCode: response.StatusCode, detail: response.Message);

        return TypedResults.Ok(response);
    }

    // Google Sign-In logic moved to Identity endpoints

}