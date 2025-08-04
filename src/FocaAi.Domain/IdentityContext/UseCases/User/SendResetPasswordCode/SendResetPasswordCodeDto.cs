using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode;

/// <summary>
/// Verificação de e-mail
/// </summary>
public class SendResetPasswordCodeDto
{

   [Required(ErrorMessage = "O campo {0} é obrigatório.")]
   [EmailAddress(ErrorMessage = "E-mail inválido" )]
   public required string Email {get; set;}
   



   
}