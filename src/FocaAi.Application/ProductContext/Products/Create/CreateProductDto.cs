using System.ComponentModel.DataAnnotations;

namespace FocaAi.Application.ProductContext.Products.Create;

/// <summary>
/// DTO para criação de produto.
/// </summary>
public sealed class CreateProductDto
{
    [Length(3, 200, ErrorMessage = "O Titulo deve ser entre 3 e 200 caracteres.")]
    public string Title { get; init; } = string.Empty;
    
    [Length(3, 2000, ErrorMessage = "A descrição deve ser entre 3 e 2000 caracteres.")]
    public string? Description { get; init; }
    
    
    [Length(3, 500, ErrorMessage = "A nota deve ser entre 3 e 500 caracteres.")]
    public string? Note { get; init; }
    
    [Length(3, 200, ErrorMessage = "O Slug deve ser entre 3 e 200 caracteres.")]
    public string Slug { get; init; } = string.Empty;
    public decimal Price { get; init; }
}
