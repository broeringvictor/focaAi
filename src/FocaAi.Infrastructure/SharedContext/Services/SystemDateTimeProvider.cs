using FocaAi.Domain.SharedContext.Abstractions;

namespace FocaAi.Infrastructure.SharedContext.Services;

/// <summary>
/// Default system implementation for IDateTimeProvider returning DateTime.UtcNow.
/// </summary>
public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}

