using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Implementa um algoritmo de repetição espaçada estático, inspirado no SM-2 e Anki.
/// </summary>
public static class Sm2InspiredAlgorithm
{
    private const double MinEaseFactor = 1.3;
    private const double EaseFactorPenaltyOnLapse = 0.20;
    private const double EaseFactorPenaltyOnHard = 0.15;
    private const int LearningIntervalDays = 1;
    private const int FirstReviewIntervalDays = 3; // Primeiro intervalo após "graduar"

    /// <summary>
    /// Calcula as novas informações de revisão para um progresso com base na qualidade da resposta.
    /// </summary>
    public static ReviewResult CalculateNextReview(UserQuestionProgress currentProgress, AnswerQuality quality)
    {
        if (quality == AnswerQuality.Again)
        {
            return HandleLapse(currentProgress);
        }

        if (currentProgress.CardStatus is CardStatus.NEW or CardStatus.LEARNING)
        {
            return HandleLearning(currentProgress, quality);
        }
        
        // Se já passou pelos outros, é um card em REVIEW
        return HandleReview(currentProgress, quality);
    }
    
    private static ReviewResult HandleReview(UserQuestionProgress currentProgress, AnswerQuality quality)
    {
        double newEaseFactor;
        int newInterval;

        switch (quality)
        {
            case AnswerQuality.Hard:
                // Reduz um pouco o EaseFactor e baseia o intervalo no anterior
                newEaseFactor = Math.Max(MinEaseFactor, currentProgress.EaseFactor - EaseFactorPenaltyOnHard);
                newInterval = (int)Math.Round(currentProgress.IntervalDays * 1.2);
                break;

            case AnswerQuality.Easy:
                 // Aumenta o EaseFactor e dá um bônus no intervalo
                newEaseFactor = CalculateNewEaseFactor(currentProgress.EaseFactor, quality);
                newInterval = (int)Math.Round(currentProgress.IntervalDays * newEaseFactor * 1.3);
                break;
            
            default: // AnswerQuality.Good
                // Lógica padrão do SM-2 para respostas "Boas"
                newEaseFactor = CalculateNewEaseFactor(currentProgress.EaseFactor, quality);
                newInterval = (int)Math.Round(currentProgress.IntervalDays * newEaseFactor);
                break;
        }

        // Garante que o intervalo sempre aumente para não ficar preso
        newInterval = Math.Max(newInterval, currentProgress.IntervalDays + 1);

        var nextReviewDate = DateTime.UtcNow.Date.AddDays(newInterval);
        return new ReviewResult(newEaseFactor, newInterval, nextReviewDate, CardStatus.REVIEW, currentProgress.LapsedCount);
    }

    private static ReviewResult HandleLearning(UserQuestionProgress currentProgress, AnswerQuality quality)
    {
        // Se a resposta for Hard, o usuário repete o passo de aprendizado de 1 dia.
        if (quality == AnswerQuality.Hard)
        {
            var nextDate = DateTime.UtcNow.Date.AddDays(LearningIntervalDays);
            return new ReviewResult(currentProgress.EaseFactor, LearningIntervalDays, nextDate, CardStatus.LEARNING, currentProgress.LapsedCount);
        }

        // Se a resposta for Good ou Easy, o card "gradua" para o estado de Revisão.
        var graduationDate = DateTime.UtcNow.Date.AddDays(FirstReviewIntervalDays);
        double newEaseFactor = CalculateNewEaseFactor(currentProgress.EaseFactor, quality);
        return new ReviewResult(newEaseFactor, FirstReviewIntervalDays, graduationDate, CardStatus.REVIEW, currentProgress.LapsedCount);
    }

    private static ReviewResult HandleLapse(UserQuestionProgress currentProgress)
    {
        // Penaliza o Fator de Facilidade
        double newEaseFactor = Math.Max(MinEaseFactor, currentProgress.EaseFactor - EaseFactorPenaltyOnLapse);
        int newLapsedCount = currentProgress.LapsedCount + 1;

        // O card volta para a fase de aprendizado
        var nextReviewDate = DateTime.UtcNow.Date.AddDays(LearningIntervalDays);
        return new ReviewResult(newEaseFactor, LearningIntervalDays, nextReviewDate, CardStatus.LEARNING, newLapsedCount);
    }

    private static double CalculateNewEaseFactor(double oldEaseFactor, AnswerQuality quality)
    {
        double q = (int)quality;
        double updatedEaseFactor = oldEaseFactor + (0.1 - (5 - q) * (0.08 + (5 - q) * 0.02));
        return Math.Max(MinEaseFactor, updatedEaseFactor);
    }

    public static ReviewResult CalculateNextReview(double currentProgressEaseFactor, int currentProgressIntervalDays, CardStatus currentProgressCardStatus, int currentProgressLapsedCount, AnswerQuality aggregatedQuality)
    {
        throw new NotImplementedException();
    }
}