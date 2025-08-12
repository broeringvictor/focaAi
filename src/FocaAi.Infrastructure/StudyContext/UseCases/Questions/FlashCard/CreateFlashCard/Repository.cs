using FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    private readonly AppDbContext _context = context;

    public Task<Domain.IdentityContext.Entities.User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
        => _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task SaveAsync(Domain.StudyContext.Entities.FlashCard card, CancellationToken cancellationToken)
    {
        // Validação defensiva: se SubjectsId foi informado, garantir que exista
        if (card.SubjectsId.HasValue)
        {
            var exists = await _context.Subjects.AnyAsync(s => s.Id == card.SubjectsId.Value, cancellationToken);
            if (!exists)
                throw new InvalidOperationException("SubjectsId inválido");
        }

        await _context.FlashCards.AddAsync(card, cancellationToken);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Encapsula para o handler transformar em mensagem de erro adequada
            throw new Exception("Erro de persistência de FlashCard", ex);
        }
    }
}
