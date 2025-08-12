using MediatR;
using System.Collections.Generic;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions;

/// <summary>
/// Request para importação de questões.
/// </summary>
public sealed record Request(
    List<ImportQuestionsItemDto> Items,
    bool ParseOnly,
    bool IgnoreExamIds,
    int? DefaultExamId,
    bool CreateExamIfMissing,
    bool IgnoreInvalidSubjects = false
) : IRequest<Response>;
