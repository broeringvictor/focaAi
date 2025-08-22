using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        var dto = request.Data;
        if (dto is null)
        {
            var invalid = new Response("Dados inválidos", 400);
            invalid.SetError("INVALID_DATA");
            return invalid;
        }

        ExtendIdentityUser? user;
        try
        {
            user = await repository.GetUserByIdAsync(request.UserId, cancellationToken);
            if (user is null)
            {
                var notFound = new Response("Usuário não encontrado", 404);
                notFound.SetError("USER_NOT_FOUND");
                return notFound;
            }
        }
        catch
        {
            var loadUser = new Response("Falha ao carregar usuário", 500);
            loadUser.SetError("USER_LOAD_ERROR");
            return loadUser;
        }

        Entities.FlashCard card;
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Statement))
            {
                var noStatement = new Response("O statement é obrigatório", 400);
                noStatement.SetError("STATEMENT_REQUIRED");
                return noStatement;
            }

            if (!string.IsNullOrWhiteSpace(dto.Title) && dto.Title.Trim().Length < 3)
            {
                var titleErr = new Response("Título deve ter pelo menos 3 caracteres", 400);
                titleErr.SetError("INVALID_TITLE");
                return titleErr;
            }

            card = new Entities.FlashCard(
                user,
                dto.Statement.Trim(),
                dto.Title,
                dto.SubjectsId);
        }
        catch (Exception ex)
        {
            var exResp = new Response(ex.Message, 400);
            exResp.SetError("ENTITY_CONSTRUCTION_ERROR");
            return exResp;
        }

        try
        {
            await repository.SaveAsync(card, cancellationToken);
        }
        catch
        {
            var saveErr = new Response("Falha ao persistir FlashCard", 500);
            saveErr.SetError("PERSIST_ERROR");
            return saveErr;
        }

        return new Response(
            "FlashCard criado",
            new ResponseData(card.Id, card.UserId, card.Statement, card.Title, card.SubjectsId)
        );
    }
}