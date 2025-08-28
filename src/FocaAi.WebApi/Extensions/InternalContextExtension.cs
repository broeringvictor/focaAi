using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions;
using FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions.Contracts;
using FocaAi.Infrastructure.Data;
using FocaAi.Infrastructure.StudyContext.UseCases.Questions.ImportQuestions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.WebApi.Extensions;

public static class InternalContextExtension
{
    public static void AddInternalContext(this IServiceCollection services)
    {
        // Repository do use case de importação (já registrado se necessário)
        services.AddTransient<
            IRepository,
            Repository>();
    }

    public static IEndpointRouteBuilder MapInternalDevEndpoints(this IEndpointRouteBuilder app)
    {
        Endpoints.Internal.ApplyFlashCardBaselineEndpoint.MapApplyFlashCardBaselineEndpoint(app);
        Endpoints.Internal.ExportQuestionsEndpoint.MapExportQuestionsEndpoint(app);
        Endpoints.Internal.ImportQuestionsEndpoint.MapImportQuestionsEndpoint(app);
        return app;
    }
}