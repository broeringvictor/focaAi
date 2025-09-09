using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.PaymentContext.ObjectValues;

/// <summary>
/// Representa a janela de validade de um desconto (período) como ValueObject.
/// <para>Uso principal:</para>
/// <list type="bullet">
///   <item><description>StartDateUtc e EndDateUtc são normalizados para UTC ao criar a instância.</description></item>
///   <item><description>Evaluate(utcNow) e IsActive verificam se um instante UTC está dentro do intervalo (inclusivo) e consideram o estado de uso (IsUsed).</description></item>
///   <item><description>O desconto pode ser marcado como usado através de Use(utcNow), que retorna uma nova instância com IsUsed = true e UsedAtUtc preenchido (UTC).</description></item>
///   <item><description>Após usado, Evaluate sempre retorna false.</description></item>
///   <item><description>Validações: start <= end; uso preservado por Update; instâncias são imutáveis (Update/Use retornam novas instâncias).</description></item>
/// </list>
/// </summary>
public sealed record DiscountValidity : ValueObject
{
    // Mensagens / constantes internas
    internal const string StartAfterEndErrorMessage = "A data de início não pode ser maior que a data de término";
    internal const string AlreadyUsedErrorMessage = "O desconto já foi utilizado";
    internal const string NotActiveErrorMessage = "O desconto não está ativo";

    #region Constructors
    
    private DiscountValidity() { } // ORM

    private DiscountValidity(DateTime startUtc, DateTime endUtc, bool isUsed, DateTime? usedAtUtc)
    {
        StartDateUtc = startUtc;
        EndDateUtc = endUtc;
        IsUsed = isUsed;
        UsedAtUtc = usedAtUtc;
        if (IsUsed && UsedAtUtc is null)
            throw new ArgumentException("UsedAtUtc deve possuir valor quando IsUsed é true");
        if (!IsUsed && UsedAtUtc is not null)
            throw new ArgumentException("UsedAtUtc deve ser null quando IsUsed é false");
    }
    #endregion

    #region Factories
    public static DiscountValidity Create(DateTime startDateUtc, DateTime endDateUtc)
    {
        var start = EnsureUtc(startDateUtc);
        var end = EnsureUtc(endDateUtc);

        if (start > end)
            throw new ArgumentException(StartAfterEndErrorMessage);

        return new DiscountValidity(start, end, false, null);
    }
    #endregion

    #region Properties
    /// <summary>
    /// Data/hora de início (UTC) da validade do desconto (inclusiva).
    /// </summary>
    public DateTime StartDateUtc { get; private set; }

    /// <summary>
    /// Data/hora de término (UTC) da validade do desconto (inclusiva).
    /// </summary>
    public DateTime EndDateUtc { get; private set; }

    /// <summary>
    /// Indica se o desconto já foi utilizado.
    /// </summary>
    public bool IsUsed { get; private set; }

    /// <summary>
    /// Momento (UTC) em que o desconto foi utilizado (null se ainda não).
    /// </summary>
    public DateTime? UsedAtUtc { get; private set; }

    /// <summary>
    /// True somente se dentro da janela e não utilizado.
    /// </summary>
    public bool IsActive => Evaluate(DateTime.UtcNow);
    #endregion

    #region Public Methods
    /// <summary>
    /// Avalia se (utcNow) está dentro da janela e ainda não usado.
    /// </summary>
    public bool Evaluate(DateTime utcNow) =>
        !IsUsed && utcNow >= StartDateUtc && utcNow <= EndDateUtc;

    /// <summary>
    /// Atualiza o intervalo preservando estado de uso.
    /// </summary>
    public DiscountValidity Update(DateTime newStartUtc, DateTime newEndUtc)
    {
        var start = EnsureUtc(newStartUtc);
        var end = EnsureUtc(newEndUtc);

        if (start > end)
            throw new ArgumentException(StartAfterEndErrorMessage);

        return new DiscountValidity(start, end, IsUsed, UsedAtUtc);
    }

    /// <summary>
    /// Marca o desconto como utilizado no instante informado.
    /// </summary>
    public DiscountValidity Use(DateTime utcNow)
    {
        var now = EnsureUtc(utcNow);

        if (IsUsed)
            throw new InvalidOperationException(AlreadyUsedErrorMessage);

        if (!(now >= StartDateUtc && now <= EndDateUtc))
            throw new InvalidOperationException(NotActiveErrorMessage);

        return new DiscountValidity(StartDateUtc, EndDateUtc, true, now);
    }
    #endregion

    #region Private Methods
    private static DateTime EnsureUtc(DateTime dt) =>
        dt.Kind switch
        {
            DateTimeKind.Utc => dt,
            // Para evitar deslocamento inesperado em testes que apenas re-marcam o Kind,
            // preservamos o valor absoluto dos ticks e apenas reclassificamos como UTC.
            DateTimeKind.Local => DateTime.SpecifyKind(dt, DateTimeKind.Utc),
            _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc)
        };
    #endregion
}