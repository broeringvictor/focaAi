namespace FocaAi.Domain.IdentityContext.DTOs
{
    public class UpdateUserDetailsDto()
    {
        public string FullName { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
   
    }
}
