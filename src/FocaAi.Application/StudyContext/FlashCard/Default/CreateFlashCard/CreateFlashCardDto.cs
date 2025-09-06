using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard;

/// <summary>
///     DTO para criação de um Flashcard baseado em markdown.
/// </summary>
public class CreateFlashCardDto
{
    // Statement agora opcional
    [StringLength(200000, MinimumLength = 0, ErrorMessage = "O statement deve ter até 200000 caracteres.")]
    public string? Statement { get; set; }

    [Required(ErrorMessage = "Título é obrigatório.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 120 caracteres.")]
    public string Title { get; set; } = null!;

    // SubjectsId continua obrigatório
    [Required(ErrorMessage = "SubjectsId é obrigatório.")]
    [EnumDataType(typeof(LawSubject), ErrorMessage = "SubjectsId inválido.")]
    public LawSubject? SubjectsId { get; set; }
}