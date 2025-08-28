using FocaAi.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Claims;

namespace FocaAi.WebApi.Endpoints.Internal;

public static class ApplyFlashCardBaselineEndpoint
{
    public static void MapApplyFlashCardBaselineEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/internal/db/flashcard-baseline-v10", ApplyFlashCardBaseline)
            .WithName("FlashCardBaselineV10")
            .WithSummary("Aplica baseline idempotente de FlashCards (DEV)")
            .WithDescription("Executa comandos SQL idempotentes para alinhar baseline de FlashCards em ambiente de desenvolvimento.")
            .RequireAuthorization();
    }

    private static async Task<IResult> ApplyFlashCardBaseline([FromServices] IServiceProvider sp, [FromServices] IWebHostEnvironment env, HttpContext httpContext)
    {
        if (!IsAdmin(httpContext))
            return Results.Unauthorized();
        if (!env.IsDevelopment()) return Results.Unauthorized();
        var db = sp.GetRequiredService<AppDbContext>();
        var sqlCommands = new[]
        {
            "IF OBJECT_ID(N'__EFMigrationsHistory') IS NULL BEGIN CREATE TABLE [__EFMigrationsHistory] ([MigrationId] nvarchar(150) NOT NULL, [ProductVersion] nvarchar(32) NOT NULL, CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])); END;",
            "IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId='20250731174441_initial') INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('20250731174441_initial','9.0.0');",
            "IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId='20250810222145_v9') INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('20250810222145_v9','9.0.0');",
            "IF COL_LENGTH('FlashCard','Title') IS NULL ALTER TABLE FlashCard ADD Title NVARCHAR(MAX) NULL;",
            "IF COL_LENGTH('FlashCard','SubjectsId') IS NULL ALTER TABLE FlashCard ADD SubjectsId INT NULL;",
            "IF COL_LENGTH('FlashCard','SubjectsId') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_FlashCard_SubjectsId' AND object_id = OBJECT_ID('FlashCard')) CREATE INDEX IX_FlashCard_SubjectsId ON FlashCard(SubjectsId);",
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

    private static bool IsAdmin(HttpContext httpContext)
    {
        return httpContext.User.Claims.Any(c =>
            (c.Type == ClaimTypes.Role && c.Value == "admin") ||
            (c.Type == "role" && c.Value == "admin") ||
            (c.Type == "admin" && c.Value == "true"));
    }
}

