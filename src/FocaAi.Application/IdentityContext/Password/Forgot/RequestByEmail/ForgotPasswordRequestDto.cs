using System.ComponentModel.DataAnnotations;

namespace FocaAi.Application.IdentityContext.Password.Forgot.RequestByEmail;

public class ForgotPasswordRequestDto
{
    [Required] [EmailAddress] public required string Email { get; set; }
}