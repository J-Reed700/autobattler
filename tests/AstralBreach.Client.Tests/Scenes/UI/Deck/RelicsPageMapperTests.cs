using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class RelicsPageMapperTests
{
    private readonly DeckSamples _samples = new(ShippedContent.Catalog);

    [Fact]
    public void EachRelicShowsItsRarityFactionNameAndDescriptionInTheOrderTheRunRecoveredThem()
    {
        RelicDefinition reaper = _samples.VoidReaper;
        RelicDefinition core = _samples.VanguardCore;

        IReadOnlyList<RelicCardModel> cards = RelicsPageMapper.Map([reaper, core]);

        Assert.Equal(
            [
                new RelicCardModel(RelicRarity.Rare, $"{reaper.Name} [Rare]\n{reaper.Description}", "RARE RELIC", "neutral", reaper.Name, reaper.Description),
                new RelicCardModel(RelicRarity.Starter, $"{core.Name} [Starter]\n{core.Description}", "STARTER RELIC", "aegis", core.Name, core.Description)
            ],
            cards);
    }

    [Fact]
    public void NoRelicsShowNoCards() => Assert.Empty(RelicsPageMapper.Map([]));
}
