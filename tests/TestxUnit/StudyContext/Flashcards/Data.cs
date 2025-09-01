using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects;

// Adicionado para ExtendIdentityUser

namespace TestxUnit.StudyContext.Flashcards;

// Mock/Stub de entidades necessárias para os testes.
// Em um projeto real, você poderia usar uma biblioteca como a Bogus para gerar dados falsos,
// mas para este caso, criar instâncias simples é suficiente.
public static class TestDataFactory
{
    public static ExtendIdentityUser CreateUser()
    {
        return new ExtendIdentityUser();
        // Supondo um construtor padrão
    }

    public static FlashCard CreateFlashCard()
    {
        return new FlashCard(CreateUser(), "Qual o conteúdo do flashcard?");
    }
}

public class FlashCardReviewServiceTests
{
    private readonly FlashCardReviewService _sut; // SUT = System Under Test

    public FlashCardReviewServiceTests()
    {
        // Instancia o serviço que vamos testar
        _sut = new FlashCardReviewService();
    }

    [Fact]
    public void CalculateNextReview_WithAllGoodAnswersForReviewCard_ShouldIncreaseIntervalSignificantly()
    {
        // Arrange (Organizar)
        // Um card que já foi revisado antes e tem um intervalo de 10 dias.
        var progress = new UserFlashCardProgress(TestDataFactory.CreateUser(), TestDataFactory.CreateFlashCard());
        progress.UpdateProgress(new ReviewResult(2.5, 10, DateTime.UtcNow, CardStatus.REVIEW, 0));

        var answers = new List<AnswerQuality> { AnswerQuality.Good, AnswerQuality.Good };

        // Act (Agir)
        var result = _sut.CalculateNextReviewForFlashCard(progress, answers);

        // Assert (Verificar)
        // A média de (4+4)/2=4 resulta em Good. O EF não muda (para q=4).
        // O novo intervalo deve ser aproximadamente o anterior * EaseFactor (10 * 2.5 = 25).
        Assert.Equal(2.5, result.NewEaseFactor, 2);
        Assert.Equal(25, result.NewIntervalDays);
        Assert.Equal(CardStatus.REVIEW, result.NewCardStatus);
        Assert.Equal(DateTime.UtcNow.Date.AddDays(25), result.NewNextReviewDate);
    }

    [Fact]
    public void CalculateNextReview_WithOneAgainAnswerForReviewCard_ShouldTriggerLapse()
    {
        // Arrange
        // Um card em revisão com um EaseFactor de 2.5.
        var progress = new UserFlashCardProgress(TestDataFactory.CreateUser(), TestDataFactory.CreateFlashCard());
        progress.UpdateProgress(new ReviewResult(2.5, 10, DateTime.UtcNow, CardStatus.REVIEW, 0));

        // Uma resposta "Again" deve forçar a média para baixo. (5+4+0)/3 = 3. Arredondado = 3 (Hard)
        // Para forçar um "Again" (média <= 2), precisamos de mais respostas ruins.
        var answers = new List<AnswerQuality> { AnswerQuality.Good, AnswerQuality.Again, AnswerQuality.Again };

        // Act
        var result = _sut.CalculateNextReviewForFlashCard(progress, answers);

        // Assert
        // A média de (4+0+0)/3 = 1.33, arredondado para 1, resulta em "Again".
        // Isso deve acionar a lógica de "Lapse".
        Assert.Equal(CardStatus.LEARNING, result.NewCardStatus); // Volta para o aprendizado
        Assert.Equal(1, result.NewIntervalDays); // Intervalo é resetado para 1 dia
        Assert.Equal(progress.LapsedCount + 1, result.NewLapsedCount); // Contador de lapsos incrementado
        Assert.Equal(2.3, result.NewEaseFactor, 2); // EaseFactor é penalizado (2.5 - 0.20)
    }

    [Fact]
    public void CalculateNextReview_WithMixedAnswersForReviewCard_ShouldResultInHard()
    {
        // Arrange
        var progress = new UserFlashCardProgress(TestDataFactory.CreateUser(), TestDataFactory.CreateFlashCard());
        progress.UpdateProgress(new ReviewResult(2.5, 10, DateTime.UtcNow, CardStatus.REVIEW, 0));

        // A média de (5+4+0)/3 = 3, arredonda para 3, que mapeia para "Hard".
        var answers = new List<AnswerQuality> { AnswerQuality.Easy, AnswerQuality.Good, AnswerQuality.Again };

        // Act
        var result = _sut.CalculateNextReviewForFlashCard(progress, answers);

        // Assert
        // A lógica para "Hard" em um card em revisão deve ser acionada.
        Assert.Equal(CardStatus.REVIEW, result.NewCardStatus);
        Assert.Equal(2.35, result.NewEaseFactor, 2); // Penalidade menor para "Hard" (2.5 - 0.15)
        Assert.Equal(12, result.NewIntervalDays); // Intervalo aumenta um pouco (10 * 1.2)
    }

    [Fact]
    public void CalculateNextReview_WithGoodAnswersForNewCard_ShouldGraduateCardToReview()
    {
        // Arrange
        // Um card completamente novo.
        var progress = new UserFlashCardProgress(TestDataFactory.CreateUser(), TestDataFactory.CreateFlashCard());
        var answers = new List<AnswerQuality> { AnswerQuality.Good, AnswerQuality.Good };

        // Act
        var result = _sut.CalculateNextReviewForFlashCard(progress, answers);

        // Assert
        // A média é 4 (Good). Um card novo/em aprendizado com resposta "Good" deve "graduar".
        Assert.Equal(CardStatus.REVIEW, result.NewCardStatus); // Graduou!
        Assert.Equal(3, result.NewIntervalDays); // Pula para o primeiro intervalo de revisão
        Assert.Equal(2.5, result.NewEaseFactor, 2); // EF inicial não muda com "Good"
    }

    [Fact]
    public void CalculateNextReview_WithHardAnswerForLearningCard_ShouldKeepCardInLearning()
    {
        // Arrange
        // Um card que já está na fase de aprendizado.
        var progress = new UserFlashCardProgress(TestDataFactory.CreateUser(), TestDataFactory.CreateFlashCard());
        progress.UpdateProgress(new ReviewResult(2.5, 1, DateTime.UtcNow, CardStatus.LEARNING, 0));

        // Média de (4+3)/2 = 3.5, arredonda para 4 (Good). Para testar o "Hard", vamos usar apenas "Hard".
        var answers = new List<AnswerQuality> { AnswerQuality.Hard, AnswerQuality.Hard };

        // Act
        // Média de (3+3)/2 = 3. Resulta em "Hard".
        var result = _sut.CalculateNextReviewForFlashCard(progress, answers);

        // Assert
        // Uma resposta "Hard" em um card em aprendizado deve mantê-lo nesse estado com intervalo de 1 dia.
        Assert.Equal(CardStatus.LEARNING, result.NewCardStatus);
        Assert.Equal(1, result.NewIntervalDays); // Continua no passo de aprendizado de 1 dia
        Assert.Equal(progress.EaseFactor, result.NewEaseFactor); // EF não é alterado
    }
}