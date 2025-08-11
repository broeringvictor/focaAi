using FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        var dto = request.Data;
        if (dto is null)
            return new Response("Dados inválidos", 400);

        // 1) Carrega o FlashCard
        StudyContext.Entities.FlashCard? card;
        try
        {
            card = await repository.GetByIdAsync(dto.Id, cancellationToken);
            if (card is null)
                return new Response("FlashCard não encontrado", 404);
        }
        catch
        {
            return new Response("Falha ao carregar FlashCard", 500);
        }

        // 2) Atualiza statement
        try
        {
            card.UpdateStatement(dto.Statement);
            card.UpdateMeta(dto.Title, dto.SubjectsId);
        }
        catch (Exception ex)
        {
            return new Response(ex.Message, 400);
        }

        // 3) Persiste alterações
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
