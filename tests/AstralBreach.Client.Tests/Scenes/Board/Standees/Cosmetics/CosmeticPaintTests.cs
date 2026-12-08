using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Cosmetics;

public sealed class CosmeticPaintTests
{
    [Fact]
    public void ACosmeticIsPaintedInTheColorsOfItsHexCodes() =>
        Assert.Equal(
            new CosmeticPaint(Color.FromHtml("#FF8C3B"), Color.FromHtml("#B8C4D4")),
            CosmeticPaint.Of(TestCosmetics.InStyle("cos_test", CosmeticStyle.HaloTorus).Painted("#FF8C3B", "#B8C4D4")));
}
