using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.IdentityContext.UseCases.Requests
{
    public class RegisterUserModel() : LoginUserModel
    {
       
        public string? FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
        
        
        
        
        

    }
}
