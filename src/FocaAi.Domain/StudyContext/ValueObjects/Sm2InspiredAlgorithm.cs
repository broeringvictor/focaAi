/*


/// <summary>
/// Implementa um algoritmo de repetição espaçada inspirado no SuperMemo 2 (SM-2),
/// com modificações para simplificar o agendamento em certos cenários e melhorar a experiência do usuário.
/// Este algoritmo calcula a próxima data de revisão de um card com base no histórico de revisão
/// e na qualidade da resposta fornecida pelo usuário.
/// </summary>
/// <remarks>
/// Modificações em relação ao SM-2 clássico:
/// - Introduz um estado de "Aprendizagem" explícito para novos cards e para cards após um lapso.
/// - Utiliza intervalos fixos para respostas "Difícil" (Hard) e "Fácil" (Easy) em cards em revisão, 
///   em vez de sempre calcular com base no Fator de Facilidade.
/// - Aplica penalidades específicas ao Fator de Facilidade para "Difícil" e "De Novo" (Again).
/// </remarks>
[Obsolete("Esta implementação (Sm2InspiredAlgorithm) ainda não está finalizada e não deve ser usada. Utilize uma implementação alternativa.", true)]
public class Sm2InspiredAlgorithm
{

    #region Constantes de Configuração do Algoritmo

    /// <summary>
    /// O valor mínimo que o Fator de Facilidade (Ease Factor) pode atingir.
    /// Previne que os intervalos de revisão se tornem muito curtos ou decresçam indefinidamente.
    /// O valor padrão do SM-2 é 1.3.
    /// </summary>
    private const double MinEaseFactor = 1.3;

    /// <summary>
    /// A penalidade a ser subtraída do Fator de Facilidade quando o usuário esquece um card (resposta "Again").
    /// Esta é a maior penalidade, refletindo um lapso de memória significativo.
    /// </summary>
    private const double EaseFactorPenaltyOnLapse = 0.20;

    /// <summary>
    /// A penalidade a ser subtraída do Fator de Facilidade quando o usuário responde "Hard".
    /// É uma penalidade menor que a de um lapso, indicando dificuldade, mas não esquecimento completo.
    /// </summary>
    private const double EaseFactorPenaltyOnHard = 0.15;

    // --- Constantes para Intervalos de Agendamento ---

    /// <summary>
    /// O intervalo em dias para um card que está na fase de aprendizagem.
    /// Usado para novos cards e após um lapso de memória (resposta "Again").
    /// </summary>
    private const int LearningIntervalDays = 1;

    /// <summary>
    /// O intervalo fixo em dias para um card em revisão cuja resposta foi "Hard".
    /// Garante que cards difíceis sejam revistos em um futuro próximo (uma semana).
    /// </summary>
    private const int HardReviewIntervalDays = 7;

    /// <summary>
    /// O intervalo fixo em dias para um card em revisão cuja resposta foi "Easy".
    /// Define um salto significativo no tempo de revisão para cards considerados muito fáceis.
    /// </summary>
    private const int EasyReviewIntervalDays = 21;
    
    #endregion

    #region Algoritmo Principal

    

    
    /// <summary>
    /// Calcula as novas informações de revisão para um card com base na qualidade da resposta do usuário.
    /// Este é o ponto de entrada principal do algoritmo.
    /// </summary>
    /// <param name="currentInfo">As informações de revisão atuais do card.</param>
    /// <param name="quality">A qualidade da resposta fornecida pelo usuário (ex: Again, Hard, Good, Easy).</param>
    /// <returns>Um novo objeto <see cref="ReviewInfo"/> com os dados de revisão atualizados.</returns>
    public ReviewInfo CalculateNextReview(ReviewInfo currentInfo, AnswerQuality quality)
    {
        if (quality == AnswerQuality.Again)
        {
            return HandleLapse(currentInfo);
        }

        if (currentInfo.Status is CardStatus.New or CardStatus.Learning)
        {
            return HandleLearning(currentInfo, quality);
        }
        
        //return HandleReview(currentInfo, quality); 
        return throw new NotImplementedException("A lógica para Sm2InspiredAlgorithm ainda não foi finalizada.");
        
    }
    
    #endregion

        /// <summary>
        /// Processa a revisão de um card que já está na fase de "Revisão" (graduado).
        /// </summary>
        /// <param name="currentInfo">As informações de revisão atuais do card.</param>
        /// <param name="quality">A qualidade da resposta (Hard, Good ou Easy).</param>
        /// <returns>Um novo objeto <see cref="ReviewInfo"/> com os dados de revisão atualizados.</returns>
        private ReviewInfo HandleReview(ReviewInfo currentInfo, AnswerQuality quality)
        {
            int newInterval;
            double newEaseFactor;

            switch (quality)
            {
                case AnswerQuality.Hard:
                    newInterval = HardReviewIntervalDays;
                    // Aplicamos uma penalidade menor ao fator de facilidade para "Hard"
                    newEaseFactor = Math.Max(MinEaseFactor, currentInfo.EaseFactor - EaseFactorPenaltyOnHard);
                    break;

                case AnswerQuality.Easy:
                    newInterval = EasyReviewIntervalDays;
                    // A resposta "Fácil" também melhora o fator de facilidade para o futuro
                    newEaseFactor = CalculateNewEaseFactor(currentInfo.EaseFactor, quality);
                    break;
                
                case AnswerQuality.Good:
                default:
                    // A lógica principal do SM-2 é mantida para "Good"
                    newEaseFactor = CalculateNewEaseFactor(currentInfo.EaseFactor, quality);
                    newInterval = (int)Math.Round(currentInfo.IntervalDays * newEaseFactor);
                    break;
            }
            
            var nextReviewDate = DateTime.UtcNow.AddDays(newInterval);
            return currentInfo.CreateUpdated(newEaseFactor, newInterval, nextReviewDate, CardStatus.Review, hasLapsed: false);
        }
        
        /// <summary>
        /// Processa a revisão de um card que é "Novo" ou está em "Aprendizagem".
        /// </summary>
        /// <param name="currentInfo">As informações de revisão atuais do card.</param>
        /// <param name="quality">A qualidade da resposta (Hard, Good ou Easy).</param>
        /// <returns>Um novo objeto <see cref="ReviewInfo"/> com os dados de revisão atualizados.</returns>
        /// <remarks>
        /// Se a resposta for "Hard", o card permanece em "Aprendizagem" e será revisto em 1 dia.
        /// Se a resposta for "Good" ou "Easy", o card "gradua", passando para o estado de "Revisão".
        /// </remarks>
        private ReviewInfo HandleLearning(ReviewInfo currentInfo, AnswerQuality quality)
        {
            // "Hard" faz repetir o passo de 1 dia, mantendo o card em aprendizado.
            // "Good" ou "Easy" graduam o card para o modo de revisão.
            if (quality == AnswerQuality.Hard)
            {
                var nextDate = DateTime.UtcNow.AddDays(LearningIntervalDays);
                // Mantém em "Learning" para a próxima revisão em 1 dia.
                return currentInfo.CreateUpdated(currentInfo.EaseFactor, LearningIntervalDays, nextDate, CardStatus.Learning, hasLapsed: false);
            }

            // Graduação: O card passa para a fase de revisão com o primeiro intervalo de 1 dia.
            var graduationDate = DateTime.UtcNow.AddDays(LearningIntervalDays);
            double newEaseFactor = CalculateNewEaseFactor(currentInfo.EaseFactor, quality);
            return currentInfo.CreateUpdated(newEaseFactor, LearningIntervalDays, graduationDate, CardStatus.Review, hasLapsed: false);
        }
        
        /// <summary>
        /// Processa um lapso de memória, que ocorre quando o usuário responde "Again".
        /// </summary>
        /// <param name="currentInfo">As informações de revisão atuais do card.</param>
        /// <returns>Um novo objeto <see cref="ReviewInfo"/> com os dados de revisão resetados para a fase de aprendizagem.</returns>
        /// <remarks>
        /// O Fator de Facilidade é penalizado, e o card retorna ao estado de "Aprendizagem",
        /// com seu intervalo de revisão resetado para o valor padrão de aprendizagem.
        /// </remarks>
        private ReviewInfo HandleLapse(ReviewInfo currentInfo)
        {
            // Reduz o Fator de Facilidade (penalidade máxima por esquecer).
            double newEaseFactor = Math.Max(MinEaseFactor, currentInfo.EaseFactor - EaseFactorPenaltyOnLapse);
            
            // Reinicia o card na fase de aprendizado com um intervalo padrão.
            var nextReviewDate = DateTime.UtcNow.AddDays(LearningIntervalDays);
            
            // O intervalo é definido para o primeiro passo de aprendizado e o status volta para 'Learning'.
            return currentInfo.CreateUpdated(newEaseFactor, LearningIntervalDays, nextReviewDate, CardStatus.Learning, hasLapsed: true);
        }

        /// <summary>
        /// Calcula o novo Fator de Facilidade (Ease Factor) usando a fórmula do algoritmo SM-2.
        /// </summary>
        /// <param name="oldEaseFactor">O Fator de Facilidade atual do card.</param>
        /// <param name="quality">A qualidade da resposta do usuário (um valor de 0 a 5).</param>
        /// <returns>O novo Fator de Facilidade, com um valor mínimo de 1.3.</returns>
        /// <remarks>
        /// A fórmula é: EF' = EF + [0.1 - (5 - q) * (0.08 + (5 - q) * 0.02)], onde EF é o Fator de Facilidade antigo e q é a qualidade da resposta.
        /// </remarks>
        private double CalculateNewEaseFactor(double oldEaseFactor, AnswerQuality quality)
        {
            // Fórmula padrão do SM-2 para atualizar o Fator de Facilidade.
            double q = (int)quality;
            double updatedEaseFactor = oldEaseFactor + (0.1 - (5 - q) * (0.08 + (5 - q) * 0.02));
            return Math.Max(MinEaseFactor, updatedEaseFactor);
        }
    }

}
*/