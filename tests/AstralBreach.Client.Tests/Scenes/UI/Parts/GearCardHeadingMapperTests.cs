using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Parts;

public sealed class GearCardHeadingMapperTests
{
    private readonly ArmorySamples _samples = new(TestContent.LoadCatalog());

    [Fact]
    public void AModuleIsHeadedByItsRarityItsBadgeItsNameAndItsStats()
    {
        Assert.Equal(
            new GearCardHeadingModel(ItemRarity.Common, "COMMON", "Vampiric Fang", "+5 ATK · +25% LCH"),
            GearCardHeadingMapper.For(_samples.Fang));
    }

    [Fact]
    public void AModuleGrantingNoStatsShowsNoStatsLine()
    {
        var plain = new ItemDefinition(new ItemDefId("item_plain"), "Plain Module", "It grants nothing.", ItemRarity.Mythic);

        GearCardHeadingModel heading = GearCardHeadingMapper.For(plain);

        Assert.Null(heading.Stats);
        Assert.Equal("MYTHIC", heading.RarityBadge);
    }
}
