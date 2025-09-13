using ProductApi = FocaAi.WebApi.Endpoints.ProductContext.Products;

namespace FocaAi.WebApi.Endpoints.ProductContext;

public static class ProductApiV1
{
    // Corrigido: nome correto do método de extensão e rota final /api/v1/products
    public static IEndpointRouteBuilder MapProductApiV1(this IEndpointRouteBuilder routes)
    {
        var group = routes
            .MapGroup("/api/v1/products")
            .WithTags("Products");

        ProductApi.ProductApi.MapListProductsEndpoint(group);
        ProductApi.ProductApi.MapGetProductByIdEndpoint(group);
        ProductApi.ProductApi.MapCreateProductEndpoint(group);
        ProductApi.ProductApi.MapUpdateProductEndpoint(group);
        ProductApi.ProductApi.MapDeleteProductEndpoint(group);
        ProductApi.ProductApi.MapGetProductBySlugEndpoint(group);
        return routes;
    }
}
