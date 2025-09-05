using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.SharedContext.Exceptions;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Value Object para o conteúdo (statement) de um Flashcard.
/// Garante normalização (Trim) e não-vazio.
/// </summary>
public sealed record FlashcardStatement : ValueObject
{
    private FlashcardStatement() { }
    private FlashcardStatement(string value) => Value = value;

    public string Value { get; private set; } = string.Empty;

    public static FlashcardStatement Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException("Statement é obrigatório", nameof(raw));
        var normalized = raw.Trim();
        // (Opcional) Regras futuras: tamanho máximo, markdown sanitization, etc.
        return new FlashcardStatement(normalized);
    }

    public FlashcardStatement Update(string raw)
        => Create(raw); // imutável: retorna nova instância

    public static implicit operator string(FlashcardStatement statement)
        => statement.Value;
}
