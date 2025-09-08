using FocaAi.Domain.StudyContext.Entities.Questions;

namespace FocaAi.Domain.StudyContext.Entities;

public class Exam
{
    protected Exam()
    {
    }

    public Exam(string name, DateOnly year)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nome do exame é obrigatório", nameof(name));
        Name = name.Trim();
        Year = year;
    }

    public int Id { get; set; }
    public ICollection<Question> Questions { get; private set; } = new List<Question>();
    public string Name { get; private set; } = string.Empty;
    public DateOnly Year { get; private set; }
}