using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.IdentityContext.DTOs
{
    public class LoginUserDto()
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
        public bool IsPersistent  { get; set; } = false;
    }
}
