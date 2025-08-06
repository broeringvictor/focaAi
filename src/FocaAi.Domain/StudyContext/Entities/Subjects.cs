using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.Entities;

public class Subjects : Entity
{
    protected Subjects(){}
   
    
    public LawSubject AreaDoDireito { get; private set; }
    public string Tags { get; private set; } = string.Empty;
    public ICollection<Question> Questions { get; private set; } = new List<Question>();
    
}