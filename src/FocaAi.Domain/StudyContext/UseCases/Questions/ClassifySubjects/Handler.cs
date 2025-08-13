using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects.Contracts;
using FocaAi.Domain.StudyContext.Entities;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects;

public sealed class Handler(IRepository repository, IService service) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        var list = await repository.GetQuestionsWithoutSubjectAsync(request.Max, cancellationToken);
        if (list.Count == 0)
            return new Response("Nenhuma questão pendente de classificação", 200);

        var items = new List<Item>(list.Count);
        var updated = 0;
        foreach (var q in list)
        {
            try
            {
                var subject = await service.ClassifyAsync(q.Statement, q.AlternativeA, q.AlternativeB, q.AlternativeC, q.AlternativeD, cancellationToken);
                if (subject.HasValue)
                {
                    q.GetType().GetProperty("SubjectsId")!.SetValue(q, subject.Value);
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
        }

        if (updated > 0)
            await repository.SaveChangesAsync(cancellationToken);

        return new Response(list.Count, updated, items);
    }
}
