using FocaAi.Domain.SharedContext.Entities;

namespace FocaAi.Domain.StudyContext.Entities;

public class Exam : Entity
{
    protected Exam(){}
    public ICollection<Question> Questions { get; private set; } = new List<Question>();
    public string Name { get; private set; } = String.Empty;
    public DateOnly Year { get; private set; }
    
}