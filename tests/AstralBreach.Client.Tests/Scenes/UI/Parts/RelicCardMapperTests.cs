using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Parts;

public sealed class RelicCardMapperTests
{
    [Fact]
    public void ACardSaysItsRarityAsARelicAndCarriesTheTooltipEveryScreenShows()
    {
        RelicDefinition relic = ShippedContent.Catalog.GetRelic(new RelicDefId("void_reaper"));

        Assert.Equal(
            new RelicCardModel(RelicRarity.Rare, RelicText.Tooltip(relic), "RARE RELIC", relic.FactionTag, relic.Name, relic.Description, relic.ArtKind!.Value),
            RelicCardMapper.For(relic));
    }

    [Fact]
    public void ARelicOfNoNameIsRefusedAsNull() => Assert.Throws<ArgumentNullException>(() => RelicCardMapper.For(null!));
}
