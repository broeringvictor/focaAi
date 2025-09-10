using System;
using FocaAi.Domain.StudyContext.ValueObjects;
using Xunit;

namespace FocaAi.Domain.Tests.StudyContext.ValueObjects;

public class StatementTest
{
    [Fact]
    public void ShouldCreate_Create_ShouldTrimAndStore_Value()
    {
        var vo = Statement.Create("  Texto de Teste  \n");
        Assert.Equal("Texto de Teste", vo.Value);
    }

    [Fact]
    public void ShouldCreate_Create_ShouldThrow_WhenEmpty()
    {
        Assert.Throws<ArgumentException>(() => Statement.Create("   \t"));
    }

    [Fact]
    public void ShouldUpdate_Update_ShouldReturnNewInstance_WithNewValue()
    {
        var original = Statement.Create("Primeiro");
        var updated = original.Update("Segundo");
        Assert.NotSame(original, updated);
        Assert.Equal("Segundo", updated.Value);
        Assert.Equal("Primeiro", original.Value); // imutabilidade
    }
}
