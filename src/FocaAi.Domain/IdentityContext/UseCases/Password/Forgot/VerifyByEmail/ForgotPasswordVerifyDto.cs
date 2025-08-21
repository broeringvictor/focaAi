using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.IdentityContext.UseCases.Password.Forgot.VerifyByEmail;

public class ForgotPasswordVerifyDto
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    public required string Token { get; set; }

    [Required]
    [MinLength(8)]
    public required string NewPassword { get; set; }
}

