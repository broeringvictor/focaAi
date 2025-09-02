using MediatR;

namespace FocaAi.Application.StudyContext.Questions.ClassifySubjects;

public sealed record Command(int Max = 50) : IRequest<Response>
{
    public int Max { get; } = Max is < 1 or > 500 ? 50 : Max; // clamp para evitar abusos
}