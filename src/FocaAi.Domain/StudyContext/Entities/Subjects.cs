using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.Entities;

public class Subjects
{
    protected Subjects() { }


    public int Id { get; private set; }

    // Construtor principal
    public Subjects(LawSubject areaDoDireito)
    {
        AreaDoDireito = areaDoDireito;
    }

    public LawSubject AreaDoDireito { get; private set; }
    

    // Propriedade de navegação para EF Core
    public ICollection<Question> Questions { get; private set; } = new List<Question>();
}