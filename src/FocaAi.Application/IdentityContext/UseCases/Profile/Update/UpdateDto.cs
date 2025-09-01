using System.ComponentModel.DataAnnotations;

namespace FocaAi.Application.IdentityContext.UseCases.Profile.Update;

/// <summary>
///     DTO específico do caso de uso de atualização de perfil.
/// </summary>
public class UpdateDto
{
    public string? FullName { get; set; }

    [EmailAddress] public string? Email { get; set; }

    public string? PictureUrl { get; set; }
}