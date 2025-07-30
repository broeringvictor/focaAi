using FocaAi.Domain.SharedContext.ValueObjects.Documents;

namespace FocaAi.Domain.IdentityContext.ValueObjects;

public class PersonalInformation : FocaAi.Domain.SharedContext.ValueObjects.ValueObject
{
    public DateTime? BirthDate { get; private set; }
    public string Nationality { get; private set; } = string.Empty;
    //TODO: Add a value object for address
    public string Cpf { get; private set; } = string.Empty;
    public string Occupation { get; private set; } = string.Empty;
    public string? PhoneNumber { get; private set; }
    public Adress? Adress { get; private set; }

}