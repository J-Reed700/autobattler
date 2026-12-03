using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class RelicTextTests
{
    [Fact]
    public void TheTooltipNamesTheRelicWithItsRarityThenItsDescription()
    {
        RelicDefinition relic = ShippedContent.Catalog.Relics.Values.First(candidate => candidate.Rarity == RelicRarity.Rare);

        Assert.Equal(relic.Name + " [Rare]\n" + relic.Description, RelicText.Tooltip(relic));
    }

    [Fact]
    public void ARelicOfNoNameIsRefusedAsNull() => Assert.Throws<ArgumentNullException>(() => RelicText.Tooltip(null!));

    [Theory]
    [InlineData(RelicRarity.Starter, "STARTER RELIC")]
    [InlineData(RelicRarity.Boss, "BOSS RELIC")]
    public void ARarityLineNamesTheRarityInCapitalsThenRelic(RelicRarity rarity, string line) =>
        Assert.Equal(line, RelicText.RarityLine(rarity));
}
