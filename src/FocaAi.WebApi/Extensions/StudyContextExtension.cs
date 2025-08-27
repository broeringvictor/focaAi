// --- Bibliotecas e Frameworks ---

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;
using FocaAi.WebApi.Contracts.Study;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
// removed unused alias
using AutoSaveFlashCardDto = FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.AutoSaveFlashCardDto;

// --- Casos de Uso: Questions ---
using VectorSearchDomain = FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;
using GenerateEmbeddingsDomain = FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;
using ClassifySubjectsDomain = FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects;
// Se existir
using CreateFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard;

using DeleteFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard;
using GetAllFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;
using GetByIdFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.GetByIdFlashCard;
using SummaryFlashCardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary;
using VectorSearchFlashcardDomain = FocaAi.Domain.StudyContext.UseCases.FlashCard.VectorSearch;

namespace FocaAi.WebApi.Extensions;

public static class StudyContextEndpoints
{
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
            .Produces<VectorSearchDomain.Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        api.MapPost("/questions/generate-embeddings", GenerateEmbeddingsEndpoint)
            .WithName("GenerateEmbeddingsForQuestions")
            .WithSummary("Gera embeddings OpenAI para questões sem embedding")
            .WithDescription(
                "Processa em batch as questões sem vetor e persiste embeddings normalizados em varbinary(6144)")
            .WithTags("Study.Questions")
            .Produces<GenerateEmbeddingsDomain.Response>()
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        api.MapPost("/questions/classify-subjects", ClassifySubjectsEndpoint)
            .WithName("ClassifyQuestionSubjects")
            .WithSummary("Classifica questões sem SubjectsId usando IA")
            .WithDescription(
                "Utiliza modelo de chat para atribuir SubjectsId (LawSubject) às questões ainda não classificadas")
            .WithTags("Study.Questions")
            .Produces<ClassifySubjectsDomain.Response>()
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        // Autosave de conteúdo do FlashCard (markdown)
        api.MapPut("/flashcards/{id:guid}/content", AutosaveFlashcardEndpoint)
            .WithName("AutosaveFlashcardContent")
            .WithSummary("Auto-save do conteúdo (markdown) do FlashCard")
            .WithDescription("Atualiza o statement do FlashCard de forma idempotente; retorna ETag do conteúdo")
            .WithTags("Study.FlashCards")
            .Produces<Response>()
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
            .Produces<DeleteFlashCardDomain.Response>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        api.MapGet("/flashcards/get-all/{LawSubject:int}", GetAllFlashCardEndpoint)
            .WithName("GetAllFlashcard")
            .WithSummary("Busca por todas as FlashCards")
            .WithDescription("Busca por todas as FlashCards do usuário")
            .WithTags("Study.FlashCards")
            .Produces<GetAllFlashCardDomain.PaginedResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        // Summary of FlashCards
        api.MapGet("/flashcards/summary", SummaryFlashcardsEndpoint)
            .WithName("SummaryFlashcards")
            .WithSummary("Resumo de FlashCards por matéria")
            .WithDescription("Retorna contagem e última modificação por SubjectsId do usuário")
            .WithTags("Study.FlashCards")
            .Produces<SummaryFlashCardDomain.Response>()
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        // Get FlashCard by Id
        api.MapGet("/flashcards/{id:guid}", GetFlashcardByIdEndpoint)
            .WithName("GetFlashcardById")
            .WithSummary("Obtém um FlashCard pelo Id")
            .WithDescription("Retorna os detalhes completos de um FlashCard pertencente ao usuário")
            .WithTags("Study.FlashCards")
            .Produces<GetByIdFlashCardDomain.Response>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        // Google Sign-In moved to Identity endpoints
        
        api.MapPost("/flashcards/{id:guid}/generate-embeddings", GenerateFlashcardEmbeddingEndpoint)
            .WithName("GenerateFlashcardEmbedding")
            .WithSummary("Gera o embedding vetorial para um FlashCard")
            .WithDescription("Calcula e salva o embedding vetorial para o conteúdo de um FlashCard específico.")
            .WithTags("Study.FlashCards")
            .Produces<FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Response>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();
        
