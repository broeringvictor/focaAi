using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Register;

/// <summary>
/// DTO para criação de um FlashCard baseado em markdown.
/// </summary>
public class CreateUserDto
{

    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome completo deve ter entre 2 e 100 caracteres.")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "O nome completo deve conter apenas letras e espaços.")]
    public string? FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;
    
    [Required] public string Password { get; set; } = string.Empty;    
    
    public bool IsPersistent  { get; set; } = true;
}
