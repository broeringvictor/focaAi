using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.IdentityContext.ValueObjects;

namespace FocaAi.Domain.IdentityContext.UseCases.Authenticate;

/// <summary>
/// Dto for creating a user.
/// </summary>
public class AuthenticateDto
{
   
   [Required(ErrorMessage = "A senha é obrigatória.")]
   public required string Password {get; set;}
   
   [Required(ErrorMessage = "O e-mail é obrigatório.")]
   [EmailAddress]
   public required string Email {get; set;}
   
}