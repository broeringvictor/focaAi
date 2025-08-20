using FocaAi.Domain.SharedContext.UseCases;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FocaAi.Domain.SharedContext.ValueObjects;


namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.GetAllFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<PaginedResponse> GetAllFlashCardsAsync(
        long userId,
        LawSubject? subjectsId,
        PaginedRequest paginedRequest,
        CancellationToken cancellationToken)
    {
        var query = context.FlashCards
            .AsNoTracking()
            .Where(f => f.UserId == userId);

        if (subjectsId.HasValue)
        {
            query = query.Where(f => f.SubjectsId == subjectsId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var data = await query

            .Include(f => f.Questions)
            .Include(f => f.Images)
            .OrderBy(f => f.Title)
            .Skip((paginedRequest.PageNumber - 1) * paginedRequest.PageSize)
            .Take(paginedRequest.PageSize)

            .Select(f => new ResponseData(
                f.Id,
                f.Title,
                f.SubjectsId,
                f.Questions.Select(q => q.Id).ToList(),     
                f.Statement,
                f.Images.Select(i => i.Url).ToList()    
            ))
            .ToListAsync(cancellationToken);

        return new PaginedResponse(
            data: data,
            totalCount: totalCount,
            currentPage: paginedRequest.PageNumber,
            pageSize: paginedRequest.PageSize
        );
    }
}