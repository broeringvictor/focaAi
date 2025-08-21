using FocaAi.Domain.SharedContext.Entities;

namespace FocaAi.Domain.StudyContext.Entities;

public class Tag : Entity
{
    protected Tag()
    {
    }

    public Tag(string name)
    {
        Name = name;
    }

    public required string Name { get; set; }

    // Propriedade de navegação para EF Core
    public ICollection<Subjects> Subjects { get; private set; } = new List<Subjects>();
}