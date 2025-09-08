using FocaAi.Domain.SharedContext.Abstractions;

namespace FocaAi.Domain.Tests.SharedContext.Mocks;

public class FakeDateTimeProvider(DateTime? initialDateTime = null) : IDateTimeProvider
{
    private DateTime _utcNow = initialDateTime ?? new DateTime(2025, 9, 1, 1, 1, 1, DateTimeKind.Utc);

    public DateTime UtcNow => _utcNow;

    public void AdvanceTime(TimeSpan amount)
    {
        _utcNow = _utcNow.Add(amount);
    }

    public void SetUtcNow(DateTime newDateTime)
    {
        _utcNow = newDateTime;
    }
}