using FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        var dto = request.Data;
        if (dto is null)
            return new Response("Dados inválidos", 400);


        IdentityContext.Entities.ExtendIdentityUser? user;
        try
        {
            user = await repository.GetUserByIdAsync(request.UserId, cancellationToken);
            if (user is null)
                return new Response("Usuário não encontrado", 404);
        }
        catch
        {
            return new Response("Falha ao carregar usuário", 500);
        }

        // 2) Cria entidade FlashCard (apenas markdown por enquanto)
        StudyContext.Entities.FlashCard card;
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Statement))
                return new Response("O statement é obrigatório", 400);

            card = new StudyContext.Entities.FlashCard(
                user,
                dto.Statement.Trim(),
                dto.Title,
                dto.SubjectsId);
        }
        catch (Exception ex)
        {
            return new Response(ex.Message, 400);
        }

        // 3) Persiste
        try
        {
            await repository.SaveAsync(card, cancellationToken);
        }
        catch
        {
            return new Response("Falha ao persistir FlashCard", 500);
        }

        return new Response(
            "FlashCard criado",
            new ResponseData(card.Id, card.UserId, card.Statement, card.Title, card.SubjectsId)
        );
    }
}
