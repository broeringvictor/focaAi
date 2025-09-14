using FocaAi.Domain.SharedContext.Aggregates.Abstractions;
using FocaAi.Domain.SharedContext.ValueObjects.Documents;

namespace FocaAi.Domain.PaymentContext.Entities;

/// <summary>
/// Dados cadastrais do usuário para pedidos (endereço, CPF, dados pessoais).
/// UserId é a chave primária e pode ser usado em múltiplos pedidos.
/// </summary>
public class UserInformation : IAggregateRoot
{
    #region Constructors

    private UserInformation() { }

    private UserInformation(Guid userId, Address address, Cpf cpf, PersonalData personalData)
    {
        UserId = userId;
        Address = address;
        Cpf = cpf;
        PersonalData = personalData;
    }

    #endregion

    #region Factories

    public static UserInformation Create(Guid userId, Address address, Cpf cpf, PersonalData personalData)
        => new(userId, address, cpf, personalData);

    #endregion

    #region Properties

    /// <summary>
    /// Chave primária e referência ao usuário.
    /// </summary>
    public Guid UserId { get; private set; }
    public Address Address { get; private set; } = null!;
    public Cpf Cpf { get; private set; } = null!;
    public PersonalData PersonalData { get; private set; } = null!;

    #endregion

    #region Public Methods

    public void UpdateAddress(Address address)
    {
        Address = address ?? throw new ArgumentNullException(nameof(address));
    }

    public void UpdateCpf(Cpf cpf)
    {
        Cpf = cpf ?? throw new ArgumentNullException(nameof(cpf));
    }

    public void UpdatePersonalData(PersonalData personalData)
    {
        PersonalData = personalData ?? throw new ArgumentNullException(nameof(personalData));
    }

    /// <summary>
    /// Verifica se as informações essenciais estão preenchidas para prosseguir com uma ordem de pagamento.
    /// Requisitos checados:
    /// - UserId definido (não vazio).
    /// - Address presente com Street, City, Number, ZipCode e State válidos.
    /// - Cpf presente (11 dígitos).
    /// - PersonalData presente com Nationality preenchida.
    /// </summary>
    public bool IsReadyForPaymentOrder()
    {
        if (UserId == Guid.Empty)
            return false;

        // Address
        if (string.IsNullOrWhiteSpace(Address.Street))
            return false;
        if (string.IsNullOrWhiteSpace(Address.City))
            return false;
        if (string.IsNullOrWhiteSpace(Address.Number))
            return false;
        if (string.IsNullOrWhiteSpace(Address.ZipCode) || Address.ZipCode.Length != 8)
            return false;
        if (!Enum.IsDefined(typeof(FocaAi.Domain.SharedContext.Enums.BrazilianStates), Address.State))
            return false;

        // CPF
        if (string.IsNullOrWhiteSpace(Cpf.Value) || Cpf.Value.Length != 11)
            return false;

        // Personal data
        if (string.IsNullOrWhiteSpace(PersonalData.Nationality))
            return false;

        return true;
    }

    #endregion
}