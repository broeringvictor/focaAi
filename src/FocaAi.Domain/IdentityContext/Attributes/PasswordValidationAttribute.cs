using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace FocaAi.Domain.IdentityContext.Attributes
{
    public class PasswordValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string password)
            {
                return new ValidationResult("Password must be a string.");
            }

            var regex = new Regex(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[!@#$%^&*()-=_+|\\[\]{};:'"",.<>?]).{8,}$");

            if (!regex.IsMatch(password))
            {
                return new ValidationResult("Password must contain at least one uppercase letter, one lowercase letter, one digit, one special character, and be at least 8 characters long.");
            }

            return ValidationResult.Success;
        }
    }
}
