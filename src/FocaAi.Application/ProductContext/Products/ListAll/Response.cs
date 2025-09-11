using FocaAi.Application.SharedContext.Responses;

namespace FocaAi.Application.ProductContext.Products.ListAll;

public sealed class Response : PagedResponse<List<ResponseData>>
{
    // Construtor vazio (valores padrão)
    public Response() : base(new List<ResponseData>(), 0, 1, 10) { }

    // Construtor status/mensagem
    public Response(string message, int statusCode)
        : base(new List<ResponseData>(), 0, 1, 10, message, statusCode) { }

    // Construtor simples (sem paginação explícita) – assume página 1
    public Response(string message, List<ResponseData> items)
        : base(items, items.Count, 1, items.Count == 0 ? 10 : items.Count, message, 200) { }

    // Construtor paginado completo
    public Response(List<ResponseData> items, int totalItems, int page, int pageSize, string message = "Lista de produtos")
        : base(items, totalItems, page, pageSize, message, 200) { }

    // Compatibilidade com código existente
    public List<ResponseData> Items => Data ?? new List<ResponseData>();
    public int Page => CurrentPage;
    public int TotalItems => TotalCount;
    // TotalPages já exposto pela base
    // PageSize já exposto pela base
}