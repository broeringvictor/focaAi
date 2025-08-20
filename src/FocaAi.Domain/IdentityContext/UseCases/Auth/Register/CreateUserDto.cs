using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Register;

// O DTO com as validações de dados para o registro.
public class CreateUserDto
{
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome completo deve ter entre 2 e 100 caracteres.")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "O nome completo deve conter apenas letras e espaços.")]
    public string? FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Compare(nameof(Password), ErrorMessage = "As senhas não conferem.")]
    public string ConfirmPassword { get; set; } = string.Empty;
    
    [Required] 
    public string Password { get; set; } = string.Empty;
}