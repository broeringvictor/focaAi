using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects;

namespace FocaAi.Domain.StudyContext.Entities;

/// <summary>
///     Representa um FlashCard de estudo, contendo uma pergunta, respostas e metadados associados.
/// </summary>
public class FlashCard : Entity
{
    // A lista nunca deve ser nula, apenas vazia. 
    private readonly List<Image> _images;

    /// <summary>
    ///     Construtor protegido para uso do Entity Framework.
    /// </summary>
    protected FlashCard()
    {
        // Garantir que o objeto esteja sempre em um estado válido. ---
        _images = new List<Image>();
        ExtendIdentityUser = null!;
        Statement = string.Empty;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    /// <summary>
    ///     Cria uma nova instância de um FlashCard.
    /// </summary>
    /// <param name="extendIdentityUser">O usuário proprietário do FlashCard.</param>
    /// <param name="statement">O enunciado/pergunta do FlashCard.</param>
    public FlashCard(ExtendIdentityUser extendIdentityUser, string statement, string? title = null,
        LawSubject? subjectsId = null)
    {
        ExtendIdentityUser = extendIdentityUser;
        UserId = extendIdentityUser.Id;
        Statement = statement;
        Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        SubjectsId = subjectsId;
        _images = new List<Image>();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    /// <summary>
    ///     Relacionamento Many-to-Many: Um FlashCard pode estar associado a várias questões.
    /// </summary>
    public ICollection<Question> Questions { get; } = new List<Question>();


    /// <summary>
    ///     Obtém uma lista somente leitura contendo as imagens associadas ao FlashCard.
    ///     A exposição como IReadOnlyList é uma excelente prática de encapsulamento.
    /// </summary>
    public IReadOnlyList<Image> Images => _images.AsReadOnly(); // .AsReadOnly() é opcional mas reforça a intenção.

    /// <summary>
    ///     Obtém o usuário proprietário deste FlashCard.
    /// </summary>
    public ExtendIdentityUser ExtendIdentityUser { get; private set; }

    public long UserId { get; private set; }

    public string Statement { get; set; }

    /// <summary>
    ///     Título curto descritivo do FlashCard.
    /// </summary>
    public string? Title { get; private set; }

    /// <summary>
    ///     Área do Direito (Subjects) opcional vinculada a este FlashCard.
    /// </summary>
    public Subjects? Subjects { get; private set; }

    public LawSubject? SubjectsId { get; private set; }

    /// <summary>
    ///     Data e hora em que o FlashCard foi criado.
    /// </summary>
    public DateTime CreatedAt { get; }

    /// <summary>
    ///     Data e hora da última atualização do FlashCard.
    /// </summary>
    public DateTime UpdatedAt { get; private set; }
    
    public bool HasEmbedding { get; set; } = false;
    
   
    public DateTime? EmbeddingCreatedAt { get; set; }

    public byte[]? VectorEmbedding { get; private set; }
    


    
    /// <summary>
    ///     Adiciona uma nova imagem ou atualiza uma existente com o mesmo nome.
    /// </summary>
    /// <param name="name">O nome ou identificador da imagem (ex: "principal").</param>
    /// <param name="url">A URL completa da imagem.</param>
    public void AddOrUpdateImage(string name, string url)
    {
        // Com a garantia de que _images nunca é nulo, não precisamos de verificações.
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


    /// <summary>
    ///     Remove uma imagem do FlashCard com base no seu nome.
    /// </summary>
    /// <param name="name">O nome da imagem a ser removida.</param>
    public void RemoveImage(string name)
    {
        // Também seguro de usar sem verificação de nulo.
        var imageToRemove = _images.FirstOrDefault(img => img.Name == name);
        if (imageToRemove != null) _images.Remove(imageToRemove);
    }

    /// <summary>
    ///     Atualiza o enunciado/pergunta (markdown) do FlashCard.
    /// </summary>
    /// <param name="statement">Novo conteúdo em markdown.</param>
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
}