using System.ComponentModel.DataAnnotations;

namespace FocaAi.Application.IdentityContext.UseCases.Auth.Login;

/// <summary>
///     Dto for creating a user.
/// </summary>
public class LoginDto
{
    [Required(ErrorMessage = "A senha é obrigatória.")]
    public required string Password { get; set; }

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress]
    public required string Email { get; set; }

    public bool IsPersistent { get; set; } = true;
}