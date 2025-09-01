using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
///     Value Object que representa uma imagem, contendo a sua URL e um nome descritivo.
/// </summary>
public record Image : ValueObject
{
    /// <summary>
    ///     Construtor para o Entity Framework.
    /// </summary>
    protected Image()
    {
    }

    /// <summary>
    ///     Cria uma nova instância de uma Imagem.
    /// </summary>
    /// <param name="name">O nome ou identificador da imagem (ex: "principal").</param>
    /// <param name="url">A URL completa da imagem.</param>
    public Image(string name, string url)
    {
        Name = name;
        Url = url;
    }

    /// <summary>
    ///     O nome ou identificador da imagem. Não pode ser nulo ou vazio.
    /// </summary>
    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da imagem é obrigatório.")]
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    ///     A URL completa da imagem.
    /// </summary>
    [Required(ErrorMessage = "A URL da imagem é obrigatória.")]
    public string Url { get; private set; } = string.Empty;
}