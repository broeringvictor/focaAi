using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.IdentityContext.Attributes;

namespace FocaAi.Domain.IdentityContext.DTOs
{
    public class RegisterUserDto() : LoginUserDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha não pode estar em branco.")]
        [RegularExpression(
            @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[!@#$%^&*()-=_+|\[\]{};:'"",.<>?]).{8,}$",
            ErrorMessage = "A senha deve ter no mínimo 8 caracteres, uma letra maiúscula, uma minúscula, um número e um caractere especial."
        )]
        public string Password { get; set; } = string.Empty;
    }
}
