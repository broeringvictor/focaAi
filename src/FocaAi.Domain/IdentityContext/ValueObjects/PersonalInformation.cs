using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.SharedContext.ValueObjects.Documents;

namespace FocaAi.Application.IdentityContext.ValueObjects;

public record PersonalInformation : ValueObject
{
    public DateTime? BirthDate { get; private set; }

    public string Nationality { get; private set; } = string.Empty;

    //TODO: Add a value object for address
    public string Cpf { get; private set; } = string.Empty;
    public string Occupation { get; private set; } = string.Empty;

    public Adress? Adress { get; private set; }
}