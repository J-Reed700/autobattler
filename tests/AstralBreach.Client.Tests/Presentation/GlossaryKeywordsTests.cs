using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class GlossaryKeywordsTests
{
    [Fact]
    public void ListsEachEntryOnceInOrderOfFirstMention()
    {
        IReadOnlyList<GlossaryEntry> entries = GlossaryKeywords.In("Stasis, then Freeze, then Stasis again.");

        Assert.Equal(["stasis", "freeze"], entries.Select(entry => entry.Id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("nothing of note here")]
    public void ListsNothingForTextThatNamesNoEntry(string? text) => Assert.Empty(GlossaryKeywords.In(text));
}
