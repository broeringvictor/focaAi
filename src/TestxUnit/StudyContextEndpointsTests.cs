using System.Reflection;
using System.Security.Claims;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;
using FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;
using FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;
using FocaAi.WebApi.Extensions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using Request = FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Request;
using Response = FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Response;

namespace TestxUnit;

public class StudyContextEndpointsTests
{
    public async Task VectorSearchEndpoint_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var dto = new VectorSearchDto { Query = "ação alimentos", TopK = 3 };
        var response = new Response("Erro", 400);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Request>(),
            It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeVectorSearch(dto, mediator.Object);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task GenerateEmbeddingsEndpoint_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var req = new FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request(10);
        var resp = new FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response(
            1,
            1,
            new List<Item>
            {
                new(Guid.NewGuid(), true)
            },
            "ok");
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request>(),
            It.IsAny<CancellationToken>())).ReturnsAsync(resp);

        var result = await InvokeGenerateEmbeddings(req, mediator.Object);
        Assert.IsType<Ok<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response>>(result.Result);
    }

    [Fact]
    public async Task GenerateEmbeddingsEndpoint_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var req = new FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request(10);
        var resp = new FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response("Erro", 500);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request>(),
            It.IsAny<CancellationToken>())).ReturnsAsync(resp);

        var result = await InvokeGenerateEmbeddings(req, mediator.Object);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task AutosaveFlashcardEndpoint_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var id = Guid.NewGuid();
        var autosaveDto = CreateAutosaveDto("# title\ncontent");
        var updateResp = new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Response("ok", 200);
        mediator.Setup(m => m.Send(It.IsAny<Request>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(updateResp);

        var httpContext = new DefaultHttpContext();

        var result = await InvokeAutosaveFlashcard(id, autosaveDto, mediator.Object, httpContext);
        Assert.IsType<Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Response>>(result.Result);
        Assert.True(httpContext.Response.Headers.ContainsKey("ETag"));
    }

    [Fact]
    public async Task AutosaveFlashcardEndpoint_ReturnsProblem_WhenHandlerError()
    {
        var mediator = new Mock<IMediator>();
        var id = Guid.NewGuid();
        var autosaveDto = CreateAutosaveDto("# title\ncontent");
        var updateResp = new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Response("nao", 404);
        mediator.Setup(m => m.Send(It.IsAny<Request>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(updateResp);

        var httpContext = new DefaultHttpContext();
        var result = await InvokeAutosaveFlashcard(id, autosaveDto, mediator.Object, httpContext);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task AutosaveFlashcardEndpoint_ReturnsProblem_WhenInvalidStatement()
    {
        var mediator = new Mock<IMediator>();
        var id = Guid.NewGuid();
        var autosaveDto = CreateAutosaveDto("   ");
        var httpContext = new DefaultHttpContext();

        var result = await InvokeAutosaveFlashcard(id, autosaveDto, mediator.Object, httpContext);
        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task GetAllFlashCardEndpoint_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var userId = 123L;

        var data = new List<ResponseData>
        {
            new(Guid.NewGuid(), "T1",
                LawSubject.DIREITO_CIVIL,
                new List<Guid> { Guid.NewGuid() },
                "# statement", new List<string>())
        };
        var resp = new PaginedResponse(
            data, 1, 1, 10, "ok");

        mediator
            .Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.Request>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(resp);

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"))
        };

        var result = await InvokeGetAllFlashCard(1, 1, 10, mediator.Object, httpContext);

        Assert.IsType<Ok<PaginedResponse>>(result.Result);
        var ok = result.Result as Ok<PaginedResponse>;
        Assert.NotNull(ok);
        Assert.Equal(200, ok!.Value!.StatusCode);
    }

    [Fact]
    public async Task GetAllFlashCardEndpoint_ReturnsProblem_WhenUnauthorized()
    {
        var mediator = new Mock<IMediator>();
        var httpContext = new DefaultHttpContext(); // no claims

        var result = await InvokeGetAllFlashCard(1, 1, 10, mediator.Object, httpContext);

        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task GetAllFlashCardEndpoint_ReturnsProblem_WhenHandlerError()
    {
        var mediator = new Mock<IMediator>();
        var userId = Guid.NewGuid();

        var resp = new PaginedResponse("erro", 500);
        mediator
            .Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.Request>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(resp);

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"))
        };

        var result = await InvokeGetAllFlashCard(null, 1, 10, mediator.Object, httpContext);

        Assert.IsType<ProblemHttpResult>(result.Result);
    }

    // Helper to call the endpoint
    private static Task<Results<
            Ok<Response>,
            ProblemHttpResult>>
        InvokeVectorSearch(VectorSearchDto dto, IMediator mediator)
    {
        var mi = typeof(StudyContextEndpoints)
            .GetMethod("VectorSearchEndpoint", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { dto, mediator });
        Assert.NotNull(result);
        return (Task<Results<
            Ok<Response>,
            ProblemHttpResult>>)result;
    }

    private static Task<Results<
            Ok<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response>,
            ProblemHttpResult>>
        InvokeGenerateEmbeddings(FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request req,
            IMediator mediator)
    {
        var mi = typeof(StudyContextEndpoints)
            .GetMethod("GenerateEmbeddingsEndpoint", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { req, mediator });
        Assert.NotNull(result);
        return (Task<Results<
            Ok<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response>,
            ProblemHttpResult>>)result;
    }

    private static Task<Results<
            Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Response>,
            ProblemHttpResult>>
        InvokeAutosaveFlashcard(Guid id, object autosaveDto, IMediator mediator, HttpContext httpContext)
    {
        var mi = typeof(StudyContextEndpoints)
            .GetMethod("AutosaveFlashcardEndpoint", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new[] { id, autosaveDto, mediator, httpContext });
        Assert.NotNull(result);
        return (Task<Results<
            Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Response>,
            ProblemHttpResult>>)result;
    }

    private static Task<Results<
            Ok<PaginedResponse>,
            ProblemHttpResult>>
        InvokeGetAllFlashCard(int? lawSubject, int? page, int? pageSize, IMediator mediator, HttpContext httpContext)
    {
        var mi = typeof(StudyContextEndpoints)
            .GetMethod("GetAllFlashCardEndpoint", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi!.Invoke(null, new object?[] { lawSubject, page, pageSize, mediator, httpContext });
        Assert.NotNull(result);
        return (Task<Results<
            Ok<PaginedResponse>,
            ProblemHttpResult>>)result!;
    }

    private static object CreateAutosaveDto(string statement)
    {
        var nested = typeof(StudyContextEndpoints)
            .GetNestedType("AutosaveDto", BindingFlags.NonPublic);
        Assert.NotNull(nested);
        var ctor = nested!.GetConstructors()[0];
        // parameters: string Statement, string? ContentHash = null
        return ctor.Invoke(new object?[] { statement, null });
    }
}