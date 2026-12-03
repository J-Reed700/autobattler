using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class FactionTextTests
{
    [Theory]
    [InlineData("aegis", "AEGIS DIRECTORATE")]
    [InlineData("ossuary", "ABYSSAL VERDANCE")]
    [InlineData("chrono", "CHRONO-SYNDICATE")]
    [InlineData("forge", "STARFORGED CITADEL")]
    [InlineData("eclipse", "TWIN ECLIPSE")]
    [InlineData("kinetic", "KINETIC VANGUARD")]
    [InlineData(FactionTags.Neutral, "NEUTRAL")]
    public void EachFactionHasOneFullName(string tag, string name) => Assert.Equal(name, FactionText.FullName(tag));

    [Fact]
    public void ATagIsReadInAnyLetterCase() => Assert.Equal("AEGIS DIRECTORATE", FactionText.FullName("Aegis"));

    [Theory]
    [InlineData("")]
    [InlineData("pirates")]
    public void ATagThatNamesNoFactionIsRefused(string tag) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FactionText.FullName(tag));

    [Fact]
    public void EveryFactionTheContentNamesHasAName()
    {
        var catalog = ShippedContent.Catalog;
        string[] tags =
        [
            .. catalog.Cards.Values.Select(card => card.FactionTag),
            .. catalog.Relics.Values.Select(relic => relic.FactionTag),
            .. catalog.Commanders.Values.Select(commander => commander.FactionTag)
        ];

        Assert.All(tags.Distinct(), tag => Assert.NotEmpty(FactionText.FullName(tag)));
    }
}
