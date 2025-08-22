using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.GetAllFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<PaginedResponse> GetAllFlashCardsAsync(
        long userId,
        LawSubject? subjectsId,
        PaginedRequest paginedRequest,
        string sort,
        bool includeStatement,
        CancellationToken cancellationToken)
    {
        var query = context.FlashCards
            .AsNoTracking()
            .Where(f => f.UserId == userId);

        if (subjectsId.HasValue) query = query.Where(f => f.SubjectsId == subjectsId.Value);

        // Sorting
        query = sort switch
        {
            "createdAsc" => query.OrderBy(f => f.CreatedAt).ThenBy(f => f.Id),
            "titleAsc" => query.OrderBy(f => f.Title).ThenBy(f => f.Id),
            "titleDesc" => query.OrderByDescending(f => f.Title).ThenBy(f => f.Id),
            _ => query.OrderByDescending(f => f.CreatedAt).ThenBy(f => f.Id) // createdDesc default
        };

        var totalCount = await query.CountAsync(cancellationToken);

        // Pagination
        var paged = query
            .Skip((paginedRequest.PageNumber - 1) * paginedRequest.PageSize)
            .Take(paginedRequest.PageSize);

        List<ResponseData> data;
        if (includeStatement)
        {
            data = await paged
                .Select(f => new ResponseData(
                    f.Id,
                    f.Title,
                    f.SubjectsId
                ))
                .ToListAsync(cancellationToken);
        }
        else
        {
            // Projection without Statement column to reduce payload
            data = await paged
                .Select(f => new ResponseData(
                    f.Id,
                    f.Title,
                    f.SubjectsId
                ))
                .ToListAsync(cancellationToken);
        }

        return new PaginedResponse(
            data,
            totalCount,
            paginedRequest.PageNumber,
            paginedRequest.PageSize
        );
    }
}