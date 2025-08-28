using FocaAi.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FocaAi.WebApi.Endpoints.Internal;

public static class ExportQuestionsEndpoint
{
    public static void MapExportQuestionsEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/internal/export/questions", ExportQuestions)
            .WithName("ExportQuestions")
            .WithSummary("Exporta todas as questões (DEV)")
            .WithDescription("Exporta questões para um arquivo JSON em diretório interno /exports.")
            .RequireAuthorization();
    }

    private static async Task<IResult> ExportQuestions([FromServices] IServiceProvider sp, [FromServices] IWebHostEnvironment env, HttpContext httpContext)
    {
        if (!IsAdmin(httpContext))
            return Results.Unauthorized();
        if (!env.IsDevelopment()) return Results.Unauthorized();
        var db = sp.GetRequiredService<AppDbContext>();
        var list = await db.Set<FocaAi.Domain.StudyContext.Entities.Question>()
            .AsNoTracking()
            .Select(q => new
            {
                q.Id,
                q.Statement,
                q.AlternativeA,
                q.AlternativeB,
                q.AlternativeC,
                q.AlternativeD,
                CorrectAnswer = q.CorrectAnswer.ToString(),
                q.ExamId,
                SubjectsId = (int)q.SubjectsId,
                q.TopicClusterId,
                q.CitationsSnapshotJson,
                VectorEmbeddingBase64 = q.VectorEmbedding != null ? Convert.ToBase64String(q.VectorEmbedding) : null
            })
            .ToListAsync();

        var jsonOptions = new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        };

        var json = System.Text.Json.JsonSerializer.Serialize(list, jsonOptions);
        var exportDir = Path.Combine(AppContext.BaseDirectory, "exports");
        Directory.CreateDirectory(exportDir);
        var fileName = $"questions-{DateTime.UtcNow:yyyyMMddHHmmss}.json";
        var filePath = Path.Combine(exportDir, fileName);
        await File.WriteAllTextAsync(filePath, json, System.Text.Encoding.UTF8);

        return Results.Ok(new { count = list.Count, file = filePath, sizeBytes = new FileInfo(filePath).Length });
    }

    private static bool IsAdmin(HttpContext httpContext)
    {
        return httpContext.User.Claims.Any(c =>
            (c.Type == ClaimTypes.Role && c.Value == "admin") ||
            (c.Type == "role" && c.Value == "admin") ||
            (c.Type == "admin" && c.Value == "true"));
    }
}

