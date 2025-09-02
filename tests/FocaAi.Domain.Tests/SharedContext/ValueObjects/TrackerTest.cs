using FocaAi.Domain.SharedContext.Exceptions;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.Tests.SharedContext.Mocks;

namespace FocaAi.Domain.Tests.SharedContext.ValueObjects;

public class TrackerTest
{
    #region Instance

    private readonly FakeDateTimeProvider _dateTimeProvider = new();

    #endregion
    
    [Fact]
    public void ShouldCreate_Tracker_WithCurrentDateTime()
    {
        // Arrange & Act
        var tracker = Tracker.Create(_dateTimeProvider);
        
        // Assert
        Assert.Equal(_dateTimeProvider.UtcNow, tracker.CreatedAtUtc);
        Assert.Equal(_dateTimeProvider.UtcNow, tracker.UpdatedAtUtc); // Inicialmente, UpdatedAtUtc é igual a CreatedAtUtc
    }

    [Fact]
    public void ShouldUpdate_Tracker_WhenDateTimeProviderIsAdvanced()
    {
        // Arrange
        var tracker = Tracker.Create(_dateTimeProvider);
        var initialUpdatedAt = tracker.UpdatedAtUtc;

        // Act
        _dateTimeProvider.AdvanceTime(TimeSpan.FromMinutes(5)); // Avança o tempo em 5 minutos
        tracker.Update(_dateTimeProvider);
        var newUpdatedAt = tracker.UpdatedAtUtc;

        // Assert
        Assert.NotEqual(initialUpdatedAt, newUpdatedAt);
        Assert.Equal(_dateTimeProvider.UtcNow, newUpdatedAt);
    }

    [Fact]
    public void ShouldThrow_InvalidDateTimeProviderIsExpired_WhenProviderTimeIsBeforeCreation()
    {
        // Arrange
        var tracker = Tracker.Create(_dateTimeProvider);

        // Act
        // Define um tempo anterior à data de criação
        _dateTimeProvider.SetUtcNow(new DateTime(2025, 8, 1, 0, 0, 0, DateTimeKind.Utc)); 

        // Assert
        Assert.Throws<InvalidDateTimeProviderIsExpired>(() => tracker.Update(_dateTimeProvider));
    }
}