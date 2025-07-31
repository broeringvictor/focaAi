

namespace FocaAi.Domain.SharedContext.UseCases;

public class PaginedResponse : Response
{
    public int TotalCount { get; protected set; }
    public int PageSize { get; protected set; } = 20; // Default page size
    public int PageNumber { get; protected set; }

    public PaginedResponse(string message, int statusCode, int totalCount, int pageSize, int pageNumber)
        : base(message, statusCode)
    {
        TotalCount = totalCount;
        PageSize = pageSize;
        PageNumber = pageNumber;
    }

    protected PaginedResponse() { }
}