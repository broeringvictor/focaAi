using System.Security.Claims;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using static FocaAi.WebApi.Endpoints.Study.Flashcards.Save.StudyEndpoints;

namespace TestxUnit.StudyContext.Flashcards.Endpoints;

public class AutosaveEndpointTests
{
    // NOVO: Adicionado um teste crucial para o fluxo de autorização.
    [Fact]
    public async Task AutosaveFlashcardEndpoint_ReturnsProblem_WhenUserIsUnauthenticated()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        var id = Guid.NewGuid();
        var dto = new AutoSaveFlashCardDto { Id = id, Statement = "some content" };
        var httpContext = new DefaultHttpContext(); // Um contexto sem usuário autenticado

        // Act
        var result = await AutosaveFlashcardEndpoint(id, dto, mediator.Object, httpContext);

        // Assert
        var problemResult = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(401, problemResult.StatusCode);
    }

    [Fact]
    public async Task AutosaveFlashcardEndpoint_ReturnsProblem_WhenStatementIsInvalid()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        var id = Guid.NewGuid();
        var dto = new AutoSaveFlashCardDto { Id = id, Statement = "   " }; // Statement inválido
        // CORREÇÃO: Criamos um contexto com um usuário autenticado.
        var httpContext = CreateAuthenticatedContext(1L);

        // Act
        var result = await AutosaveFlashcardEndpoint(id, dto, mediator.Object, httpContext);

        // Assert
        var problemResult = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(400, problemResult.StatusCode);
        // Garante que a validação do endpoint impediu a chamada ao handler
        mediator.Verify(m => m.Send(It.IsAny<Request>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AutosaveFlashcardEndpoint_ReturnsProblem_WhenHandlerFails()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        var id = Guid.NewGuid();
        var dto = new AutoSaveFlashCardDto { Id = id, Statement = "# title\ncontent" };

        // O handler retorna um erro (ex: não encontrado)
        var handlerErrorResponse = new Response("FlashCard não encontrado", 404);
        mediator.Setup(m => m.Send(It.IsAny<Request>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(handlerErrorResponse);

        var httpContext = CreateAuthenticatedContext(1L);

        // Act
        var result = await AutosaveFlashcardEndpoint(id, dto, mediator.Object, httpContext);

        // Assert
        var problemResult = Assert.IsType<ProblemHttpResult>(result.Result);
        // MELHORIA: A asserção agora verifica se o StatusCode do erro é o mesmo retornado pelo handler.
        Assert.Equal(handlerErrorResponse.StatusCode, problemResult.StatusCode);
    }

    [Fact]
    public async Task AutosaveFlashcardEndpoint_ReturnsOk_WhenSuccess()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        var id = Guid.NewGuid();
        var dto = new AutoSaveFlashCardDto { Id = id, Statement = "# title\ncontent" };
        var newEtag = "W/\"some-new-hash\"";

        // CORREÇÃO: A resposta do handler agora inclui o ETag, como na implementação real.
        var handlerSuccessResponse = new Response("ok", 200) { ETag = newEtag };

        mediator.Setup(m => m.Send(It.IsAny<Request>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(handlerSuccessResponse);

        var httpContext = CreateAuthenticatedContext(1L);
        // Simula o header 'If-Match' enviado pelo cliente
        httpContext.Request.Headers["If-Match"] = "W/\"some-old-hash\"";

        // Act
        var result = await AutosaveFlashcardEndpoint(id, dto, mediator.Object, httpContext);

        // Assert
        var okResult = Assert.IsType<Ok<Response>>(result.Result);
        Assert.Equal(handlerSuccessResponse, okResult.Value);
        Assert.True(httpContext.Response.Headers.ContainsKey("ETag"));
        Assert.Equal(newEtag, httpContext.Response.Headers.ETag);
    }

    #region Helpers

    /// <summary>
    ///     MÉTODO HELPER NOVO: Cria um HttpContext com um usuário autenticado e um ID específico.
    ///     Isso é essencial para passar na verificação de autorização do endpoint.
    /// </summary>
    private static HttpContext CreateAuthenticatedContext(long userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        return new DefaultHttpContext
        {
            User = claimsPrincipal
        };
    }

    #endregion
}