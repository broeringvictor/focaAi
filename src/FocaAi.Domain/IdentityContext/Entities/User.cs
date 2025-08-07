using FocaAi.Domain.IdentityContext.ValueObjects;
using FocaAi.Domain.SharedContext.Entities;
using System.Data;
using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Domain.IdentityContext.Entities;

/// <summary>
/// Representa um usuário no sistema. Responsável pela autenticação, 
/// gerenciamento de perfil e permissões.
/// </summary>
public class User : Entity
{
    /// <summary>
    /// Construtor para a hidratação da entidade pelo ORM.
    /// </summary>
    protected User() { }

    /// <summary>
    /// Cria uma nova instância de um usuário.
    /// </summary>
    /// <param name="fullName">O nome completo do usuário.</param>
    /// <param name="email">O e-mail do usuário, que será usado para login.</param>
    /// <param name="password">A senha do usuário (já encapsulada no Value Object).</param>

    public User(string fullName, Email email, Password password)
    {

        FullName = fullName;
        Email = email;
        Password = password;
        
    }

    /// <summary>
    /// O nome completo do usuário.
    /// </summary>
    public string FullName { get; private set; } = string.Empty;

    /// <summary>
    /// O e-mail do usuário. É único e utilizado como identificador para login.
    /// </summary>
    public Email Email { get; private set; } = null!;


    public Password Password { get; private set; } = null!;
    
    /// <summary>
    /// Indica se o usuário está ativo no sistema. Usuários inativos não podem fazer login.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// As permissões (Roles) associadas a este usuário.
    /// </summary>
    public List<Role> Roles { get; private set; } = new();
    
    // Dentro da sua classe User.cs
    public ICollection<UserQuestionProgress> UserQuestionProgresses { get; private set; } = new List<UserQuestionProgress>();

    /// <summary>
    /// Informações pessoais adicionais do usuário.
    /// </summary>
    private PersonalInformation? PersonalInformation { get; set; }

    /// <summary>
    /// Altera a senha do usuário a partir de um fluxo de recuperação (ex: "esqueci minha senha").
    /// </summary>
    /// <param name="plainTextPassword">A nova senha em texto plano.</param>
    /// <param name="code">O código de verificação enviado ao usuário.</param>
    /// <exception cref="Exception">Lançada se o código de restauração for inválido.</exception>
    public void UpdatePassword(string plainTextPassword, string code)
    {
        // A comparação deve ser robusta, ignorando espaços e diferenças de maiúsculas/minúsculas.
        if (!string.Equals(code.Trim(), Password.ResetCode.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new Exception("Código de restauração inválido.");

        var newPassword = new Password(plainTextPassword);
        Password = newPassword;
    }

    /// <summary>
    /// Altera a senha do usuário quando ele já está autenticado.
    /// </summary>
    /// <param name="plainTextPassword">A nova senha em texto plano.</param>
    public void ChangePassword(string plainTextPassword)
    {
        var newPassword = new Password(plainTextPassword);
        Password = newPassword;
    }
    
    /// <summary>
    /// Atualiza o e-mail do usuário.
    /// </summary>
    /// <param name="newEmail">O novo objeto de valor Email.</param>
    public void UpdateEmail(Email newEmail)
    {
        // Aqui você pode adicionar validações, como verificar se o e-mail já existe, antes de atribuir.
        Email = newEmail;
    }

    /// <summary>
    /// Ativa a conta do usuário.
    /// Não implementado. TODO: Implementar lógica de ativação, como enviar e-mail de verificação.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Desativa a conta do usuário, impedindo o login.
    /// Não implementado. TODO: Implementar lógica de ativação, como enviar e-mail de verificação.
    /// </summary>
    public void Deactivate() => IsActive = false;

    public static string FormatName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return fullName;

        return string.Join(" ", fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(name => char.ToUpper(name[0]) + name[1..].ToLower()));
    }
}