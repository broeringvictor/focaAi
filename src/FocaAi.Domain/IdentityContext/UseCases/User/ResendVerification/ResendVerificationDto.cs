using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification;


public class ResendVerificationDto
{

 
   [Required(ErrorMessage = "O e-mail é obrigatório.")]
   [EmailAddress]
   public required string Email {get; set;}
   
}