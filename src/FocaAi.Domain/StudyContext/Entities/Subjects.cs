using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.Entities;

public class Subjects : Entity
{
    protected Subjects() { }

    // Construtor principal
    public Subjects(LawSubject areaDoDireito)
    {
        AreaDoDireito = areaDoDireito;
    }

    public LawSubject AreaDoDireito { get; private set; }
    
    public ICollection<Tag> Tags { get; private set; } = new List<Tag>();

    // Propriedade de navegação para EF Core
    public ICollection<Question> Questions { get; private set; } = new List<Question>();
}