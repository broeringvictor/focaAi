using Xunit;

namespace TestxUnit;

public class SmokeTests
{
    [Fact]
    public void True_IsTrue()
    {
        Assert.True(true);
    }
}