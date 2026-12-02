using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class DossierTextTests
{
    [Fact]
    public void ASlotBadgeBracketsItsSlot() => Assert.Equal("[WEAPON]", DossierText.SlotBadge("WEAPON"));

    [Fact]
    public void AGearTitleNamesTheItemAndItsRarity() =>
        Assert.Equal("Vampiric Fang · RARE", DossierText.Gear("Vampiric Fang", ItemRarity.Rare));
}
