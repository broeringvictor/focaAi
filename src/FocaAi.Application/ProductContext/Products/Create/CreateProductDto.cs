using System.ComponentModel.DataAnnotations;

namespace FocaAi.Application.ProductContext.Products.Create;

/// <summary>
/// DTO para criação de produto.
/// </summary>
public sealed class CreateProductDto
{
    [Required, StringLength(120, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;
    [StringLength(4000)]
    public string? Description { get; init; }
    [StringLength(1024)]
    public string? Note { get; init; }
    [Required, StringLength(160, MinimumLength = 2)]
    public string Slug { get; init; } = string.Empty;
    [Range(0, 9999999)]
    public decimal PriceAmount { get; init; }
}
