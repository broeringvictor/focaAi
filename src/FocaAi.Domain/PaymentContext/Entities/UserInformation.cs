using FocaAi.Domain.SharedContext.Aggregates.Abstractions;
using FocaAi.Domain.SharedContext.ValueObjects.Documents;
using FocaAi.Domain.PaymentContext.ObjectValues;
using FocaAi.Domain.PaymentContext.Enums;

namespace FocaAi.Domain.PaymentContext.Entities;

/// <summary>
/// Dados cadastrais do usuário para pedidos (endereço, CPF, dados pessoais).
/// UserId é a chave primária e pode ser usado em múltiplos pedidos.
/// Inclui uma lista JSON de identificadores do cliente em gateways de pagamento (por gateway).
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

    /// <summary>
    /// Lista de identificadores do cliente por gateway (persistida como JSON no SQL Server).
    /// Mapear via ValueConverter (System.Text.Json) em uma coluna NVARCHAR(MAX).
    /// </summary>
    public List<GetwayUserId> GatewayUsers { get; private set; } = new();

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
    /// Adiciona ou atualiza o identificador do cliente para um gateway específico.
    /// Garante no máximo uma entrada por gateway.
    /// </summary>
    public void AddOrUpdateGatewayUser(EPaymentGatway gateway, string customerId)
    {
        var newVo = GetwayUserId.Create(gateway, customerId);
        var existing = GatewayUsers.FirstOrDefault(x => x.Gateway == gateway);
        if (existing is null)
            GatewayUsers.Add(newVo);
        else
        {
            var index = GatewayUsers.FindIndex(x => x.Gateway == gateway);
            GatewayUsers[index] = newVo;
        }
    }

    /// <summary>Remove a entrada do gateway informado, se existir.</summary>
    public bool RemoveGatewayUser(EPaymentGatway gateway)
        => GatewayUsers.RemoveAll(x => x.Gateway == gateway) > 0;

    /// <summary>Tenta obter o identificador do cliente para o gateway.</summary>
    public bool TryGetGatewayUser(EPaymentGatway gateway, out GetwayUserId? id)
    {
        id = GatewayUsers.FirstOrDefault(x => x.Gateway == gateway);
        return id is not null;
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