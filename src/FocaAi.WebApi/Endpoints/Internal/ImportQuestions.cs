using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions;
using FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions.Contracts;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FocaAi.WebApi.Endpoints.Internal;

public static class ImportQuestionsEndpoint
{
    public static void MapImportQuestionsEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/internal/import/questions", ImportQuestions)
            .WithName("ImportQuestions")
            .WithSummary("Importa questões a partir de JSON (DEV)")
            .WithDescription("Aceita JSON array ou multipart 'file'. Flags: parseOnly, ignoreExamIds, defaultExamId=INT, createExamIfMissing. Use case padronizado.")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .RequireAuthorization();
    }

    private static async Task<IResult> ImportQuestions(HttpContext httpContext, [FromServices] IWebHostEnvironment env, [FromServices] IMediator mediator)
    {
        if (!IsAdmin(httpContext))
            return Results.Unauthorized();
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

    private static bool IsAdmin(HttpContext httpContext)
    {
        return httpContext.User.Claims.Any(c =>
            (c.Type == ClaimTypes.Role && c.Value == "admin") ||
            (c.Type == "role" && c.Value == "admin") ||
            (c.Type == "admin" && c.Value == "true"));
    }
}

