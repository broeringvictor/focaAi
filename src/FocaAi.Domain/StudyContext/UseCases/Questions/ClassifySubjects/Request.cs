using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects;

public sealed record Request(int Max = 50) : IRequest<Response>
{
    public int Max { get; } = Max is < 1 or > 500 ? 50 : Max; // clamp para evitar abusos
}