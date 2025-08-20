using FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;
using MediatR;
using Moq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using Request = FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Request;
using System.Security.Claims;
using Response = FocaAi.Domain.IdentityContext.UseCases.Auth.Login.Response;

namespace TestxUnit;

public class StudyContextEndpointsTests
{
    [Fact]
    public async Task VectorSearchEndpoint_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var dto = new VectorSearchDto { Query = "ação alimentos", TopK = 3 };
        var response = new Response(
            new List<QuestionResult> {
                new(Guid.NewGuid(), "Q1", 0.9f)
            });
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeVectorSearch(dto, mediator.Object);
        Assert.IsType<Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Response>>(result.Result);
        var ok = result.Result as Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Response>;
        Assert.NotNull(ok);
        Assert.Equal(200, ok.Value!.StatusCode);
    }

    [Fact]
    public async Task VectorSearchEndpoint_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var dto = new VectorSearchDto { Query = "ação alimentos", TopK = 3 };
        var response = new FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Response("Erro", 400);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await InvokeVectorSearch(dto, mediator.Object);
        Assert.IsType<Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>(result.Result);
    }

    [Fact]
    public async Task GenerateEmbeddingsEndpoint_ReturnsOk_WhenSuccess()
    {
        var mediator = new Mock<IMediator>();
        var req = new FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request(10);
        var resp = new FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response(
            processed: 1,
            updated: 1,
            items: new System.Collections.Generic.List<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Item> {
                new FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Item(System.Guid.NewGuid(), true)
            },
            message: "ok");
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(resp);

        var result = await InvokeGenerateEmbeddings(req, mediator.Object);
        Assert.IsType<Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response>>(result.Result);
    }

    [Fact]
    public async Task GenerateEmbeddingsEndpoint_ReturnsProblem_WhenError()
    {
        var mediator = new Mock<IMediator>();
        var req = new FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request(10);
        var resp = new FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response("Erro", 500);
        mediator.Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request>(), It.IsAny<CancellationToken>())).ReturnsAsync(resp);

        var result = await InvokeGenerateEmbeddings(req, mediator.Object);
        Assert.IsType<Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>(result.Result);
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

        var data = new System.Collections.Generic.List<FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.ResponseData>
        {
            new(Guid.NewGuid(), "T1",
                FocaAi.Domain.StudyContext.Enums.LawSubject.DIREITO_CIVIL,
                new System.Collections.Generic.List<Guid> { Guid.NewGuid() },
                "# statement", new System.Collections.Generic.List<string>())
        };
        var resp = new FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.PaginedResponse(
            data, totalCount: 1, currentPage: 1, pageSize: 10, message: "ok", statusCode: 200);

        mediator
            .Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.Request>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(resp);

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"))
        };

        var result = await InvokeGetAllFlashCard(1, 1, 10, mediator.Object, httpContext);

        Assert.IsType<Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.PaginedResponse>>(result.Result);
        var ok = result.Result as Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.PaginedResponse>;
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

        var resp = new FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.PaginedResponse("erro", 500);
        mediator
            .Setup(m => m.Send(It.IsAny<FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.Request>(), It.IsAny<CancellationToken>()))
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
    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeVectorSearch(FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.VectorSearchDto dto, IMediator mediator)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.StudyContextEndpoints)
            .GetMethod("VectorSearchEndpoint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { dto, mediator });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result;
    }

    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeGenerateEmbeddings(FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Request req, IMediator mediator)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.StudyContextEndpoints)
            .GetMethod("GenerateEmbeddingsEndpoint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { req, mediator });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result;
    }

    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeAutosaveFlashcard(Guid id, object autosaveDto, IMediator mediator, HttpContext httpContext)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.StudyContextEndpoints)
            .GetMethod("AutosaveFlashcardEndpoint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi.Invoke(null, new object[] { id, autosaveDto, mediator, httpContext });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Response>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result;
    }

    private static Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.PaginedResponse>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>
        InvokeGetAllFlashCard(int? lawSubject, int? page, int? pageSize, IMediator mediator, HttpContext httpContext)
    {
        var mi = typeof(FocaAi.WebApi.Extensions.StudyContextEndpoints)
            .GetMethod("GetAllFlashCardEndpoint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(mi);
        var result = mi!.Invoke(null, new object?[] { lawSubject, page, pageSize, mediator, httpContext });
        Assert.NotNull(result);
        return (Task<Microsoft.AspNetCore.Http.HttpResults.Results<
            Microsoft.AspNetCore.Http.HttpResults.Ok<FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.PaginedResponse>,
            Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult>>)result!;
    }

    private static object CreateAutosaveDto(string statement)
    {
        var nested = typeof(FocaAi.WebApi.Extensions.StudyContextEndpoints)
            .GetNestedType("AutosaveDto", System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(nested);
        var ctor = nested!.GetConstructors()[0];
        // parameters: string Statement, string? ContentHash = null
        return ctor.Invoke(new object?[] { statement, null });
    }
}