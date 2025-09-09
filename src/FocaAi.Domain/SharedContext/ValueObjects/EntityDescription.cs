using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.SharedContext.ValueObjects;

/// <summary>
/// Metadados descritivos para entidades.
/// <para>Uso principal:</para>
/// <list type="bullet">
///   <item><description>Title é obrigatório e normalizado (Trim) — identifica o item em listagens.</description></item>
///   <item><description>Description e Note são opcionais; quando vazias/whitespace são normalizadas para null.</description></item>
///   <item><description>Fornecido via EntityDescription.Create(...) e atualizado via Update(...).</description></item>
///   <item><description>Imutável: Update retorna nova instância validada.</description></item>
/// </list>
/// </summary>
public sealed record EntityDescription : ValueObject
{
    private const string TitleRequiredErrorMessage = "O título é obrigatório";
    private const int TitleMaxLength = 150;
    private const int DescriptionMaxLength = 500;
    private const int NoteMaxLength = 500;
    private const string TitleTooLongMessage = "O título excede o tamanho máximo de 150 caracteres";
    private const string DescriptionTooLongMessage = "A descrição excede o tamanho máximo de 500 caracteres";
    private const string NoteTooLongMessage = "A observação excede o tamanho máximo de 500 caracteres";

    #region Constructors
    private EntityDescription() { } // ORM
    private EntityDescription(string title, string? description, string? note)
    {
        Title = title;
        Description = description;
        Note = note;
    }
    #endregion

    #region Factories
    public static EntityDescription Create(string title, string? description, string? note)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(TitleRequiredErrorMessage, nameof(title));

        var normalizedTitle = title.Trim();
        if (normalizedTitle.Length > TitleMaxLength)
            throw new ArgumentException(TitleTooLongMessage, nameof(title));

        var normalizedDescription = NormalizeOptional(description);
        if (normalizedDescription is not null && normalizedDescription.Length > DescriptionMaxLength)
            throw new ArgumentException(DescriptionTooLongMessage, nameof(description));

        var normalizedNote = NormalizeOptional(note);
        if (normalizedNote is not null && normalizedNote.Length > NoteMaxLength)
            throw new ArgumentException(NoteTooLongMessage, nameof(note));

        return new EntityDescription(
            normalizedTitle,
            normalizedDescription,
            normalizedNote);
    }
    #endregion

    #region Properties
    /// <summary>
    /// Título curto do item (ex.: nome da promoção). Obrigatório. Usado em listagens e identificação.
    /// </summary>
    [Required(ErrorMessage = TitleRequiredErrorMessage)]
    [MaxLength(TitleMaxLength, ErrorMessage = TitleTooLongMessage)]
    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// Texto descritivo para o usuário final. Opcional; normalizado (Trim) e null se vazio.
    /// </summary>
    [MaxLength(DescriptionMaxLength, ErrorMessage = DescriptionTooLongMessage)]
    public string? Description { get; private set; }

    /// <summary>
    /// Observação interna / anotação administrativa. Opcional; normalizada (Trim) e null se vazia.
    /// </summary>
    [MaxLength(NoteMaxLength, ErrorMessage = NoteTooLongMessage)]
    public string? Note { get; private set; }
    #endregion

    #region Public Methods
    /// <summary>
    /// Atualiza todos os campos retornando nova instância validada.
    /// </summary>
    public EntityDescription Update(string title, string? description, string? note)
        => Create(title, description, note);

    /// <summary>
    /// Atualiza apenas o título (preserva Description e Note).
    /// </summary>
    public EntityDescription UpdateTitle(string title)
        => Create(title, Description, Note);

    /// <summary>
    /// Atualiza apenas a Description (preserva Title e Note).
    /// </summary>
    public EntityDescription UpdateDescription(string? description)
        => Create(Title, description, Note);

    /// <summary>
    /// Atualiza apenas a Note (preserva Title e Description).
    /// </summary>
    public EntityDescription UpdateNote(string? note)
        => Create(Title, Description, note);
    #endregion

    #region Private Methods
    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    #endregion
}