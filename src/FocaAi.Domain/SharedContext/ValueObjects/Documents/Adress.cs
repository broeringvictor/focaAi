using FocaAi.Domain.SharedContext.Enums;

namespace FocaAi.Domain.SharedContext.ValueObjects.Documents;

public class Adress(
    string street,
    string city,
    BrazilianStates state,
    string number,
    string zipCode,
    string? complement)
{
    public string? Street { get; private set; } = street;
    public string? City { get; private set; } = city;

    public string? Number { get; private set; } = number;

    public string? Complement { get; private set; } = complement;
    public BrazilianStates? State { get; private set; } = state;
    public string? ZipCode { get; private set; } = zipCode;
}