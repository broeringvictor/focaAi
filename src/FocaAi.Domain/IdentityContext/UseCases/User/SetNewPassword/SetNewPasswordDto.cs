using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword;

/// <summary>
/// Verificação de e-mail
/// </summary>
public class SetNewPasswordDto
{
   [Length(6,6, ErrorMessage = "O código de verificação deve ter exatamente 6 caracteres.")]
   [Required(ErrorMessage = "Código de verificação é obrigatório.")]
   public required string VerificationCode {get; set;}
   
   [Required(ErrorMessage = "O e-mail é obrigatório.")]
   [EmailAddress]
   public required string Email {get; set;}
   
   [Required(ErrorMessage = "A senha é obrigatória.")]
   [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
   [MaxLength(16, ErrorMessage = "A senha deve ter no máximo 16 caracteres.")]

   public required string Password {get; set;}
   
}