using System.Text.RegularExpressions;
using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Value Object que encapsula as quatro alternativas (A-D) de uma questão e a alternativa correta.
/// Responsável por:
/// 1. Normalizar texto (Trim + colapso de múltiplos espaços internos).
/// 2. Garantir consistência e imutabilidade.
/// 3. Fornecer métodos de verificação da resposta correta.
/// </summary>
[Owned]
public sealed record AlternativeQuestions : ValueObject
{
    /// <summary>Construtor privado exigido pelo EF Core.</summary>
    private AlternativeQuestions() { }

    /// <summary>Construtor interno usado pelas fábricas estáticas.</summary>
    private AlternativeQuestions(string a, string b, string c, string d, CorrectAlternative correct)
    {
        A = a;
        B = b;
        C = c;
        D = d;
        CorrectAnswer = correct;
    }

    /// <summary>Texto da alternativa A (normalizado).</summary>
    public string A { get; }
    /// <summary>Texto da alternativa B (normalizado).</summary>
    public string B { get; }
    /// <summary>Texto da alternativa C (normalizado).</summary>
    public string C { get; }
    /// <summary>Texto da alternativa D (normalizado).</summary>
    public string D { get; }
    /// <summary>Enum indicando qual alternativa é a correta.</summary>
    public CorrectAlternative CorrectAnswer { get; }

    /// <summary>
    /// Cria uma instância validando se todos os textos são não vazios e normalizando-os.
    /// </summary>
    /// <exception cref="ArgumentException">Se qualquer alternativa estiver vazia.</exception>
    public static AlternativeQuestions Create(
        string a,
        string b,
        string c,
        string d,
        CorrectAlternative correct)
    {
        if (string.IsNullOrWhiteSpace(a)) throw new ArgumentException("Alternative A empty", nameof(a));
        if (string.IsNullOrWhiteSpace(b)) throw new ArgumentException("Alternative B empty", nameof(b));
        if (string.IsNullOrWhiteSpace(c)) throw new ArgumentException("Alternative C empty", nameof(c));
        if (string.IsNullOrWhiteSpace(d)) throw new ArgumentException("Alternative D empty", nameof(d));

        return new(
            Normalize(a),
            Normalize(b),
            Normalize(c),
            Normalize(d),
            correct);
    }

    /// <summary>
    /// Fábrica interna para cenários de construção vazia (ex.: EF). Não deve ser usada em domínio.
    /// </summary>
    internal static AlternativeQuestions CreateEmpty()
        => new(string.Empty, string.Empty, string.Empty, string.Empty, CorrectAlternative.A);

    /// <summary>
    /// Retorna nova instância atualizada (immutability friendly).
    /// </summary>
    public AlternativeQuestions Update(
        string a,
        string b,
        string c,
        string d,
        CorrectAlternative correct)
        => Create(a, b, c, d, correct);

    /// <summary>
    /// Verifica se o enum fornecido corresponde à alternativa correta.
    /// </summary>
    public bool IsCorrect(CorrectAlternative answer)
        => answer == CorrectAnswer;

    /// <summary>
    /// Verifica se a letra passada (A, B, C ou D) representa a alternativa correta.
    /// Ignora casing e espaços.
    /// </summary>
    public bool IsCorrect(string answerLetter)
    {
        if (string.IsNullOrWhiteSpace(answerLetter)) return false;
        var upper = answerLetter.Trim().ToUpperInvariant();
        return upper switch
        {
            "A" => CorrectAnswer == CorrectAlternative.A,
            "B" => CorrectAnswer == CorrectAlternative.B,
            "C" => CorrectAnswer == CorrectAlternative.C,
            "D" => CorrectAnswer == CorrectAlternative.D,
            _ => false
        };
    }

    /// <summary>
    /// Normaliza texto: Trim + substitui qualquer sequência de whitespace interno por um único espaço.
    /// </summary>
    private static string Normalize(string input)
    {
        var trimmed = input.Trim();
        return Regex.Replace(trimmed, @"\s+", " ");
    }
}
