using FocaAi.Domain;
        
namespace FocaAi.Domain.SharedContext.UseCases;

public class PagedResponse<TData>(
    TData? data,
    int totalCount,
    int currentPage,
    int pageSize,
    string message = "",
    int statusCode = 200)
    : Response(message ?? string.Empty, statusCode)
{
    public TData? Data { get; set; } = data;

    public int CurrentPage { get; set; } = currentPage;
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public int PageSize { get; set; } = pageSize > 0 ? pageSize : StringConfiguration.Pagined.DefaultPageSize;
    public int TotalCount { get; set; } = totalCount;
}