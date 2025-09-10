// Mantido para compatibilidade com testes antigos.
namespace FocaAi.Application.ProductContext.Products.Shared;

[System.Obsolete("Use os ResponseData específicos por ação.")]
public readonly record struct ProductDto(
    Guid Id,
    string Title,
    string? Description,
    string? Note,
    string Slug,
    decimal Price
);


