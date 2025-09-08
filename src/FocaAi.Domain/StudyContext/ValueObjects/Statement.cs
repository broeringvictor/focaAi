using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.SharedContext.Exceptions;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Value Object para o conteúdo (statement) de um Flashcard.
/// Garante normalização (Trim) e não-vazio.
/// </summary>
public sealed record Statement : ValueObject
{
    private Statement() { }
    private Statement(string value) => Value = value;

    public string Value { get; private set; } = string.Empty;

    public static Statement Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException("Statement é obrigatório", nameof(raw));
        var normalized = raw.Trim();
        // (Opcional) Regras futuras: tamanho máximo, markdown sanitization, etc.
        return new Statement(normalized);
    }

    public Statement Update(string raw)
        => Create(raw); // imutável: retorna nova instância

    public static implicit operator string(Statement statement)
        => statement.Value;
}
