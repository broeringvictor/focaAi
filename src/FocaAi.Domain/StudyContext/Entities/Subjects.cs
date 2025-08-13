using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.Entities;

public class Subjects
{
    protected Subjects() { }
    

    // Construtor principal
    public Subjects(LawSubject areaDoDireito)
    {
        AreaDoDireito = areaDoDireito;
    }

    [Key]
    public LawSubject AreaDoDireito { get; private set; }
    

    // Propriedade de navegação para EF Core
    public ICollection<Question> Questions { get; private set; } = new List<Question>();
}