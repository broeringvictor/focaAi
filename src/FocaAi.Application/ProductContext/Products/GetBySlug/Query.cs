using System.ComponentModel.DataAnnotations;

using MediatR;

namespace FocaAi.Application.ProductContext.Products.GetBySlug;


public record Query(
    [Length(3, 200, ErrorMessage = "O slug deve ter entre 3 e 200 caracteres.")]
    string Slug
    ) : IRequest<Response>;