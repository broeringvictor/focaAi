using FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;
using MediatR;
using Moq;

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
        Assert.Equal(200, ok.Value.StatusCode);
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
}