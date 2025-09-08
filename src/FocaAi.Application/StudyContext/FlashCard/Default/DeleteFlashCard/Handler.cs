using FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard.Contracts;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        // 1) Carrega o Flashcard
        Flashcard? card;
        try
        {
            card = await repository.GetByIdAsync(command.Id, cancellationToken);
            if (card is null)
            {
                var notFound = new Response("Flashcard não encontrado", 404);
                notFound.SetError("NOT_FOUND");
                return notFound;
            }
        }
        catch
        {
            var loadError = new Response("Falha ao carregar Flashcard", 500);
            loadError.SetError("LOAD_ERROR");
            return loadError;
        }

        // 2) Deleta
        try
        {
            await repository.DeleteAsync(card, cancellationToken);
        }
        catch
        {
            var delError = new Response("Falha ao deletar Flashcard", 500);
            delError.Id = card.Id;
            delError.SubjectsId = card.SubjectsId.HasValue ? (int)card.SubjectsId.Value : null;
            delError.SetError("DELETE_ERROR");
            return delError;
        }

        return new Response("Flashcard deletado")
        {
            Id = card.Id,
            SubjectsId = card.SubjectsId.HasValue ? (int)card.SubjectsId.Value : null
        };
    }
}