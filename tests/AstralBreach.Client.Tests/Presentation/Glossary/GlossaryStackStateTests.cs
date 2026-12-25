using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Tests.Presentation.Glossary;

public sealed class GlossaryStackStateTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void ABlankEntryIsRefused(string keywordId) =>
        Assert.Throws<ArgumentException>(() => new GlossaryStackState().Push(keywordId, nowMs: 0));

    [Fact]
    public void PushingAnEntryAlreadyOnTheStackUnwindsToIt()
    {
        var stack = new GlossaryStackState();
        stack.Push("shield", 1);
        stack.Push("stasis", 2);

        stack.Push("shield", 3);

        Assert.Equal(["shield"], stack.Frames.Select(frame => frame.KeywordId));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void PopToRejectsOutOfRangeIndices(int index)
    {
        var stack = new GlossaryStackState();
        stack.Push("shield", 1);
        stack.Push("stasis", 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => stack.PopTo(index));
    }
}
