using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.Tests.Mocks;

namespace FocaAi.Domain.Tests.ValueObjects;

public class TrackerTest
{
    #region Instance

    private readonly IDateTimeProvider _dateTimeProvider = new FakeDateTimeProvider();

    #endregion
    
    [Fact]
    public void ShouldCreateTrackerWithCurrentDateTime()
    {
        var tracker = Tracker.Create(_dateTimeProvider);
        Assert.Equal(_dateTimeProvider.UtcNow, tracker.CreatedAtUtc);
    }
}