using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class GlossaryBbCodeTests
{
    [Fact]
    public void LinksAGlossaryWordToItsEntry()
    {
        string bbCode = GlossaryBbCode.ToClickable("Applies Stasis.");

        Assert.StartsWith("Applies [url=stasis][u][color=#", bbCode, StringComparison.Ordinal);
        Assert.EndsWith("]Stasis[/color][/u][/url].", bbCode, StringComparison.Ordinal);
    }

    [Fact]
    public void LeavesTheExcludedEntryAsPlainText() =>
        Assert.Equal("Stasis", GlossaryBbCode.ToClickable("Stasis", excludeId: "stasis"));

    [Fact]
    public void EscapesABracketInPlainText() =>
        Assert.Equal("[lb]x] and [lb]y]", GlossaryBbCode.ToClickable("[x] and [y]"));

    [Fact]
    public void WritesNothingForNoText() => Assert.Equal(string.Empty, GlossaryBbCode.ToClickable(string.Empty));
}
