using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;

namespace FocaAi.Application.StudyContext.Questions.GenerateEmbeddings.Contracts;

public interface IRepository
{
    /// <summary>
    ///     Retorna todas as questões que NÁO possuem embedding vetorial persistida.
    /// </summary>
    Task<IEnumerable<Question>> GetQuestionsWithEmbeddingsAsync(int input, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}