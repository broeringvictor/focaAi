namespace FocaAi.WebApi.Endpoints.Internal;

public static class InternalApiV1
{
    public static IEndpointRouteBuilder MapInternalApiV1(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/internal").WithOpenApi();
        ApplyFlashCardBaselineEndpoint.MapApplyFlashCardBaselineEndpoint(group);
        ExportQuestionsEndpoint.MapExportQuestionsEndpoint(group);
        ImportQuestionsEndpoint.MapImportQuestionsEndpoint(group);
        return routes;
    }
}

