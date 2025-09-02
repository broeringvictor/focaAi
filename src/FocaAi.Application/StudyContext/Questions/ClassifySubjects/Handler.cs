using FocaAi.Application.StudyContext.Questions.ClassifySubjects.Contracts;
using FocaAi.Domain.SharedContext.Abstractions; // added
using MediatR;

namespace FocaAi.Application.StudyContext.Questions.ClassifySubjects;

public sealed class Handler(IRepository repository, IService service, IDateTimeProvider dateTimeProvider) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        var list = await repository.GetQuestionsWithoutSubjectAsync(command.Max, cancellationToken);
        if (list.Count == 0)
            return new Response("Nenhuma questão pendente de classificação", 200);

        var items = new List<Item>(list.Count);
        var updated = 0;
        foreach (var q in list)
            try
            {
                var subject = await service.ClassifyAsync(q.Statement, q.AlternativeA, q.AlternativeB, q.AlternativeC,
                    q.AlternativeD, cancellationToken);
                if (subject.HasValue)
                {
                    q.SetSubject(subject.Value, dateTimeProvider);
                    updated++;
                    items.Add(new Item(q.Id, true, subject));
                }
                else
                {
                    items.Add(new Item(q.Id, false, null, "Modelo não retornou classificação"));
                }
            }
            catch (Exception ex)
            {
                items.Add(new Item(q.Id, false, null, ex.Message));
            }

        if (updated > 0)
            await repository.SaveChangesAsync(cancellationToken);

        return new Response(list.Count, updated, items);
    }
}