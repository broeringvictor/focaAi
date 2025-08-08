
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FocaAi.Domain.StudyContext.Entities;

/// <summary>
/// Representa um cluster semântico de questões.
/// Esta entidade não herda da classe base 'Entity' pois sua chave primária (Id)
/// é um 'int' definido por um processo externo de Machine Learning.
/// </summary>
public class TopicCluster
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)] // Impede o BD de tentar gerar o Id
    public int Id { get; private set; }

    public string? Name { get; private set; }

    public string? Description { get; private set; }

    // --- NOVA PROPRIEDADE ---
    // Adiciona a referência para a Área do Direito.
    // O script Python usará esta coluna para garantir que os clusters
    // sejam únicos por área.
    public int AreaDoDireitoId { get; private set; }

    // Construtor para o EF e para criação
    // --- CONSTRUTOR ATUALIZADO ---
    public TopicCluster(int id, int areaDoDireitoId, string? name = null, string? description = null)
    {
        Id = id;
        AreaDoDireitoId = areaDoDireitoId; // Atribui o novo valor
        Name = name;
        Description = description;
    }

    // Adicione um construtor protegido para o EF Core, se necessário
    protected TopicCluster() { }
}