using FocaAi.Domain.StudyContext.Entities;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using FocaAi.Domain.IdentityContext.ValueObjects;

namespace FocaAi.Domain.IdentityContext.Entities;

/// <summary>
/// Representa um usuário no sistema. Responsável pela autenticação,
/// gerenciamento de perfil e permissões.
/// </summary>
public class User : IdentityUser<long>
{
    /// <summary>
    /// Construtor para a hidratação da entidade pelo ORM.
    /// </summary>
    public User() { }
   
    public string FullName { get; private set; } = string.Empty;

    // As propriedades Email, PasswordHash, Roles e IsActive (via LockoutEnabled)
    // são agora gerenciadas pela classe base IdentityUser.

    public ICollection<UserQuestionProgress> UserQuestionProgresses { get; private set; } = new List<UserQuestionProgress>();

    
    private PersonalInformation? PersonalInformation { get; set; }

    public static string FormatName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return fullName;

        return string.Join(" ", fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(name => char.ToUpper(name[0]) + name.Substring(1).ToLower()));
    }
}