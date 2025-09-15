using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Domain.PaymentContext.Enums;
using FocaAi.Domain.SharedContext.Enums;
using FocaAi.Domain.SharedContext.ValueObjects.Documents;

namespace FocaAi.Domain.Tests.PaymentContext.Entities;

public class UserInformationTest
{
    #region Helpers
    private static Address NewAddress(
        string street = "Rua A",
        string city = "São Paulo",
        BrazilianStates state = BrazilianStates.SP,
        string number = "100",
        string? complement = null,
        string zip = "12345678",
        string neighborhood = "Centro")
        => Address.Create(street, city, state, number, zip, complement, neighborhood);

    private static Cpf NewCpf(string value = "09422472997")
        => Cpf.Create(value);

    private static PersonalData NewPersonalData(
        string firstName = "Maria",
        string? lastName = "Silva",
        string nationality = "BR")
        => PersonalData.Create(firstName, lastName, nationality);
    #endregion

    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var userId = Guid.NewGuid();
        var addr = NewAddress();
        var cpf = NewCpf();
        var pd = NewPersonalData();

        var ui = UserInformation.Create(userId, addr, cpf, pd);

        Assert.Equal(userId, ui.UserId);
        Assert.Equal(addr, ui.Address);
        Assert.Equal(cpf, ui.Cpf);
        Assert.Equal(pd, ui.PersonalData);
        Assert.NotNull(ui.GatewayUsers);
        Assert.Empty(ui.GatewayUsers);
    }

    [Fact]
    public void IsReadyForPaymentOrder_ReturnsTrue_WhenAllCoreFieldsPresent()
    {
        var ui = UserInformation.Create(Guid.NewGuid(), NewAddress(), NewCpf(), NewPersonalData());
        Assert.True(ui.IsReadyForPaymentOrder());
    }

    [Fact]
    public void IsReadyForPaymentOrder_ReturnsFalse_WhenUserIdEmpty()
    {
        var ui = UserInformation.Create(Guid.Empty, NewAddress(), NewCpf(), NewPersonalData());
        Assert.False(ui.IsReadyForPaymentOrder());
    }

    // Em vez de tentar criar Address inválido dentro do teste de UserInformation (o VO já valida),
    // validamos que Address.Create lança para dados inválidos.
    [Fact]
    public void Address_Create_ShouldThrow_WhenZipInvalid_OrNeighborhoodMissing()
    {
        // zip inválido (5º parâmetro)
        Assert.Throws<ArgumentException>(() =>
            Address.Create("Rua", "Cidade", BrazilianStates.RJ, "10", "1234", null, "Centro"));

        // neighborhood em branco (7º parâmetro)
        Assert.Throws<ArgumentException>(() =>
            Address.Create("Rua", "Cidade", BrazilianStates.RJ, "10", "12345678", null, " "));
    }

    // Idem para CPF
    [Fact]
    public void Cpf_Create_ShouldThrow_WhenInvalid()
    {
        Assert.Throws<ArgumentException>(() => Cpf.Create("123")); // tamanho inválido
    }

    // Idem para PersonalData (nacionalidade obrigatória)
    [Fact]
    public void PersonalData_Create_ShouldThrow_WhenNationalityMissing()
    {
        Assert.Throws<ArgumentException>(() => PersonalData.Create("João", "Souza", " "));
    }

    [Fact]
    public void UpdateAddress_Cpf_PersonalData_ShouldReplaceValues()
    {
        var ui = UserInformation.Create(Guid.NewGuid(), NewAddress(), NewCpf(), NewPersonalData());

        var newAddr = NewAddress(street: "Rua Nova", number: "200", neighborhood: "Bairro Novo");
        var newCpf = NewCpf("58615326991");
        var newPd = NewPersonalData("Ana", "Pereira", "PT");

        ui.UpdateAddress(newAddr);
        ui.UpdateCpf(newCpf);
        ui.UpdatePersonalData(newPd);

        Assert.Equal(newAddr, ui.Address);
        Assert.Equal(newCpf, ui.Cpf);
        Assert.Equal(newPd, ui.PersonalData);
        Assert.Equal("Ana Pereira", ui.PersonalData.FullName);
    }

    [Fact]
    public void GatewayUsers_AddOrUpdate_SingleEntryPerGateway()
    {
        var ui = UserInformation.Create(Guid.NewGuid(), NewAddress(), NewCpf(), NewPersonalData());

        ui.AddOrUpdateGatewayUser(EPaymentGatway.Stripe, "cust_001");
        Assert.Single(ui.GatewayUsers);
        Assert.True(ui.TryGetGatewayUser(EPaymentGatway.Stripe, out var g1));
        Assert.NotNull(g1);
        Assert.Equal("cust_001", g1!.CustomerId);

        // Update same gateway replaces entry, count stays 1
        ui.AddOrUpdateGatewayUser(EPaymentGatway.Stripe, "cust_002");
        Assert.Single(ui.GatewayUsers);
        Assert.True(ui.TryGetGatewayUser(EPaymentGatway.Stripe, out var g2));
        Assert.Equal("cust_002", g2!.CustomerId);

        // Add another gateway
        ui.AddOrUpdateGatewayUser(EPaymentGatway.Asaas, "asaas_abc");
        Assert.Equal(2, ui.GatewayUsers.Count);
        Assert.True(ui.TryGetGatewayUser(EPaymentGatway.Asaas, out var g3));
        Assert.Equal("asaas_abc", g3!.CustomerId);
    }

    [Fact]
    public void GatewayUsers_Remove_And_TryGet_Behavior()
    {
        var ui = UserInformation.Create(Guid.NewGuid(), NewAddress(), NewCpf(), NewPersonalData());
        ui.AddOrUpdateGatewayUser(EPaymentGatway.Stripe, "cust_001");

        var removed = ui.RemoveGatewayUser(EPaymentGatway.Stripe);
        Assert.True(removed);
        Assert.False(ui.TryGetGatewayUser(EPaymentGatway.Stripe, out _));

        // Removing non-existent returns false
        Assert.False(ui.RemoveGatewayUser(EPaymentGatway.Stripe));
    }

    [Theory]
    [InlineData("inv alid")] // space
    [InlineData("áccentos")] // accent
    [InlineData("short")]    // força tamanho inválido
    public void GatewayUsers_Add_ShouldThrow_OnInvalidCustomerId(string invalid)
    {
        var ui = UserInformation.Create(Guid.NewGuid(), NewAddress(), NewCpf(), NewPersonalData());

        var value = invalid == "short" ? "aa" : invalid;

        Assert.Throws<ArgumentException>(() =>
            ui.AddOrUpdateGatewayUser(EPaymentGatway.Stripe, value));
    }
}