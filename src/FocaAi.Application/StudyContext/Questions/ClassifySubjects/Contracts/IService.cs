using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.Questions.ClassifySubjects.Contracts;

public interface IService
{
    Task<LawSubject?> ClassifyAsync(string statement, string a, string b, string c, string d, CancellationToken ct);
}