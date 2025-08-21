namespace FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions;

/// <summary>
///     Resposta da importação de questões.
/// </summary>
public class Response : SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    public Response(
        int imported,
        int created,
        int skipped,
        int duplicates,
        int errors,
        bool parseOnly,
        bool ignoreExamIds,
        int? defaultExamId,
        bool createExamIfMissing,
        bool ignoreInvalidSubjects,
        List<ErrorItem>? errorDetails,
        List<DuplicateItem>? duplicateDetails,
        string? message = null)
    {
        Imported = imported;
        Created = created;
        Skipped = skipped;
        Duplicates = duplicates;
        Errors = errors;
        ParseOnly = parseOnly;
        IgnoreExamIds = ignoreExamIds;
        DefaultExamId = defaultExamId;
        CreateExamIfMissing = createExamIfMissing;
        IgnoreInvalidSubjects = ignoreInvalidSubjects;
        ErrorDetails = errorDetails ?? new List<ErrorItem>();
        DuplicateDetails = duplicateDetails ?? new List<DuplicateItem>();
        Message = message ?? string.Empty;
        StatusCode = 200;
    }

    public int Imported { get; set; }
    public int Created { get; set; }
    public int Skipped { get; set; }
    public int Duplicates { get; set; }
    public int Errors { get; set; }
    public bool ParseOnly { get; set; }
    public bool IgnoreExamIds { get; set; }
    public int? DefaultExamId { get; set; }
    public bool CreateExamIfMissing { get; set; }
    public bool IgnoreInvalidSubjects { get; set; }
    public List<ErrorItem> ErrorDetails { get; set; } = new();
    public List<DuplicateItem> DuplicateDetails { get; set; } = new();
}

/// <summary>
///     Item de erro de importação.
/// </summary>
public sealed record ErrorItem(string Statement, string Reason);

/// <summary>
///     Item duplicado.
/// </summary>
public sealed record DuplicateItem(string Statement);