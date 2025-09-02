using FocaAi.Application.StudyContext.FlashCard.Default.Summary.Contracts;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FocaAi.Application.StudyContext.FlashCard.Default.Summary;

public sealed class Handler(IRepository repository, ILogger<Handler> logger) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        try
        {
            var items = await repository.GetSummaryAsync(command.userId, cancellationToken);
            return new Response("Resumo gerado", items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao gerar resumo de FlashCards para userId={userId}", command.userId);

            var needsMigration = ex.Message.Contains("Invalid column name", StringComparison.OrdinalIgnoreCase) &&
                                 (ex.Message.Contains("CreatedAt", StringComparison.OrdinalIgnoreCase) ||
                                  ex.Message.Contains("UpdatedAt", StringComparison.OrdinalIgnoreCase));

            if (needsMigration)
            {
                var mig = new Response(
                    "Migração pendente: execute 'dotnet ef database update' ou aplique script baseline v11 para adicionar CreatedAt/UpdatedAt e índices.",
                    500);
                mig.SetError("MIGRATION_REQUIRED");
                return mig;
            }

            var debugFlag = Environment.GetEnvironmentVariable("FOCA_DEBUG_SUMMARY");
            var baseMsg = "Falha ao gerar resumo";
            if (!string.IsNullOrWhiteSpace(debugFlag))
                baseMsg += $" | Debug: {ex.GetType().Name}: {ex.Message}";

            var resp = new Response(baseMsg, 500);
            resp.SetError("SUMMARY_ERROR");
            return resp;
        }
    }
}