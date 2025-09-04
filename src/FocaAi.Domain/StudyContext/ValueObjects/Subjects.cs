using System;
using System.Collections.Generic;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Representa uma matéria (Subject) de estudo do Direito como um Objeto de Valor imutável.
/// </summary>
/// <remarks>
/// <para>
/// Esta classe garante a integridade referencial de uma matéria, evitando o uso de strings
/// avulsas e erros de digitação. A identidade de um <c>Subject</c> é definida pelo seu valor
/// (ex: <see cref="LawSubject.DIREITO_PENAL"/>), não por uma referência de objeto.
/// </para>
/// <para>
/// <strong>Regras de Domínio:</strong>
/// <list type="bullet">
///     <item>A criação de novas matérias não é permitida dinamicamente; elas são pré-definidas no enum <see cref="LawSubject"/>.</item>
///     <item>A classe é imutável. Métodos como <c>Update</c> retornam uma nova instância em vez de modificar a atual.</item>
/// </list>
/// </para>
/// <para>
/// <strong>Boas Práticas e Integração:</strong>
/// <list type="bullet">
///     <item>Para persistência (banco de dados) ou em DTOs, use o código estável obtido via <see cref="GetCode()"/>.</item>
///     <item>Para reidratar o objeto, use os métodos de fábrica como <see cref="Subject.Create(string)"/> ou <see cref="Subject.TryCreate(string, out Subject)"/>.</item>
///     <item>Evite expor o enum <see cref="LawSubject"/> em camadas externas (UI, API) para manter um baixo acoplamento.</item>
/// </list>
/// </para>
/// </remarks>
/// <example>
/// <strong>Uso Básico:</strong>
/// <code>
/// // Criando a partir de um código estável (string)
/// var materia = Subject.Create("DIREITO_PENAL");
/// 
/// // Validando um código antes de usar
/// if (Subject.IsValidCode(codigoRecebido))
/// {
///     var outraMateria = Subject.Create(codigoRecebido);
/// }
/// 
/// // Obtendo o código para salvar
/// string codigoParaSalvar = materia.GetCode();
/// 
/// // Comparando com o enum de forma segura
/// if (materia.Is(LawSubject.DIREITO_PENAL))
/// {
///     // Lógica específica para Direito Penal...
/// }
/// </code>
/// </example>
/// <exception cref="ArgumentException">
/// Lançada pelos métodos <see cref="Parse(string)"/> ou <see cref="Create(string)"/> quando um código inválido ou nulo é fornecido.
/// </exception>
public sealed record Subject : ValueObject
{
    #region Constructors

    private Subject() { }

    private Subject(LawSubject subjectsId)
    {
        SubjectsId = subjectsId;
    }

    #endregion

    #region Factories

    public static Subject Create(LawSubject subjectsId)
        => new(subjectsId);

    // Cria a partir do código estável (case-insensitive)
    public static Subject Create(string code)
        => Parse(code);

    // Tenta criar a partir do código estável (case-insensitive)
    public static bool TryCreate(string code, out Subject subject)
    {
        if (TryParseCode(code, out var parsed))
        {
            subject = new Subject(parsed);
            return true;
        }

        subject = default!;
        return false;
    }

    // Faz o parse do código estável ou lança exceção
    public static Subject Parse(string code)
        => new(ParseCode(code));

    #endregion

    #region Properties

    /// <summary>
    /// Enumeration value representing the subject domain. User never creates new "areas";
    /// they only reference one of the predefined LawSubject values by stable code.
    /// Nullable to support optional owned navigation in EF Core.
    /// </summary>
    public LawSubject? SubjectsId { get; private set; }

    // Discriminador não-nulo para permitir que EF detecte existência da owned entity sem warning.
    public int Presence { get; private set; } = 1;

    #endregion

    #region Public Methods

    public Subject Update(LawSubject subjectsId)
        => this with { SubjectsId = subjectsId };

    // Atualiza a partir do código estável
    public Subject Update(string code)
        => this with { SubjectsId = ParseCode(code) };

    // Retorna o código estável para persistência/integração
    public string GetCode()
    {
        if (!SubjectsId.HasValue)
            throw new InvalidOperationException("Subject sem valor não possui código.");
        return EnumToCode[SubjectsId.Value];
    }

    // Converte código estável em enum (case-insensitive) + aceita opcionalmente o valor numérico subjacente.
    /// <summary>
    /// Tenta converter um código estável (ex: "FILOSOFIA_DO_DIREITO") ou, opcionalmente,
    /// o valor numérico subjacente do enum (ex: "14") em <see cref="LawSubject"/>.
    /// RECOMENDAÇÃO: Persistir SEMPRE o código textual (GetCode()) no banco.
    /// A aceitação de número é apenas conveniência para entrada flexível.
    /// </summary>
    public static bool TryParseCode(string code, out LawSubject result)
    {
        var normalized = NormalizeCode(code);

        if (CodeToEnum.TryGetValue(normalized, out result))
            return true;

        // Aceita número subjacente (entrada flexível), porém não deve ser persistido.
        if (int.TryParse(normalized, out var intValue) && Enum.IsDefined(typeof(LawSubject), intValue))
        {
            result = (LawSubject)intValue;
            return true;
        }

        result = default;
        return false;
    }

    /// <summary>
    /// Returns true if this Subject matches the provided LawSubject.
    /// </summary>
    public bool Is(LawSubject other) => SubjectsId.HasValue && SubjectsId.Value == other;

    /// <summary>
    /// Returns true if the supplied stable code is valid (case-insensitive).
    /// </summary>
    public static bool IsValidCode(string? code) => TryParseCode(code ?? string.Empty, out _);

