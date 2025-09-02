using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.ValueObjects;

public record FlashCardReviewService
{
    /// <summary>
    ///     Calcula o próximo estado de revisão para um Flashcard com base no desempenho de suas questões.
    /// </summary>
    /// <param name="currentProgress">O estado atual do progresso do flashcard do usuário.</param>
    /// <param name="questionQualities">A lista de qualidades das respostas para as questões do flashcard.</param>
    /// <returns>O resultado da revisão com os novos parâmetros de SRS.</returns>
    public ReviewResult CalculateNextReviewForFlashCard(
        UserFlashCardProgress currentProgress,
        IEnumerable<AnswerQuality> questionQualities)
    {
        // 1. Agrega o desempenho de várias questões em uma única nota de qualidade.
        var aggregatedQuality = AggregateQualityByAverage(questionQualities);

        // 2. Usa o algoritmo SM-2 refatorado para calcular o próximo estado de revisão.
        //    Passa os parâmetros do progresso do Flashcard, não a entidade inteira.
        return Sm2InspiredAlgorithm.CalculateNextReview(
            currentProgress.EaseFactor,
            currentProgress.IntervalDays,
            currentProgress.CardStatus,
            currentProgress.LapsedCount,
            aggregatedQuality
        );
    }

    /// <summary>
    ///     Agrega a qualidade das respostas usando a média arredondada.
    /// </summary>
    /// <param name="qualities">Lista de qualidades das respostas (AnswerQuality).</param>
    /// <returns>A qualidade agregada (AnswerQuality).</returns>
    private AnswerQuality AggregateQualityByAverage(IEnumerable<AnswerQuality> qualities)
    {
        var numericScores = qualities.Select(q => (int)q).ToList();
        if (!numericScores.Any())
            return AnswerQuality.Good; // Se não houver respostas, considera-se "Bom".

        var average = numericScores.Average();
        var roundedAverage = (int)Math.Round(average, MidpointRounding.AwayFromZero);

        // Mapeia o valor arredondado de volta para um AnswerQuality válido
        // Isso evita tentar converter valores como 1 ou 2, que não estão no enum.
        switch (roundedAverage)
        {
            case <= 2: // Se a média for muito baixa (puxada por um 'Again'), considera-se 'Again'
                return AnswerQuality.Again;
            case 3:
                return AnswerQuality.Hard;
            case 4:
                return AnswerQuality.Good;
            default: // 5 ou mais
                return AnswerQuality.Easy;
        }
    }
}