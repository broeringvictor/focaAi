using FocaAi.Application.StudyContext.Questions.ImportQuestions.Contracts;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.SharedContext.Abstractions;
using MediatR;

namespace FocaAi.Application.StudyContext.Questions.ImportQuestions;

public sealed class Handler : IRequestHandler<Command, Response>
{
    private readonly IRepository _repository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public Handler(IRepository repository, IDateTimeProvider dateTimeProvider)
    {
        _repository = repository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        if (command.Items == null || command.Items.Count == 0)
            return new Response("Nenhuma questão recebida", 400);

        var created = 0;
        var skipped = 0;
        var duplicates = new List<DuplicateItem>();
        var errors = new List<ErrorItem>();

        var distinctSubjects = command.Items
            .Where(i => i.SubjectsId.HasValue)
            .Select(i => i.SubjectsId!.Value)
            .Distinct()
            .ToList();
        var existingSubjects = await _repository.GetExistingSubjectsAsync(distinctSubjects, cancellationToken);

        foreach (var iq in command.Items)
            try
            {
                if (string.IsNullOrWhiteSpace(iq.Statement) || string.IsNullOrWhiteSpace(iq.AlternativeA) ||
                    string.IsNullOrWhiteSpace(iq.CorrectAnswer))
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

                var question = new Question(iq.Statement, iq.AlternativeA, iq.AlternativeB, iq.AlternativeC,
                    iq.AlternativeD, correct);

                var examId = await _repository.ResolveExamIdAsync(iq.ExamId, iq.ExamName, command.DefaultExamId,
                    command.IgnoreExamIds, command.CreateExamIfMissing, cancellationToken);
                if (examId.HasValue)
                    typeof(Question).GetProperty("ExamId")!.SetValue(question, examId.Value);
                if (iq.SubjectsId.HasValue)
                {
                    var subjId = iq.SubjectsId.Value;
                    if (existingSubjects.Contains(subjId))
                    {
                        question.SetSubject(subjId, _dateTimeProvider);
                    }
                    else if (command.IgnoreInvalidSubjects)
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

                if (!command.ParseOnly)
                {
                    await _repository.AddQuestionAsync(question, cancellationToken);
                    created++;
                }
            }
            catch (Exception ex)
            {
                errors.Add(new ErrorItem(iq.Statement, ex.Message));
            }

        if (!command.ParseOnly)
            await _repository.SaveAsync(cancellationToken);

        return new Response(
            command.Items.Count,
            command.ParseOnly ? 0 : created,
            skipped,
            duplicates.Count,
            errors.Count,
            command.ParseOnly,
            command.IgnoreExamIds,
            command.DefaultExamId,
            command.CreateExamIfMissing,
            command.IgnoreInvalidSubjects,
            errors,
            duplicates,
            command.ParseOnly ? "Parse executado" : "Importação concluída"
        );
    }
}