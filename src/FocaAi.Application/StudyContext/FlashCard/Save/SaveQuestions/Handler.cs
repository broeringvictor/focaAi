using FocaAi.Application.StudyContext.FlashCard.Save.SaveQuestions.Contracts;
using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Save.SaveQuestions;

public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        var dto = command.Data;
        if (dto is null)
            return new Response("Dados inválidos", 400);

        Domain.StudyContext.Entities.FlashCard? card;
        try
        {
            card = await repository.GetByIdAsync(dto.FlashCardId, command.UserId, cancellationToken);
            if (card is null)
                return new Response("FlashCard não encontrado", 404);
        }
        catch
        {
            return new Response("Falha ao carregar FlashCard", 500);
        }

        try
        {
            await repository.AddFlashcardQuestionsAsync(card, dto.QuestionsId, cancellationToken);
        }
        catch (Exception ex)
        {
            return new Response(ex.Message, 400);
        }

        try
        {
            await repository.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            return new Response("Falha ao persistir alterações", 500);
        }

        return new Response("FlashCard atualizado");
    }
}