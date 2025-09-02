using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.SharedContext.Aggregates.Abstractions;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects;

namespace FocaAi.Domain.StudyContext.Entities;

/// <summary>
///     Representa um Flashcard de estudo, contendo uma pergunta, respostas e metadados associados.
/// </summary>
public sealed class Flashcard : Entity, IAggregateRoot
{
    #region Constructors
    private Flashcard() 
        : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create())
    {
        _images = new List<Image>();
        ExtendIdentityUser = null!;
        Statement = string.Empty;
    }

    public Flashcard(ExtendIdentityUser extendIdentityUser, string statement, string? title = null,
        LawSubject? subjectsId = null) 
        : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create())
    {
        ExtendIdentityUser = extendIdentityUser;
        userId = extendIdentityUser.Id;
        Statement = statement;
        Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        SubjectsId = subjectsId;
        _images = new List<Image>();
    }
    #endregion

    private readonly List<Image> _images;
    
    #region Properties
    public ICollection<Question> Questions { get; } = new List<Question>();
    public IReadOnlyList<Image> Images => _images.AsReadOnly();
    public ExtendIdentityUser ExtendIdentityUser { get; }
    public Guid userId { get; }
    public string Statement { get; set; }
    public string? Title { get; private set; }
    public Subjects? Subjects { get; private set; }
    public LawSubject? SubjectsId { get; private set; }
    public bool HasEmbedding { get; set; } = false;
    public DateTime? EmbeddingCreatedAt { get; set; }
    public byte[]? VectorEmbedding { get; private set; }
    #endregion

    #region Public Methods
    public void AddOrUpdateImage(string name, string url)
    {
        var image = new Image(name, url);

        var existingImage = _images.FirstOrDefault(img => img.Name == name);
        if (existingImage != null) _images.Remove(existingImage);

        _images.Add(image);
    }

    public void SetEmbedding(byte[]? bytes)
    {
        VectorEmbedding = bytes;
        HasEmbedding = true;
        EmbeddingCreatedAt = DateTime.UtcNow;
    }

    public void RemoveImage(string name)
    {
        var imageToRemove = _images.FirstOrDefault(img => img.Name == name);
        if (imageToRemove != null) _images.Remove(imageToRemove);
    }

    public void UpdateStatement(string statement)
    {
        if (string.IsNullOrWhiteSpace(statement))
            throw new ArgumentException("O statement é obrigatório", nameof(statement));
        Statement = statement.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateMeta(string? title, LawSubject? subjectsId)
    {
        Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        SubjectsId = subjectsId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddQuestion(Question question)
    {
        Questions.Add(question);
    }
    #endregion
}