        api.MapPost("/flashcards/vector-search-questions", VectorSearchFlashcardQuestionsEndpoint)
            .WithName("VectorSearchFlashcardQuestions")
            .WithSummary("Busca questões relacionadas a um FlashCard")
            .WithDescription("Retorna as Top K questões mais similares ao vetor de um FlashCard específico.")
            .WithTags("Study.FlashCards")
            .Produces<VectorSearchFlashcardDomain.Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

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

    // Endpoint de autosave: aceita If-Match/Idempotency-Key e retorna ETag
    private static async Task<Results<Ok<Response>, ProblemHttpResult>>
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
        var updateDto = new AutoSaveFlashCardDto
        {
            Id = id,
            Statement = dto.Statement
        };
        var request = new Request(updateDto);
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
            [FromBody] CreateFlashcardInput input,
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
            [FromRoute] Guid id,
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
        LawSubject? subjectsId =
            lawSubject.HasValue
                ? (LawSubject)lawSubject.Value
                : null;


        var paginedRequest = new PaginedRequest(page ?? 1, pageSize ?? 10);

        var request = new GetAllFlashCardDomain.Request(subjectsId, userId, paginedRequest);
        var response = await mediator.Send(request);

        if (response.StatusCode != 200)
            return TypedResults.Problem(statusCode: response.StatusCode, detail: response.Message);

        return TypedResults.Ok(response);
    }

    private static async Task<Results<Ok<SummaryFlashCardDomain.Response>, ProblemHttpResult>>
        SummaryFlashcardsEndpoint(
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !long.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");

        var request = new SummaryFlashCardDomain.Request(userId);
        var resp = await mediator.Send(request);
        if (!resp.IsSuccess)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
    public static async Task<Results<Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Response>, ProblemHttpResult>>
        GenerateFlashcardEmbeddingEndpoint(
            [FromRoute] Guid id, // O ID do FlashCard vem da rota
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        // 1. Extrai o UserId do token de autenticação (seguro)
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");

        if (userIdClaim is null || !long.TryParse(userIdClaim.Value, out var userId))
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status401Unauthorized, 
                detail: "UserId não encontrado ou inválido no token.");
        }

        // 2. Cria a requisição com os dados validados do servidor
        var request = new FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Request(userId, id);

        // 3. Envia a requisição para o handler
        var response = await mediator.Send(request);

        // 4. Retorna um problema se a operação falhar
        if (response.StatusCode != 200)
        {
            return TypedResults.Problem(
                statusCode: response.StatusCode, 
                detail: response.Message);
        }
    
        // 5. Retorna Ok com a resposta em caso de sucesso
        return TypedResults.Ok(response);
    }
    
    private static async Task<Results<Ok<GetByIdFlashCardDomain.Response>, ProblemHttpResult>>
        GetFlashcardByIdEndpoint(
            [FromRoute] Guid id,
            [FromServices] IMediator mediator,
            HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? httpContext.User.FindFirst("sub")
                          ?? httpContext.User.FindFirst("id");
        if (userIdClaim is null || !long.TryParse(userIdClaim.Value, out var userId))
            return TypedResults.Problem(statusCode: 401, detail: "UserId não encontrado no token");

        var request = new GetByIdFlashCardDomain.Request(id, userId);
        var resp = await mediator.Send(request);
        if (!resp.IsSuccess)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
    public static async Task<Results<Ok<VectorSearchFlashcardDomain.Response>, ProblemHttpResult>> VectorSearchFlashcardQuestionsEndpoint(
        [FromBody] VectorSearchFlashcardDomain.FlashcardVectorSearchDto dto,
        [FromServices] IMediator mediator)
    {
        var request = new VectorSearchFlashcardDomain.Request(dto);
        var response = await mediator.Send(request);

        if (response.StatusCode != 200)
            return TypedResults.Problem(statusCode: response.StatusCode, detail: response.Message);

        return TypedResults.Ok(response);
    }


    // DTO enxuto para autosave
    internal sealed record AutosaveDto([property: FromBody] string Statement, string? ContentHash = null);

    // Google Sign-In logic moved to Identity endpoints
}