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
        app.MapGet("/internal/db/flashcard-baseline-v10", ApplyFlashCardBaseline)
            .WithName("FlashCardBaselineV10")
            .WithSummary("Aplica baseline idempotente de FlashCards (DEV)")
            .WithDescription(
                "Executa comandos SQL idempotentes para alinhar baseline de FlashCards em ambiente de desenvolvimento.");

        app.MapGet("/internal/export/questions", ExportQuestions)
            .WithName("ExportQuestions")
            .WithSummary("Exporta todas as questões (DEV)")
            .WithDescription("Exporta questões para um arquivo JSON em diretório interno /exports.");

        app.MapPost("/internal/import/questions", ImportQuestionsEndpoint)
            .WithName("ImportQuestions")
            .WithSummary("Importa questões a partir de JSON (DEV)")
            .WithDescription(
                "Aceita JSON array ou multipart 'file'. Flags: parseOnly, ignoreExamIds, defaultExamId=INT, createExamIfMissing. Use case padronizado.")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest);

        return app;
    }

    private static async Task<IResult> ApplyFlashCardBaseline(IServiceProvider sp, IWebHostEnvironment env)
    {
        if (!env.IsDevelopment()) return Results.Unauthorized();
        var db = sp.GetRequiredService<AppDbContext>();
        var sqlCommands = new[]
        {
            "IF OBJECT_ID(N'__EFMigrationsHistory') IS NULL BEGIN CREATE TABLE [__EFMigrationsHistory] ([MigrationId] nvarchar(150) NOT NULL, [ProductVersion] nvarchar(32) NOT NULL, CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])); END;",
            "IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId='20250731174441_initial') INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('20250731174441_initial','9.0.0');",
            "IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId='20250810222145_v9') INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('20250810222145_v9','9.0.0');",
            "IF COL_LENGTH('FlashCard','Title') IS NULL ALTER TABLE FlashCard ADD Title NVARCHAR(MAX) NULL;",
            // SubjectsId como INT (LawSubject enum). Se existir como UNIQUEIDENTIFIER, usuário deve migrar manualmente.
            "IF COL_LENGTH('FlashCard','SubjectsId') IS NULL ALTER TABLE FlashCard ADD SubjectsId INT NULL;",
            "IF COL_LENGTH('FlashCard','SubjectsId') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_FlashCard_SubjectsId' AND object_id = OBJECT_ID('FlashCard')) CREATE INDEX IX_FlashCard_SubjectsId ON FlashCard(SubjectsId);",
            // FK aponta para Subjects.AreaDoDireito (PRIMARY KEY). Dependendo da migration pode ser Subjects.Id antigo; manter fallback.
            "IF COL_LENGTH('FlashCard','SubjectsId') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_FlashCard_Subjects_SubjectsId') BEGIN IF COL_LENGTH('Subjects','AreaDoDireito') IS NOT NULL ALTER TABLE FlashCard ADD CONSTRAINT FK_FlashCard_Subjects_SubjectsId FOREIGN KEY (SubjectsId) REFERENCES Subjects(AreaDoDireito); ELSE ALTER TABLE FlashCard ADD CONSTRAINT FK_FlashCard_Subjects_SubjectsId FOREIGN KEY (SubjectsId) REFERENCES Subjects(Id); END;",
            "IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId='20250811215827_v10-flashcards-title-subjects') INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('20250811215827_v10-flashcards-title-subjects','9.0.0');"
        };
        using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            foreach (var sql in sqlCommands)
                await db.Database.ExecuteSqlRawAsync(sql);
            await tx.CommitAsync();
            return Results.Ok(new { message = "Baseline applied (idempotent)", env = env.EnvironmentName });
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return Results.Problem(ex.Message, statusCode: 500, title: "Baseline error");
        }
    }

    private static async Task<IResult> ExportQuestions(IServiceProvider sp, IWebHostEnvironment env)
    {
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
                SubjectsId = (int)q.SubjectsId, // Converte SubjectsId para o valor inteiro correspondente
                q.TopicClusterId,
                q.CitationsSnapshotJson,
                VectorEmbeddingBase64 = q.VectorEmbedding != null ? Convert.ToBase64String(q.VectorEmbedding) : null
            })
            .ToListAsync();

        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true, // JSON formatado
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Permite caracteres especiais
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase // camelCase para os nomes das propriedades
        };

        var json = JsonSerializer.Serialize(list, jsonOptions);
        var exportDir = Path.Combine(AppContext.BaseDirectory, "exports");
        Directory.CreateDirectory(exportDir);
        var fileName = $"questions-{DateTime.UtcNow:yyyyMMddHHmmss}.json";
        var filePath = Path.Combine(exportDir, fileName);
        await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);

        return Results.Ok(new { count = list.Count, file = filePath, sizeBytes = new FileInfo(filePath).Length });
    }

    private static async Task<IResult> ImportQuestionsEndpoint(HttpContext httpContext, IWebHostEnvironment env,
        IMediator mediator)
    {
        if (!env.IsDevelopment()) return Results.Unauthorized();

        var ignoreExamIds = httpContext.Request.Query.ContainsKey("ignoreExamIds");
        var parseOnly = httpContext.Request.Query.ContainsKey("parseOnly");
        var defaultExamId =
            httpContext.Request.Query.TryGetValue("defaultExamId", out var dvExam) &&
            int.TryParse(dvExam, out var defExamTmp)
                ? defExamTmp
                : (int?)null;
        var createExamIfMissing = httpContext.Request.Query.ContainsKey("createExamIfMissing");
        var ignoreInvalidSubjects = httpContext.Request.Query.ContainsKey("ignoreInvalidSubjects");

        string json;
        if (httpContext.Request.HasFormContentType && httpContext.Request.Form.Files.Count > 0)
        {
            var file = httpContext.Request.Form.Files[0];
            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: false);
            json = await reader.ReadToEndAsync();
        }
        else
        {
            using var reader = new StreamReader(httpContext.Request.Body, Encoding.UTF8, leaveOpen: true);
            json = await reader.ReadToEndAsync();
        }

        if (string.IsNullOrWhiteSpace(json))
            return Results.BadRequest(new { message = "Payload vazio" });

        var items = new List<ImportQuestionsItemDto>();
        try
        {
            var options = new JsonSerializerOptions
                { PropertyNameCaseInsensitive = true, NumberHandling = JsonNumberHandling.AllowReadingFromString };
            items = JsonSerializer.Deserialize<List<ImportQuestionsItemDto>>(json, options) ??
                    new List<ImportQuestionsItemDto>();
        }
        catch
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Array)
                    return Results.BadRequest(new { message = "JSON deve ser um array" });
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    string GetStr(string name)
                    {
                        if (!el.TryGetProperty(name, out var v) || v.ValueKind == JsonValueKind.Null)
                            return string.Empty;
                        return v.ValueKind == JsonValueKind.String ? v.GetString() ?? string.Empty : v.ToString();
                    }

                    int? GetInt(string name)
                    {
                        if (!el.TryGetProperty(name, out var v) || v.ValueKind == JsonValueKind.Null) return null;
                        if (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n)) return n;
                        if (v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), out var ns)) return ns;
                        return null;
                    }

                    int? GetSubjectsEnum(string name)
                    {
                        if (!el.TryGetProperty(name, out var v) || v.ValueKind == JsonValueKind.Null) return null;
                        // Pode vir como número ou string (nome do enum)
                        if (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n)) return n;
                        if (v.ValueKind == JsonValueKind.String)
                        {
                            var s = v.GetString();
                            if (int.TryParse(s, out var ni)) return ni;
                            if (!string.IsNullOrWhiteSpace(s) && Enum.TryParse<LawSubject>(s, true, out var enumVal))
                                return (int)enumVal;
                        }

                        return null;
                    }

                    items.Add(new ImportQuestionsItemDto
                    {
                        Statement = GetStr("Statement"),
                        AlternativeA = GetStr("AlternativeA"),
                        AlternativeB = GetStr("AlternativeB"),
                        AlternativeC = GetStr("AlternativeC"),
                        AlternativeD = GetStr("AlternativeD"),
                        CorrectAnswer = GetStr("CorrectAnswer"),
                        ExamId = GetInt("ExamId"),
                        SubjectsId = GetSubjectsEnum("SubjectsId") is int sid ? (LawSubject?)sid : null,
                        TopicClusterId = GetInt("TopicClusterId"),
                        ExamName = string.IsNullOrWhiteSpace(GetStr("ExamName")) ? null : GetStr("ExamName")
                    });
                }
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { message = "Falha ao parsear JSON", detail = ex.Message });
            }
        }

        if (items.Count == 0)
            return Results.BadRequest(new { message = "Nenhuma questão encontrada" });

        var req = new Request(
            items,
            parseOnly,
            ignoreExamIds,
            defaultExamId,
            createExamIfMissing,
            ignoreInvalidSubjects);

        var resp = await mediator.Send(req);
        return resp.IsSuccess
            ? Results.Ok(resp)
            : Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
    }
}