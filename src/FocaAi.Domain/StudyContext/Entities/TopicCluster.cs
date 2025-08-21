using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FocaAi.Domain.StudyContext.Entities;

/// <summary>
///     Representa um cluster semântico de questões.
///     Esta entidade não herda da classe base 'Entity' pois sua chave primária (Id)
///     é um 'int' definido por um processo externo de Machine Learning.
/// </summary>
public class TopicCluster
{
    public TopicCluster(int id, int areaDoDireitoId, string? name = null, string? description = null)
    {
        Id = id;
        Name = name;
    }

    // Adicione um construtor protegido para o EF Core, se necessário
    protected TopicCluster()
    {
    }

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)] // Impede o BD de tentar gerar o Id
    public int Id { get; private set; }

    public string? Name { get; private set; }
}