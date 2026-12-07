using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Cosmetics;

public sealed class CosmeticPaintTests
{
    [Fact]
    public void ACosmeticIsPaintedInTheColorsOfItsHexCodes() =>
        Assert.Equal(
            new CosmeticPaint(Color.FromHtml("#FF8C3B"), Color.FromHtml("#B8C4D4")),
            CosmeticPaint.Of(Cosmetic("#FF8C3B", "#B8C4D4")));

    private static HeroCosmeticDefinition Cosmetic(string primary, string secondary) => new(
        new CosmeticDefId("cos_test"),
        "Test Cosmetic",
        "A cosmetic for tests.",
        CosmeticSlot.Crown,
        CosmeticRarity.Rare,
        new CosmeticLook(CosmeticStyle.HaloTorus, HexColor.Parse(primary), HexColor.Parse(secondary)),
        new CosmeticAcquisition(CosmeticSetId.MachVanguard, CosmeticUnlockRule.EliteAndBoss));
}
