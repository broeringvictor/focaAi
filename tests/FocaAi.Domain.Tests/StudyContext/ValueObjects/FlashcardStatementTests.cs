using System;
using FocaAi.Domain.StudyContext.ValueObjects;
using Xunit;

namespace FocaAi.Domain.Tests.StudyContext.ValueObjects;

public class FlashcardStatementTests
{
    [Fact]
    public void Create_ShouldTrimAndStore_Value()
    {
        var vo = FlashcardStatement.Create("  Texto de Teste  \n");
        Assert.Equal("Texto de Teste", vo.Value);
    }

    [Fact]
    public void Create_ShouldThrow_WhenEmpty()
    {
        Assert.Throws<ArgumentException>(() => FlashcardStatement.Create("   \t"));
    }

    [Fact]
    public void Update_ShouldReturnNewInstance_WithNewValue()
    {
        var original = FlashcardStatement.Create("Primeiro");
        var updated = original.Update("Segundo");
        Assert.NotSame(original, updated);
        Assert.Equal("Segundo", updated.Value);
        Assert.Equal("Primeiro", original.Value); // imutabilidade
    }
}

