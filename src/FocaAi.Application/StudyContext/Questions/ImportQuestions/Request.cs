using MediatR;

namespace FocaAi.Application.StudyContext.Questions.ImportQuestions;

/// <summary>
///     Command para importação de questões.
/// </summary>
public sealed record Request(
    List<ImportQuestionsItemDto> Items,
    bool ParseOnly,
    bool IgnoreExamIds,
    int? DefaultExamId,
    bool CreateExamIfMissing,
    bool IgnoreInvalidSubjects = false
) : IRequest<Response>;