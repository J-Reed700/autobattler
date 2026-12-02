using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CodexHintTests
{
    [Fact]
    public void ABadgeTooltipNamesTheEntryItOpens() =>
        Assert.Equal("Thorns — Click to open Codex", CodexHint.ForEntry(GlossaryLookup.Get("thorns")));

    [Fact]
    public void APillTooltipPutsTheHintAfterItsReading() =>
        Assert.Equal("Reading\n\nClick to open Codex", CodexHint.AfterReading("Reading"));

    [Theory]
    [InlineData(null, "Click to open Codex")]
    [InlineData(" ", "Click to open Codex")]
    [InlineData("+2 ATK", "+2 ATK\n\nClick to open Codex")]
    public void ATraitTooltipLeadsWithItsBonusWhenItHasOne(string? bonus, string expected) => Assert.Equal(expected, CodexHint.ForTrait(bonus));
}
