using System.Text;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects.Contracts;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.ClassifySubjects;

public sealed class Service(ChatClient client, ILogger<Service> logger) : IService
{
    private static readonly LawSubject[] _subjects = Enum.GetValues<LawSubject>();

    public async Task<LawSubject?> ClassifyAsync(string statement, string a, string b, string c, string d,
        CancellationToken ct)
    {
        try
        {
            var prompt = BuildPrompt(statement, a, b, c, d);
            var response = await client.CompleteChatAsync([
                new UserChatMessage(prompt)
            ], new ChatCompletionOptions { }, ct);
            Console.WriteLine(response.Value.Content[0].Text);

            var content = response.Value.Content[0].Text.Trim();
            var digits = new string(content.TakeWhile(ch => char.IsDigit(ch)).ToArray());
            if (int.TryParse(digits, out var num))
                if (Enum.IsDefined(typeof(LawSubject), num))
                    return (LawSubject)num;
            foreach (var s in _subjects)
                if (content.IndexOf(s.ToString(), StringComparison.OrdinalIgnoreCase) >= 0)
                    return s;
            logger.LogWarning("Falha ao interpretar classificação: {Content}", content);
            return null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao classificar questão");
            return null;
        }
    }

    private static string BuildPrompt(string statement, string a, string b, string c, string d)
    {
        var sb = new StringBuilder();
        sb.AppendLine(
            "Você é um classificador especialista de questões jurídicas, com a precisão de um examinador de concursos. Sua tarefa é analisar a questão, diferenciar entre Direito Material e Processual, e entre áreas correlatas, para então retornar SOMENTE o IDENTIFICADOR numérico do enum mais apropriado.");

        // --- MELHORIA 1: Análise mais detalhada ---
        sb.AppendLine("\n--- ANÁLISE OBRIGATÓRIA ---");
        sb.AppendLine(
            "1. **Material vs. Processual:** O foco é na norma em si (o direito, a definição de um crime, um contrato) ou nas regras para exercer esse direito em juízo (prazos, recursos, procedimentos)?");
        sb.AppendLine(
            "2. **Geral vs. Específico:** A questão é regida por uma lei geral (ex: Código Civil) ou por uma legislação especial (ex: Código de Defesa do Consumidor)? A lei especial sempre prevalece sobre a geral.");
        sb.AppendLine(
            "3. **Núcleo do Problema:** Qual é a relação jurídica central? É uma relação entre particulares (Civil)? Entre empresa e consumidor (Consumidor)? Entre empregado e empregador (Trabalho)? Ou envolvendo o Estado e seus atos (Administrativo/Constitucional/Tributário)?");

        sb.AppendLine("\n--- EXEMPLOS DE RACIOCÍNIO ---");

        sb.AppendLine("Exemplo 1 (Penal vs. Processo Penal):");
        sb.AppendLine("Questão: '...descreve os elementos essenciais para a configuração do crime de estelionato...'");
        sb.AppendLine("Raciocínio: A questão pede a DEFINIÇÃO de um crime. Isso é Direito Material Penal.");
        sb.AppendLine("Resposta: 11");

        sb.AppendLine("\nExemplo 2 (Penal vs. Processo Penal):");
        sb.AppendLine("Questão: '...qual o prazo para o oferecimento do recurso de apelação...'");
        sb.AppendLine(
            "Raciocínio: A questão é sobre um PRAZO RECURSAL, uma regra do processo. Isso é Direito Processual Penal.");
        sb.AppendLine("Resposta: 17");

        sb.AppendLine("\nExemplo 3 (Civil/Família vs. Criança e Adolescente):");
        sb.AppendLine("Questão: '...regime da comunhão parcial de bens, conforme o Código Civil.'");
        sb.AppendLine(
            "Raciocínio: O tema é regime de bens no casamento, núcleo do Direito de Família, contido no Direito Civil. A fonte é o Código Civil.");
        sb.AppendLine("Resposta: 3");

        sb.AppendLine("\nExemplo 4 (Civil/Família vs. Criança e Adolescente):");
        sb.AppendLine(
            "Questão: '...colocação em família substituta, nos termos do Estatuto da Criança e do Adolescente (ECA)...'");
        sb.AppendLine(
            "Raciocínio: Embora envolva família, o foco é um instituto (família substituta) sob a ótica da lei ESPECIAL (ECA), que prevalece sobre a geral. A área correta é Direito da Criança e do Adolescente.");
        sb.AppendLine("Resposta: 5");

        // --- MELHORIA 2: Adicionar exemplos de fronteira ---
        sb.AppendLine("\nExemplo 5 (Civil vs. Empresarial):");
        sb.AppendLine(
            "Questão: 'Quatro pessoas constituíram uma sociedade para prestação de serviços, mas não arquivaram o ato constitutivo. Qual regime jurídico se aplica?'");
        sb.AppendLine(
            "Raciocínio: A questão trata de uma 'sociedade em comum'. Embora as regras estejam no Código Civil, o núcleo do problema é a organização de uma ATIVIDADE ECONÔMICA, tema central do Direito Empresarial.");
        sb.AppendLine("Resposta: 8");

        sb.AppendLine("\nExemplo 6 (Constitucional vs. Administrativo):");
        sb.AppendLine(
            "Questão: 'Servidor público foi exonerado de cargo em comissão. O ato foi motivado por faltas, mas o servidor provou que cumpriu a jornada. O ato de exoneração é válido?'");
        sb.AppendLine(
            "Raciocínio: A questão analisa a validade de um ATO ADMINISTRATIVO específico (exoneração) e a aplicação da teoria dos motivos determinantes. O foco não está nos princípios constitucionais da administração de forma abstrata, mas em sua aplicação prática. Isso é Direito Administrativo.");
        sb.AppendLine("Resposta: 1");

        // --- MELHORIA 3: Adicionar dicas de especialista ---
        sb.AppendLine("\n--- REGRAS DE DESEMPATE ---");
        sb.AppendLine(
            "- **Foco no Problema, Não na Fonte:** Uma questão pode citar a Constituição, mas ser de Direito Tributário se o núcleo for a discussão de um imposto. Uma questão pode citar o Código Civil, mas ser de Direito Empresarial se tratar da atividade da empresa.");
        sb.AppendLine(
            "- **Processual Prevalece sobre Material (em questões de processo):** Se a questão é sobre qual RECURSO cabe em uma ação de despejo, o tema é Processo Civil (15), e não Direito Civil (3).");

        sb.AppendLine("\n--- LISTA DE ENUMS ---");
        foreach (var s in _subjects)
            sb.AppendLine((int)s + " = " + s);

        sb.AppendLine("\n--- SUA TAREFA ---");
        sb.AppendLine("Questão para classificar:");
        sb.AppendLine(statement.Trim());
        sb.AppendLine("Alternativas:");
        sb.AppendLine("A) " + a);
        sb.AppendLine("B) " + b);
        sb.AppendLine("C) " + c);
        sb.AppendLine("D) " + d);
        sb.AppendLine();
        sb.AppendLine("Responda apenas com o número do enum:");
        Console.WriteLine(sb.ToString()); // Descomentar para debug
        
        return sb.ToString();
    }


}