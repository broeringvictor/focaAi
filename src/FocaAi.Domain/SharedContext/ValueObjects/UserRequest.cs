namespace FocaAi.Domain.SharedContext.ValueObjects;

public class UserRequest
{
    public Guid UserId { get; set; } = Guid.Empty;
}