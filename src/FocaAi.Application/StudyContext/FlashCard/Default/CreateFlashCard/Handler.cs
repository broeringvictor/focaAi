using FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard;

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
            user = await repository.GetUserByIdAsync(request.userId, cancellationToken);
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

        Domain.StudyContext.Entities.FlashCard card;
        try
        {
            // Title obrigatório
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                var titleMissing = new Response("Título é obrigatório", 400);
                titleMissing.SetError("TITLE_REQUIRED");
                return titleMissing;
            }

            if (dto.Title.Trim().Length < 3)
            {
                var titleErr = new Response("Título deve ter pelo menos 3 caracteres", 400);
                titleErr.SetError("INVALID_TITLE");
                return titleErr;
            }

            // SubjectsId obrigatório já validado acima, mas reforçamos
            if (dto.SubjectsId is null)
            {
                var subjErr = new Response("SubjectsId é obrigatório", 400);
                subjErr.SetError("SUBJECT_REQUIRED");
                return subjErr;
            }

            var statementNormalized = string.IsNullOrWhiteSpace(dto.Statement) ? string.Empty : dto.Statement.Trim();

            card = new Domain.StudyContext.Entities.FlashCard(
                user,
                statementNormalized,
                dto.Title.Trim(),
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
            new ResponseData(card.Id, card.userId, card.Statement, card.Title, card.SubjectsId)
        );
    }
}