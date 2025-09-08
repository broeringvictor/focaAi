// File: FocaAi.Domain.StudyContext.UseCases.Flashcard.AutoSaveFlashCard.Handler.cs

using System.Security.Cryptography;
using System.Text;
using FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Contracts;
using FocaAi.Domain.SharedContext.Abstractions; // added
using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard;

public class Handler(IRepository repository, IDateTimeProvider dateTimeProvider) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        // 1. AUTHORIZATION: Fetch the card ensuring it belongs to the authenticated user.
        // NOTE: This assumes your repository has a method like GetByIdAndOwnerAsync.
        var card = await repository.GetByIdAndOwnerAsync(command.Id, command.userId, cancellationToken);
        if (card is null)
            return new Response("Flashcard não encontrado ou pertence a outro usuário", 404);

        // 2. OPTIMISTIC CONCURRENCY: Check the ETag.
        var currentHash = GenerateHash(card.Statement?.Value ?? string.Empty);
        var currentETag = $"W/\"{currentHash}\"";

        // The If-Match header is mandatory for this operation.
        if (string.IsNullOrWhiteSpace(command.ETag))
            return new Response("A requisição deve incluir o cabeçalho If-Match.", 412);

        if (!string.Equals(currentETag, command.ETag, StringComparison.OrdinalIgnoreCase))
            return new Response("O estado do Flashcard mudou. Por favor, recarregue os dados.",
                412); // 412 Precondition Failed

        // Avoid unnecessary database updates if content is identical.
        if ((card.Statement?.Value ?? string.Empty) == (command.Statement ?? string.Empty))
        {
            var noChangeResponse = new Response("Nenhuma alteração detectada.");
            noChangeResponse.ETag = currentETag;
            return noChangeResponse;
        }

        // 3. UPDATE: Apply changes using the domain entity's method.
        try
        {
            card.UpdateStatement(command.Statement, dateTimeProvider);
        }
        catch (Exception ex) // Ideally, catch a specific DomainValidationException
        {
            return new Response(ex.Message, 400);
        }

        // 4. PERSIST: Save changes to the database.
        try
        {
            await repository.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            return new Response("Falha ao persistir alterações", 500);
        }

        // 5. RESPOND: Return success with the new ETag.
        var newHash = GenerateHash(card.Statement?.Value ?? string.Empty);
        var newETag = $"W/\"{newHash}\"";

        var response = new Response("Flashcard atualizado");
        response.ETag = newETag;
        return response;
    }

    private static string GenerateHash(string content)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        return Convert.ToHexString(hashBytes);
    }
}