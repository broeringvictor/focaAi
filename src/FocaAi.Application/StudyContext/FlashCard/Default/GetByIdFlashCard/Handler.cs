using FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard.Contracts;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        Flashcard? card;
        try
        {
            card = await repository.GetByIdAsync(command.Id, command.UserId, cancellationToken);
            if (card is null)
            {
                var resp = new Response("Flashcard não encontrado", 404);
                resp.SetError("NOT_FOUND");
                return resp;
            }
        }
        catch
        {
            var resp = new Response("Falha ao carregar Flashcard", 500);
            resp.SetError("LOAD_ERROR");
            return resp;
        }

        var data = new ResponseData(
            card.Id,
            card.UserId,
            card.Title,
            card.SubjectsId,
            card.Questions.Select(q => q.Id).ToList(),
            card.Statement?.Value,
            card.Images.Select(i => i.Url).ToList(),
            card.Tracker.CreatedAtUtc,
            card.Tracker.UpdatedAtUtc,
            card.HasEmbedding,
            card.EmbeddingCreatedAt
        );

        return new Response("Flashcard carregado", data);
    }
}