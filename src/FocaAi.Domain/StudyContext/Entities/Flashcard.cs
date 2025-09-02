using System; // added
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.SharedContext.Aggregates.Abstractions;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.SharedContext.Abstractions; // added for IDateTimeProvider
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects; // added for Subject VO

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
        CreatedAt = Tracker.CreatedAtUtc;
        UpdatedAt = Tracker.UpdatedAtUtc;
    }

    // Backwards-compatible signature: still receives LawSubject? but now translated to Subject VO
    public Flashcard(ExtendIdentityUser extendIdentityUser, string statement, string? title = null,
        LawSubject? subjectsId = null) 
        : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create())
    {
        ExtendIdentityUser = extendIdentityUser;
        userId = extendIdentityUser.Id;
        Statement = statement;
        Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        Subject = subjectsId.HasValue ? Subject.Create(subjectsId.Value) : null;
        _images = new List<Image>();
        CreatedAt = Tracker.CreatedAtUtc;
        UpdatedAt = Tracker.UpdatedAtUtc;
    }

    // New convenience overload accepting Subject VO directly
    public Flashcard(ExtendIdentityUser extendIdentityUser, string statement, Subject? subject, string? title = null)
        : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create())
    {
        ExtendIdentityUser = extendIdentityUser;
        userId = extendIdentityUser.Id;
        Statement = statement;
        Title = string.IsNullOrWhiteSpace(title) ? null : title?.Trim();
        Subject = subject;
        _images = new List<Image>();
        CreatedAt = Tracker.CreatedAtUtc;
        UpdatedAt = Tracker.UpdatedAtUtc;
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
    // Replaced legacy Subjects entity + SubjectsId enum with Subject value object
    public Subject? Subject { get; private set; }
    public LawSubject? SubjectsId => Subject?.SubjectsId; // restored compatibility
    public LawSubject? SubjectEnum => Subject?.SubjectsId; // keep renamed alias for future use
    public bool HasEmbedding { get; set; } = false;
    public DateTime? EmbeddingCreatedAt { get; set; }
    public byte[]? VectorEmbedding { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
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

    public void UpdateStatement(string statement, IDateTimeProvider dateTimeProvider)
    {
        if (string.IsNullOrWhiteSpace(statement))
            throw new ArgumentException("O statement é obrigatório", nameof(statement));
        Statement = statement.Trim();
        Tracker.Update(dateTimeProvider);
        UpdatedAt = Tracker.UpdatedAtUtc;
    }

    // Updated to work with Subject VO via enum value
    public void UpdateMeta(string? title, LawSubject? subjectsId, IDateTimeProvider dateTimeProvider)
    {
        Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        Subject = subjectsId.HasValue ? Subject.Create(subjectsId.Value) : null;
        Tracker.Update(dateTimeProvider);
        UpdatedAt = Tracker.UpdatedAtUtc;
    }

    // Overload accepting stable code string
    public void UpdateMeta(string? title, string? subjectCode, IDateTimeProvider dateTimeProvider)
    {
        Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        Subject = string.IsNullOrWhiteSpace(subjectCode) ? null : Subject.Create(subjectCode!);
        Tracker.Update(dateTimeProvider);
        UpdatedAt = Tracker.UpdatedAtUtc;
    }

    // Overload accepting Subject VO directly
    public void UpdateMeta(string? title, Subject? subject, IDateTimeProvider dateTimeProvider)
    {
        Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        Subject = subject;
        Tracker.Update(dateTimeProvider);
        UpdatedAt = Tracker.UpdatedAtUtc;
    }

    public void AddQuestion(Question question)
    {
        Questions.Add(question);
    }
    #endregion
}