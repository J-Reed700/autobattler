using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class FactionTextTests
{
    [Theory]
    [InlineData(FactionTag.Aegis, "AEGIS DIRECTORATE")]
    [InlineData(FactionTag.Ossuary, "ABYSSAL VERDANCE")]
    [InlineData(FactionTag.Chrono, "CHRONO-SYNDICATE")]
    [InlineData(FactionTag.Forge, "STARFORGED CITADEL")]
    [InlineData(FactionTag.Eclipse, "TWIN ECLIPSE")]
    [InlineData(FactionTag.Kinetic, "KINETIC VANGUARD")]
    [InlineData(FactionTag.Neutral, "NEUTRAL")]
    public void EachFactionHasOneFullName(FactionTag tag, string name) => Assert.Equal(name, FactionText.FullName(tag));

    [Fact]
    public void AnUndefinedFactionTagIsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FactionText.FullName((FactionTag)99));

    [Fact]
    public void EveryFactionTheContentNamesHasAName()
    {
        var catalog = ShippedContent.Catalog;
        FactionTag[] tags =
        [
            .. catalog.Cards.Values.Select(card => card.FactionTag),
            .. catalog.Relics.Values.Select(relic => relic.FactionTag),
            .. catalog.Commanders.Values.Select(commander => commander.FactionTag)
        ];

        Assert.All(tags.Distinct(), tag => Assert.NotEmpty(FactionText.FullName(tag)));
    }
}
