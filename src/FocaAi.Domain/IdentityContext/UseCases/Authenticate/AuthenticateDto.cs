using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.IdentityContext.ValueObjects;

namespace FocaAi.Domain.IdentityContext.UseCases.Authenticate;

/// <summary>
/// Dto for creating a user.
/// </summary>
public class AuthenticateDto
{
   
   [Required(ErrorMessage = "A senha é obrigatória.")]
   [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
   [MaxLength(16, ErrorMessage = "A senha deve ter no máximo 16 caracteres.")]

   public required Password Password {get; set;}
   
   [Required(ErrorMessage = "O e-mail é obrigatório.")]
   [EmailAddress]
   public required Email Email {get; set;}
   
}