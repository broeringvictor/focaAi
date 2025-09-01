using FocaAi.Domain.SharedContext.Abstractions;

namespace FocaAi.Domain.Tests.Mocks;

public class FakeDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow { get; } = new(2025, 9, 1, 1, 1, 1, DateTimeKind.Utc);
}