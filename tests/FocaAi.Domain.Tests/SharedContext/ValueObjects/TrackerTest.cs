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

    [Fact]
    public void ShouldHave_NullDeletedAt_And_NotDeleted_Initially()
    {
        var tracker = Tracker.Create(_dateTimeProvider);
        Assert.False(tracker.IsDeleted);
        Assert.False(tracker.IsSoftDeleted());
        Assert.Null(tracker.DeletedAtUtc);
    }

    [Fact]
    public void ShouldMarkDeleted_SetFlagsAndTimestamps()
    {
        var tracker = Tracker.Create(_dateTimeProvider);
        _dateTimeProvider.AdvanceTime(TimeSpan.FromMinutes(3));
        tracker.MarkDeleted(_dateTimeProvider);

        Assert.True(tracker.IsDeleted);
        Assert.True(tracker.IsSoftDeleted());
        Assert.Equal(_dateTimeProvider.UtcNow, tracker.DeletedAtUtc);
        Assert.Equal(_dateTimeProvider.UtcNow, tracker.UpdatedAtUtc);
        Assert.True(tracker.DeletedAtUtc >= tracker.CreatedAtUtc);
    }

    [Fact]
    public void MarkDeleted_ShouldBeIdempotent()
    {
        var tracker = Tracker.Create(_dateTimeProvider);
        _dateTimeProvider.AdvanceTime(TimeSpan.FromMinutes(2));
        tracker.MarkDeleted(_dateTimeProvider);
        var firstDeletedAt = tracker.DeletedAtUtc;
        var firstUpdatedAt = tracker.UpdatedAtUtc;

        _dateTimeProvider.AdvanceTime(TimeSpan.FromMinutes(5));
        tracker.MarkDeleted(_dateTimeProvider);

        Assert.Equal(firstDeletedAt, tracker.DeletedAtUtc); // não altera
        Assert.Equal(firstUpdatedAt, tracker.UpdatedAtUtc); // não atualiza novamente
    }

    [Fact]
    public void MarkDeleted_ShouldThrow_WhenProviderBeforeCreation()
    {
        var tracker = Tracker.Create(_dateTimeProvider);
        // Retrocede o tempo artificialmente
        _dateTimeProvider.SetUtcNow(tracker.CreatedAtUtc.AddMinutes(-1));
        Assert.Throws<InvalidDateTimeProviderIsExpired>(() => tracker.MarkDeleted(_dateTimeProvider));
    }

    [Fact]
    public void ShouldAllow_Update_AfterDeleted()
    {
        var tracker = Tracker.Create(_dateTimeProvider);
        _dateTimeProvider.AdvanceTime(TimeSpan.FromMinutes(1));
        tracker.MarkDeleted(_dateTimeProvider);
        var deletedAt = tracker.DeletedAtUtc;

        _dateTimeProvider.AdvanceTime(TimeSpan.FromMinutes(2));
        tracker.Update(_dateTimeProvider);

        Assert.True(tracker.IsDeleted);
        Assert.Equal(deletedAt, tracker.DeletedAtUtc); // preservado
        Assert.Equal(_dateTimeProvider.UtcNow, tracker.UpdatedAtUtc);
    }
}