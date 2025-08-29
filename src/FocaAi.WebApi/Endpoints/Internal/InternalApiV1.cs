namespace FocaAi.WebApi.Endpoints.Internal;

public static class InternalApiV1
{
    public static IEndpointRouteBuilder MapInternalApiV1(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/internal").WithTags("Internal").WithOpenApi();;
        InternalEndpoints.MapApplyFlashCardBaselineEndpoint(group);
        InternalEndpoints.MapExportQuestionsEndpoint(group);
        InternalEndpoints.MapImportQuestionsEndpoint(group);
        return routes;
    }
}