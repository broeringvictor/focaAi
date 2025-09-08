using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.WebApi.Endpoints.Internal;

public static partial class InternalEndpoints
{
    public static void MapExportQuestionsEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/export/questions", ExportQuestions)
            .WithName("ExportQuestions")
            .WithSummary("Exporta todas as questões (DEV)")
            .WithDescription("Exporta questões para um arquivo JSON em diretório interno /exports.")
            .RequireAuthorization();
    }

    private static async Task<IResult> ExportQuestions([FromServices] IServiceProvider sp,
        [FromServices] IWebHostEnvironment env, HttpContext httpContext)
    {
        if (!IsAdmin(httpContext))
            return Results.Unauthorized();
        if (!env.IsDevelopment()) return Results.Unauthorized();
        var db = sp.GetRequiredService<AppDbContext>();
        var list = await db.Set<Question>()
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
                q.CitationsSnapshotJson,
                VectorEmbeddingBase64 = q.VectorEmbedding != null ? Convert.ToBase64String(q.VectorEmbedding) : null
            })
            .ToListAsync();

        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(list, jsonOptions);
        var exportDir = Path.Combine(AppContext.BaseDirectory, "exports");
        Directory.CreateDirectory(exportDir);
        var fileName = $"questions-{DateTime.UtcNow:yyyyMMddHHmmss}.json";
        var filePath = Path.Combine(exportDir, fileName);
        await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);

        return Results.Ok(new { count = list.Count, file = filePath, sizeBytes = new FileInfo(filePath).Length });
    }


}