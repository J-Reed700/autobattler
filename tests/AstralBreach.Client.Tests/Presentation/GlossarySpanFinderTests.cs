using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class GlossarySpanFinderTests
{
    [Fact]
    public void FindsNamesLeftToRight()
    {
        IReadOnlyList<GlossarySpan> spans = GlossarySpanFinder.Find("Freeze then Stasis", excludeId: null);

        Assert.Equal([(0, "freeze"), (12, "stasis")], spans.Select(span => (span.Start, span.Entry.Id)));
    }

    [Fact]
    public void NeverOverlapsTwoNames()
    {
        IReadOnlyList<GlossarySpan> spans = GlossarySpanFinder.Find("Plasma Burn Eclipse Trait", excludeId: null);

        Assert.Equal(spans.OrderBy(span => span.Start), spans);
        Assert.All(spans.Zip(spans.Skip(1)), pair => Assert.True(pair.First.Start + pair.First.Length <= pair.Second.Start));
    }

    [Fact]
    public void SkipsTheExcludedEntry() => Assert.Empty(GlossarySpanFinder.Find("Stasis", excludeId: "STASIS"));
}
