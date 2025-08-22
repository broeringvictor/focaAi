using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.Summary;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<List<ResponseItem>> GetSummaryAsync(long userId, CancellationToken cancellationToken)
    {
        // Simplified for EF translation: single aggregate per field
        return await context.FlashCards
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .GroupBy(f => f.SubjectsId)
            .Select(g => new
            {
                SubjectsId = (int?)g.Key, // nullable enum -> nullable int
                Count = g.Count(),
                LastModifiedUtc = g.Max(f => f.UpdatedAt) // UpdatedAt sempre refletirá a última modificação
            })
            .OrderByDescending(x => x.LastModifiedUtc)
            .ThenBy(x => x.SubjectsId)
            .Select(x => new ResponseItem(x.SubjectsId, x.Count, x.LastModifiedUtc))
            .ToListAsync(cancellationToken);
    }
}
