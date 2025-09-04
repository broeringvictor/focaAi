// ReSharper disable InconsistentNaming
using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.Enums;

/// <summary>
/// Origem / tipo do instrumento normativo.
/// Expandido para abranger mais fontes do direito brasileiro.
/// </summary>
public enum LawSource
{
    [Display(Name = "Constituição Federal")]
    CONSTITUICAO_FEDERAL = 1,

    [Display(Name = "Emenda Constitucional")]
    EMENDA_CONSTITUCIONAL = 2,

    [Display(Name = "Lei Complementar")]
    LEI_COMPLEMENTAR = 3,

    [Display(Name = "Lei Ordinária")]
    LEI_ORDINARIA = 4,

    [Display(Name = "Medida Provisória")]
    MEDIDA_PROVISORIA = 5,

    [Display(Name = "Decreto Legislativo")]
    DECRETO_LEGISLATIVO = 6,

    [Display(Name = "Decreto")]
    DECRETO = 7,

    [Display(Name = "Resolução")]
    RESOLUCAO = 8,

    [Display(Name = "Portaria")]
    PORTARIA = 9,

    [Display(Name = "Instrução Normativa")]
    INSTRUCAO_NORMATIVA = 10,

    // --- Códigos ---
    [Display(Name = "Código Civil")]
    CODIGO_CIVIL = 20,

    [Display(Name = "Código de Processo Civil")]
    CODIGO_PROCESSO_CIVIL = 21,

    [Display(Name = "Código Penal")]
    CODIGO_PENAL = 22,

    [Display(Name = "Código de Processo Penal")]
    CODIGO_PROCESSO_PENAL = 23,

    [Display(Name = "Código Tributário Nacional")]
    CODIGO_TRIBUTARIO_NACIONAL = 24,

    [Display(Name = "Consolidação das Leis do Trabalho")]
    CLT = 25,

    [Display(Name = "Código de Defesa do Consumidor")]
    CODIGO_DEFESA_CONSUMIDOR = 26,

    [Display(Name = "Código de Trânsito Brasileiro")]
    CODIGO_TRANSITO_BRASILEIRO = 27,

    // --- Súmulas e Jurisprudência ---
    [Display(Name = "Súmula Vinculante do STF")]
    SUMULA_VINCULANTE_STF = 40,

    [Display(Name = "Súmula do STF")]
    SUMULA_STF = 41,

    [Display(Name = "Súmula do STJ")]
    SUMULA_STJ = 42,

    [Display(Name = "Súmula do TST")]
    SUMULA_TST = 43,

    [Display(Name = "Orientação Jurisprudencial do TST")]
    OJ_TST = 44,

    [Display(Name = "Informativo STF")]
    INFO_STF = 45,

    [Display(Name = "Informativo STJ")]
    INFO_STJ = 46
}