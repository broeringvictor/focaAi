namespace FocaAi.Application.ProductContext.Products.Update;

public sealed record ResponseData(
    Guid Id,
    string Title,
    string? Description,
    string? Note,
    string Slug,
    decimal Price
);
