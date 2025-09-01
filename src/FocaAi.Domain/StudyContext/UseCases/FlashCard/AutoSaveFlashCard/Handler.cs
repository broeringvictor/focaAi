// File: FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.Handler.cs

using System.Security.Cryptography;
using System.Text;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        // 1. AUTHORIZATION: Fetch the card ensuring it belongs to the authenticated user.
        // NOTE: This assumes your repository has a method like GetByIdAndOwnerAsync.
        var card = await repository.GetByIdAndOwnerAsync(request.Id, request.userId, cancellationToken);
        if (card is null)
            return new Response("FlashCard não encontrado ou pertence a outro usuário", 404);

        // 2. OPTIMISTIC CONCURRENCY: Check the ETag.
        var currentHash = GenerateHash(card.Statement);
        var currentETag = $"W/\"{currentHash}\"";

        // The If-Match header is mandatory for this operation.
        if (string.IsNullOrWhiteSpace(request.ETag))
            return new Response("A requisição deve incluir o cabeçalho If-Match.", 412);

        if (!string.Equals(currentETag, request.ETag, StringComparison.OrdinalIgnoreCase))
            return new Response("O estado do FlashCard mudou. Por favor, recarregue os dados.",
                412); // 412 Precondition Failed

        // Avoid unnecessary database updates if content is identical.
        if (card.Statement == request.Statement)
        {
            var noChangeResponse = new Response("Nenhuma alteração detectada.");
            noChangeResponse.ETag = currentETag;
            return noChangeResponse;
        }

        // 3. UPDATE: Apply changes using the domain entity's method.
        try
        {
            card.UpdateStatement(request.Statement);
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
        var newHash = GenerateHash(card.Statement);
        var newETag = $"W/\"{newHash}\"";

        var response = new Response("FlashCard atualizado");
        response.ETag = newETag;
        return response;
    }

    private static string GenerateHash(string content)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        return Convert.ToHexString(hashBytes);
    }
}