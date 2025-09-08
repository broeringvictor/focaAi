using FocaAi.Domain.SharedContext.Aggregates.Abstractions;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Domain.IdentityContext.Entities;

/// <summary>
///     Representa um usuário no sistema. Responsável pela autenticação,
///     gerenciamento de perfil e permissões.
/// </summary>
public class ExtendIdentityUser : IdentityUser<Guid>, IAggregateRoot
{
    public string? FullName { get; set; } = string.Empty;

    public string? PictureUrl { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    public DateTime? LastUpdated { get; set; }
    public DateTime? CreatedDate { get; set; }


    public ICollection<UserQuestionProgress> UserQuestionProgresses { get; private set; } =
        new List<UserQuestionProgress>();
}