using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.Entities;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions;

public sealed class Handler : IRequestHandler<Request, Response>
{
    private readonly Contracts.IRepository _repository;
    public Handler(Contracts.IRepository repository) => _repository = repository;

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (request.Items == null || request.Items.Count == 0)
            return new Response("Nenhuma questão recebida", 400);

        var created = 0;
        var skipped = 0;
        var duplicates = new List<DuplicateItem>();
        var errors = new List<ErrorItem>();

        // Pré-carrega Subjects existentes para evitar FK error em batch
        var distinctSubjects = request.Items
            .Where(i => i.SubjectsId.HasValue)
            .Select(i => Convert.ToInt32(i.SubjectsId!.Value))
            .Distinct()
            .ToList();
        var existingSubjects = await _repository.GetExistingSubjectsAsync(distinctSubjects, cancellationToken);

        foreach (var iq in request.Items)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(iq.Statement) || string.IsNullOrWhiteSpace(iq.AlternativeA) || string.IsNullOrWhiteSpace(iq.CorrectAnswer))
                {
                    errors.Add(new ErrorItem(iq.Statement, "Campos obrigatórios ausentes"));
                    continue;
                }

                var exists = await _repository.ExistsQuestionAsync(iq.Statement, iq.AlternativeA, cancellationToken);
                if (exists)
                {
                    skipped++;
                    duplicates.Add(new DuplicateItem(iq.Statement));
                    continue;
                }

                if (!Enum.TryParse<CorrectAlternative>(iq.CorrectAnswer, true, out var correct))
                {
                    errors.Add(new ErrorItem(iq.Statement, "CorrectAnswer inválido"));
                    continue;
                }

                var question = new Question(iq.Statement, iq.AlternativeA, iq.AlternativeB, iq.AlternativeC, iq.AlternativeD, correct);

                var examId = await _repository.ResolveExamIdAsync(iq.ExamId, iq.ExamName, request.DefaultExamId, request.IgnoreExamIds, request.CreateExamIfMissing, cancellationToken);
                if (examId.HasValue)
                    typeof(Question).GetProperty("ExamId")!.SetValue(question, examId.Value);
                if (iq.SubjectsId.HasValue)
                {
                    var subjId = Convert.ToInt32(iq.SubjectsId.Value);
                    if (existingSubjects.Contains(subjId))
                        typeof(Question).GetProperty("SubjectsId")!.SetValue(question, subjId);
                    else if (request.IgnoreInvalidSubjects)
                    {
                        // Ignora silently
                    }
                    else
                    {
                        errors.Add(new ErrorItem(iq.Statement, "SubjectsId inexistente"));
                        continue;
                    }
                }
                if (iq.TopicClusterId.HasValue)
                    typeof(Question).GetProperty("TopicClusterId")!.SetValue(question, iq.TopicClusterId);

                if (!request.ParseOnly)
                {
                    await _repository.AddQuestionAsync(question, cancellationToken);
                    created++;
                }
            }
            catch (Exception ex)
            {
                errors.Add(new ErrorItem(iq.Statement, ex.Message));
            }
        }

        if (!request.ParseOnly)
            await _repository.SaveAsync(cancellationToken);

        return new Response(
            imported: request.Items.Count,
            created: request.ParseOnly ? 0 : created,
            skipped: skipped,
            duplicates: duplicates.Count,
            errors: errors.Count,
            parseOnly: request.ParseOnly,
            ignoreExamIds: request.IgnoreExamIds,
            defaultExamId: request.DefaultExamId,
            createExamIfMissing: request.CreateExamIfMissing,
            ignoreInvalidSubjects: request.IgnoreInvalidSubjects,
            errorDetails: errors,
            duplicateDetails: duplicates,
            message: request.ParseOnly ? "Parse executado" : "Importação concluída"
        );
    }
}
