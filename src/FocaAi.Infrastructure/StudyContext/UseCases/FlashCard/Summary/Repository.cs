using FocaAi.Application.StudyContext.FlashCard.Default.Summary;
using FocaAi.Application.StudyContext.FlashCard.Default.Summary.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.Summary;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<List<ResponseItem>> GetSummaryAsync(Guid userId, CancellationToken cancellationToken)
    {
        // Now using Tracker.UpdatedAtUtc (mapped to column UpdatedAt) for last modification timestamp
        return await context.FlashCards
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .GroupBy(f => f.SubjectsId)
            .Select(g => new
            {
                SubjectsId = (int?)g.Key, // nullable enum -> nullable int
                Count = g.Count(),
                LastModifiedUtc = g.Max(f => f.Tracker.UpdatedAtUtc)
            })
            .OrderByDescending(x => x.LastModifiedUtc)
            .ThenBy(x => x.SubjectsId)
            .Select(x => new ResponseItem(x.SubjectsId, x.Count, x.LastModifiedUtc))
            .ToListAsync(cancellationToken);
    }
}