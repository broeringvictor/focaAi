using FocaAi.Domain.IdentityContext.ValueObjects;
using FocaAi.Domain.SharedContext.Entities;
using System.Data;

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
    /// <exception cref="ArgumentNullException">Lançada se os parâmetros forem nulos.</exception>
    public User(string fullName, Email email, Password password)
    {
        // Garante que a entidade sempre nasça em um estado válido.
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(password);

        FullName = fullName;
        Email = email;
        Password = password;
        IsActive = true; // Por padrão, um novo usuário é ativo.
    }

    /// <summary>
    /// O nome completo do usuário.
    /// </summary>
    public string FullName { get; private set; } = string.Empty;

    /// <summary>
    /// O e-mail do usuário. É único e utilizado como identificador para login.
    /// </summary>
    public Email Email { get; private set; } = null!;

    /// <summary>
    /// A senha do usuário. O acesso é privado para garantir o encapsulamento.
    /// </summary>
    private Password Password { get; set; } = null!;
    
    /// <summary>
    /// Indica se o usuário está ativo no sistema. Usuários inativos não podem fazer login.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// As permissões (Roles) associadas a este usuário.
    /// </summary>
    public List<Role> Roles { get; private set; } = new();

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
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Desativa a conta do usuário, impedindo o login.
    /// </summary>
    public void Deactivate() => IsActive = false;
}