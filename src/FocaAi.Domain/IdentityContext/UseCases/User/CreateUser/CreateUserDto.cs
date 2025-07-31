using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.IdentityContext.ValueObjects;

namespace FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;

/// <summary>
/// Dto for creating a user.
/// </summary>
public class CreateUserDto
{
   [Required(ErrorMessage = "O nome completo é obrigatório.")]
   [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome completo deve ter entre 2 e 100 caracteres.")]
   [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "O nome completo deve conter apenas letras e espaços.")]
   public required string FullName { get; set; }
   
   [Required(ErrorMessage = "O nome de usuário é obrigatório.")]
   [EmailAddress]
   public required Email Email {get; set;}
   
   [Required(ErrorMessage = "A senha é obrigatória.")]
   [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
   [MaxLength(16, ErrorMessage = "A senha deve ter no máximo 16 caracteres.")]

   public required Password Password {get; set;}
   
}