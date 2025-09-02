using System.ComponentModel.DataAnnotations;
// ReSharper disable InconsistentNaming

namespace FocaAi.Domain.StudyContext.Enums;

public enum LawSubject
{
    [Display(Name = "Direito Administrativo")]
    DIREITO_ADMINISTRATIVO = 1,

    [Display(Name = "Direito Ambiental")]
    DIREITO_AMBIENTAL = 2,

    [Display(Name = "Direito Civil")]
    DIREITO_CIVIL = 3,

    [Display(Name = "Direito Constitucional")]
    DIREITO_CONSTITUCIONAL = 4,

    [Display(Name = "Direito da Criança e do Adolescente")]
    DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE = 5,

    [Display(Name = "Direito do Consumidor")]
    DIREITO_DO_CONSUMIDOR = 6,

    [Display(Name = "Direito do Trabalho")]
    DIREITO_DO_TRABALHO = 7,

    [Display(Name = "Direito Empresarial")]
    DIREITO_EMPRESARIAL = 8,

    [Display(Name = "Direito Internacional")]
    DIREITO_INTERNACIONAL = 9,

    [Display(Name = "Direito Tributário")]
    DIREITO_TRIBUTARIO = 10,

    [Display(Name = "Direito Penal")]
    DIREITO_PENAL = 11,

    [Display(Name = "Direitos Humanos")]
    DIREITOS_HUMANOS = 12,

    [Display(Name = "Ética")]
    ETICA = 13,

    [Display(Name = "Filosofia do Direito")]
    FILOSOFIA_DO_DIREITO = 14,

    [Display(Name = "Processo Civil")]
    PROCESSO_CIVIL = 15,

    [Display(Name = "Processo do Trabalho")]
    PROCESSO_DO_TRABALHO = 16,

    [Display(Name = "Processo Penal")]
    PROCESSO_PENAL = 17,

    [Display(Name = "Direito Financeiro")]
    DIREITO_FINANCEIRO = 18,

    [Display(Name = "Direito Eleitoral")]
    DIREITO_ELEITORAL = 19,

    [Display(Name = "Direito Previdenciário")]
    DIREITO_PREVIDENCIARIO = 20
}