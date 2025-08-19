using FocaAi.Domain.StudyContext.Entities;
using Microsoft.AspNetCore.Identity;
using FocaAi.Domain.IdentityContext.ValueObjects;

namespace FocaAi.Domain.IdentityContext.Entities;

/// <summary>
/// Representa um usuário no sistema. Responsável pela autenticação,
/// gerenciamento de perfil e permissões.
/// </summary>
public class ExtendIdentityUser : IdentityUser<long>
{
    public string? FullName { get; set; } = string.Empty;
    public string? PictureUrl { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    public DateTime? LastUpdated { get; set; }
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    
    // As propriedades Email, PasswordHash, Roles etc. são gerenciadas pela classe base.
    
    public ICollection<UserQuestionProgress> UserQuestionProgresses { get; private set; } = new List<UserQuestionProgress>();
}