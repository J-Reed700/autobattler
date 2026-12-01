using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class DossierTextTests
{
    [Fact]
    public void ACodexTooltipNamesTheEntryItOpens() =>
        Assert.Equal("Thorns — Click to open Codex", DossierText.CodexTooltip(KeywordGlossary.FindById("thorns")));

    [Fact]
    public void ACodexTooltipWithoutAnEntryOnlySaysToClick() => Assert.Equal("Click to open Codex", DossierText.CodexTooltip(null));

    [Fact]
    public void ASlotBadgeBracketsItsSlot() => Assert.Equal("[WEAPON]", DossierText.SlotBadge("WEAPON"));

    [Fact]
    public void AGearTitleNamesTheItemAndItsRarity() =>
        Assert.Equal("Vampiric Fang · RARE", DossierText.Gear("Vampiric Fang", ItemRarity.Rare));

    [Fact]
    public void AnIdTitleDropsTheAugmentPrefixAndCapitalisesEachWord() =>
        Assert.Equal("Rail Carbine", DossierText.IdAsTitle("aug_rail_carbine"));
}
