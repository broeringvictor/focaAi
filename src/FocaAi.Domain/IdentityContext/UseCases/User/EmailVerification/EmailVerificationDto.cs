using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification;

/// <summary>
/// Verificação de e-mail
/// </summary>
public class EmailVerificationDto
{
   [Length(6,6, ErrorMessage = "O código de verificação deve ter exatamente 6 caracteres.")]
   [Required(ErrorMessage = "Código de verificação é obrigatório.")]
   public required string VerificationCode {get; set;}
   
   [Required(ErrorMessage = "O e-mail é obrigatório.")]
   [EmailAddress]
   public required string Email {get; set;}
   
}