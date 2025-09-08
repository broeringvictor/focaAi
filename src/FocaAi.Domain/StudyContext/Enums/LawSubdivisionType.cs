// ReSharper disable InconsistentNaming
using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.Enums;

/// <summary>
/// Tipos padronizados de subdivisão normativa para precisão semântica.
/// Controla forma canônica (símbolos) no ValueObject Law.
/// </summary>
public enum LawSubdivisionType
{
    [Display(Name = "Parágrafo")]
    PARAGRAFO = 1,

    [Display(Name = "Inciso")]
    INCISO = 2,

    [Display(Name = "Alínea")]
    ALINEA = 3,

    [Display(Name = "Item")]
    ITEM = 4,

    [Display(Name = "Caput")]
    CAPUT = 5
}