    public override string ToString() => SubjectsId.HasValue ? GetCode() : string.Empty;

    public static LawSubject ParseCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Subject code cannot be null or empty.", nameof(code));

        return TryParseCode(code, out var value)
            ? value
            : throw new ArgumentException(
                $"Invalid LawSubject code: '{code}'. Valid codes: {string.Join(", ", AllCodes)}.",
                nameof(code));
    }

    #endregion

    #region Private Static Mapping

    // Mapeamento de código estável <-> enum
    // Observação: ajuste os códigos conforme necessidade de integração;
    // por padrão, aqui usamos códigos equivalentes aos nomes atuais do enum.
    private static readonly IReadOnlyDictionary<LawSubject, string> EnumToCode =
        new Dictionary<LawSubject, string>
        {
            { LawSubject.DIREITO_ADMINISTRATIVO, "DIREITO_ADMINISTRATIVO" },
            { LawSubject.DIREITO_AMBIENTAL, "DIREITO_AMBIENTAL" },
            { LawSubject.DIREITO_CIVIL, "DIREITO_CIVIL" },
            { LawSubject.DIREITO_CONSTITUCIONAL, "DIREITO_CONSTITUCIONAL" },
            { LawSubject.DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE, "DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE" },
            { LawSubject.DIREITO_DO_CONSUMIDOR, "DIREITO_DO_CONSUMIDOR" },
            { LawSubject.DIREITO_DO_TRABALHO, "DIREITO_DO_TRABALHO" },
            { LawSubject.DIREITO_EMPRESARIAL, "DIREITO_EMPRESARIAL" },
            { LawSubject.DIREITO_INTERNACIONAL, "DIREITO_INTERNACIONAL" },
            { LawSubject.DIREITO_TRIBUTARIO, "DIREITO_TRIBUTARIO" },
            { LawSubject.DIREITO_PENAL, "DIREITO_PENAL" },
            { LawSubject.DIREITOS_HUMANOS, "DIREITOS_HUMANOS" },
            { LawSubject.ETICA, "ETICA" },
            { LawSubject.FILOSOFIA_DO_DIREITO, "FILOSOFIA_DO_DIREITO" },
            { LawSubject.PROCESSO_CIVIL, "PROCESSO_CIVIL" },
            { LawSubject.PROCESSO_DO_TRABALHO, "PROCESSO_DO_TRABALHO" },
            { LawSubject.PROCESSO_PENAL, "PROCESSO_PENAL" },
            { LawSubject.DIREITO_FINANCEIRO, "DIREITO_FINANCEIRO" },
            { LawSubject.DIREITO_ELEITORAL, "DIREITO_ELEITORAL" },
            { LawSubject.DIREITO_PREVIDENCIARIO, "DIREITO_PREVIDENCIARIO" }
        };

    private static readonly IReadOnlyDictionary<string, LawSubject> CodeToEnum =
        new Dictionary<string, LawSubject>(StringComparer.OrdinalIgnoreCase)
        {
            { "DIREITO_ADMINISTRATIVO", LawSubject.DIREITO_ADMINISTRATIVO },
            { "DIREITO_AMBIENTAL", LawSubject.DIREITO_AMBIENTAL },
            { "DIREITO_CIVIL", LawSubject.DIREITO_CIVIL },
            { "DIREITO_CONSTITUCIONAL", LawSubject.DIREITO_CONSTITUCIONAL },
            { "DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE", LawSubject.DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE },
            { "DIREITO_DO_CONSUMIDOR", LawSubject.DIREITO_DO_CONSUMIDOR },
            { "DIREITO_DO_TRABALHO", LawSubject.DIREITO_DO_TRABALHO },
            { "DIREITO_EMPRESARIAL", LawSubject.DIREITO_EMPRESARIAL },
            { "DIREITO_INTERNACIONAL", LawSubject.DIREITO_INTERNACIONAL },
            { "DIREITO_TRIBUTARIO", LawSubject.DIREITO_TRIBUTARIO },
            { "DIREITO_PENAL", LawSubject.DIREITO_PENAL },
            { "DIREITOS_HUMANOS", LawSubject.DIREITOS_HUMANOS },
            { "ETICA", LawSubject.ETICA },
            { "FILOSOFIA_DO_DIREITO", LawSubject.FILOSOFIA_DO_DIREITO },
            { "PROCESSO_CIVIL", LawSubject.PROCESSO_CIVIL },
            { "PROCESSO_DO_TRABALHO", LawSubject.PROCESSO_DO_TRABALHO },
            { "PROCESSO_PENAL", LawSubject.PROCESSO_PENAL },
            { "DIREITO_FINANCEIRO", LawSubject.DIREITO_FINANCEIRO },
            { "DIREITO_ELEITORAL", LawSubject.DIREITO_ELEITORAL },
            { "DIREITO_PREVIDENCIARIO", LawSubject.DIREITO_PREVIDENCIARIO }
        };

    #endregion

    #region Exposed Collections

    /// <summary>
    /// Lista somente-leitura de todos os códigos estáveis válidos (mesma ordem de EnumToCode).
    /// Útil para popular dropdowns / validação em UI.
    /// </summary>
    public static IReadOnlyCollection<string> AllCodes { get; } =
        // Populate from EnumToCode values (stable codes)
        Array.AsReadOnly(EnumToCode.Values.ToArray());

    #endregion

    #region Private Helpers
    private static string NormalizeCode(string? code) => (code ?? string.Empty).Trim();
    #endregion
}