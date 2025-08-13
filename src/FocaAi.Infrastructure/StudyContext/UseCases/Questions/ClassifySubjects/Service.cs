using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects.Contracts;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;
using System.Text;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.ClassifySubjects;

public sealed class Service(ChatClient client, ILogger<Service> logger) : IService
{
    private static readonly LawSubject[] _subjects = Enum.GetValues<LawSubject>();

    private static string BuildPrompt(string statement, string a, string b, string c, string d)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Você é um classificador de questões jurídicas. Retorne somente o IDENTIFICADOR numérico do enum correspondente à área do direito mais relevante da questão.");
        sb.AppendLine("Enum (valor = nome):");
        foreach (var s in _subjects)
            sb.AppendLine(((int)s) + " = " + s);
        sb.AppendLine();
        sb.AppendLine("Questão:");
        sb.AppendLine(statement.Trim());
        sb.AppendLine("Alternativas:");
        sb.AppendLine("A) " + a);
        sb.AppendLine("B) " + b);
        sb.AppendLine("C) " + c);
        sb.AppendLine("D) " + d);
        sb.AppendLine();
        sb.AppendLine("Responda apenas com o número do enum. Se não tiver certeza absoluta, escolha a opção mais ampla adequada.");
        return sb.ToString();
    }

    public async Task<LawSubject?> ClassifyAsync(string statement, string a, string b, string c, string d, CancellationToken ct)
    {
        try
        {
            var prompt = BuildPrompt(statement, a, b, c, d);
            var response = await client.CompleteChatAsync([
                new UserChatMessage(prompt)
            ], new ChatCompletionOptions { Temperature = 0.0f, MaxOutputTokenCount = 8 }, ct);

            var content = response.Value.Content[0].Text.Trim();
            var digits = new string(content.TakeWhile(ch => char.IsDigit(ch)).ToArray());
            if (int.TryParse(digits, out var num))
            {
                if (Enum.IsDefined(typeof(LawSubject), num))
                    return (LawSubject)num;
            }
            foreach (var s in _subjects)
            {
                if (content.IndexOf(s.ToString(), StringComparison.OrdinalIgnoreCase) >= 0)
                    return s;
            }
            logger.LogWarning("Falha ao interpretar classificação: {Content}", content);
            return null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao classificar questão");
            return null;
        }
    }
}
