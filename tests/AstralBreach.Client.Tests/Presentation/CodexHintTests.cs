using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CodexHintTests
{
    [Fact]
    public void ABadgeTooltipNamesTheEntryItOpens() =>
        Assert.Equal("Thorns — Click to open Codex", CodexHint.ForEntry(GlossaryLookup.FindById("thorns")));

    [Fact]
    public void ABadgeTooltipWithoutAnEntryOnlySaysToClick() => Assert.Equal("Click to open Codex", CodexHint.ForEntry(null));

    [Fact]
    public void APillTooltipPutsTheHintAfterItsReading() =>
        Assert.Equal("Reading\n\nClick to open Codex.", CodexHint.AfterReading("Reading"));

    [Theory]
    [InlineData(null, "Click to open Trait & Keyword Codex")]
    [InlineData(" ", "Click to open Trait & Keyword Codex")]
    [InlineData("+2 ATK", "+2 ATK\n\nClick to open Trait & Keyword Codex")]
    public void ATraitTooltipLeadsWithItsBonusWhenItHasOne(string? bonus, string expected) => Assert.Equal(expected, CodexHint.ForTrait(bonus));
}
