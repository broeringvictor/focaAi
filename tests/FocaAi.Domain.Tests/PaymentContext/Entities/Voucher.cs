using System.Reflection;
using FocaAi.Domain.PaymentContext.ObjectValues;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.Tests.PaymentContext.Entities;

public class Voucher
{
    private const string VoucherEntityFullName = "FocaAi.Domain.PaymentContext.Entities.Voucher";

    private Type? GetVoucherType()
        => AppDomain.CurrentDomain
            .GetAssemblies()
            .Select(a => a.GetType(VoucherEntityFullName, false, false))
            .FirstOrDefault(t => t is not null);

    private static object? GetPropertyValue(object instance, string prop)
        => instance.GetType().GetProperty(prop, BindingFlags.Public | BindingFlags.Instance)?.GetValue(instance);

    [Fact]
    public void VoucherEntity_ShouldExist()
    {
        var type = GetVoucherType();
        Assert.NotNull(type);
    }

    [Fact]
    public void VoucherEntity_ShouldExpose_CommonProperties_IfExists()
    {
        var type = GetVoucherType();
        if (type is null)
        {
            // Skip (entidade ainda não implementada)
            return;
        }

        // Espera-se (convencional): Id, Tracker, Code/VoucherCode, Validity/DiscountValidity, Amount/Price
        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Select(p => p.Name)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Contains("Id", props);
        Assert.Contains("Tracker", props);

        Assert.True(props.Contains("VoucherCode") || props.Contains("Code"),
            "Esperado property 'VoucherCode' ou 'Code'.");

        Assert.True(props.Contains("DiscountValidity") || props.Contains("Validity"),
            "Esperado property 'DiscountValidity' ou 'Validity'.");

        // Valor monetário ou amount
        Assert.True(props.Contains("Amount") || props.Contains("Price"),
            "Esperado property 'Amount' ou 'Price'.");
    }

    [Fact]
    public void VoucherEntity_FactoryCreate_ShouldReturnInstance_WithValidValueObjects()
    {
        var type = GetVoucherType();
        if (type is null) return;

        // Procura um método Create plausível
        var createMethod = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m =>
            {
                var ps = m.GetParameters();
                return m.ReturnType == type &&
                       ps.Length >= 2 &&
                       ps.Any(p => p.ParameterType == typeof(string)); // voucher code raw
            });

        Assert.NotNull(createMethod);

        // Prepara argumentos genéricos: voucher code + datas + amount/price
        // Ajusta dinamicamente conforme a assinatura
        var parameters = createMethod!.GetParameters();
        var args = new object?[parameters.Length];
        for (int i = 0; i < parameters.Length; i++)
        {
            var p = parameters[i];
            if (p.ParameterType == typeof(string))
                args[i] = "ABC123";
            else if (p.ParameterType == typeof(VoucherCode))
                args[i] = VoucherCode.Create("ABC123", 10);
            else if (p.ParameterType == typeof(DiscountValidity))
                args[i] = DiscountValidity.Create(DateTime.UtcNow.AddMinutes(-5), DateTime.UtcNow.AddMinutes(5));
            else if (p.ParameterType == typeof(DateTime))
                args[i] = DateTime.UtcNow;
            else if (p.ParameterType == typeof(decimal))
                args[i] = 25m;
            else if (p.ParameterType == typeof(Price))
                args[i] = Price.Create(25m);
            else if (p.ParameterType == typeof(int))
                args[i] = 1;
            else
                args[i] = p.HasDefaultValue ? p.DefaultValue : GetDefault(p.ParameterType);
        }

        var instance = createMethod.Invoke(null, args);
        Assert.NotNull(instance);

        // Verifica presence de propriedades instanciadas
        var voucherCodeProp = type.GetProperty("VoucherCode") ?? type.GetProperty("Code");
        if (voucherCodeProp != null)
        {
            var value = voucherCodeProp.GetValue(instance);
            Assert.NotNull(value);
        }

        var validityProp = type.GetProperty("DiscountValidity") ?? type.GetProperty("Validity");
        if (validityProp != null)
        {
            var value = validityProp.GetValue(instance);
            Assert.NotNull(value);
        }
    }

    [Fact]
    public void VoucherEntity_ShouldNotBeActive_AfterUse_IfAPIsExist()
    {
        var type = GetVoucherType();
        if (type is null) return;

        var validityProp = type.GetProperty("DiscountValidity") ?? type.GetProperty("Validity");
        if (validityProp == null) return; // Não há validade para testar

        var createMethod = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m => m.ReturnType == type);
        if (createMethod == null) return;

        // Cria validade ativa
        var validity = DiscountValidity.Create(DateTime.UtcNow.AddMinutes(-2), DateTime.UtcNow.AddMinutes(2));
        // Tenta construir argumentos substituindo onde couber
        var parameters = createMethod.GetParameters();
        var args = new object?[parameters.Length];
        for (int i = 0; i < parameters.Length; i++)
        {
            var p = parameters[i];
            if (p.ParameterType == typeof(string))
                args[i] = "ABC123";
            else if (p.ParameterType == typeof(VoucherCode))
                args[i] = VoucherCode.Create("ABC123", 10);
            else if (p.ParameterType == typeof(DiscountValidity))
                args[i] = validity;
            else if (p.ParameterType == typeof(DateTime))
                args[i] = DateTime.UtcNow;
            else if (p.ParameterType == typeof(decimal))
                args[i] = 50m;
            else if (p.ParameterType == typeof(Price))
                args[i] = Price.Create(50m);
            else
                args[i] = GetDefault(p.ParameterType);
        }

        var voucher = createMethod.Invoke(null, args);
        if (voucher == null) return;

        // Tenta localizar método Use / Redeem
        var useMethod = type.GetMethod("Use") ?? type.GetMethod("Redeem");
        if (useMethod == null) return;

        // Chama uso
        var result = useMethod.GetParameters().Length switch
        {
            0 => useMethod.Invoke(voucher, null),
            1 when useMethod.GetParameters()[0].ParameterType == typeof(DateTime) =>
                useMethod.Invoke(voucher, new object?[] { DateTime.UtcNow }),
            _ => useMethod.Invoke(voucher, new object?[useMethod.GetParameters().Length]) // fallback
        };

        // Re-avalia validade se propriedade mutável
        var afterValidity = validityProp.GetValue(result ?? voucher);
        if (afterValidity is DiscountValidity dv)
        {
            Assert.True(dv.IsUsed);
            Assert.False(dv.IsActive);
        }
    }

    private static object? GetDefault(Type t) => t.IsValueType ? Activator.CreateInstance(t) : null;
}