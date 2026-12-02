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

    [Theory]
    [InlineData("#GG0000", "#FFFFFF", "primary", "#GG0000")]
    [InlineData("#FFFFFF", "", "secondary", "''")]
    [InlineData("#FFFFFF", "#FFFFF", "secondary", "#FFFFF")]
    public void AHexCodeThatIsNotAColorThrowsNamingTheCosmeticAndTheColor(string primary, string secondary, string role, string shown)
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => CosmeticPaint.Of(Cosmetic(primary, secondary)));

        Assert.Contains("cos_test", error.Message, StringComparison.Ordinal);
        Assert.Contains(role, error.Message, StringComparison.Ordinal);
        Assert.Contains(shown, error.Message, StringComparison.Ordinal);
    }

    private static HeroCosmeticDefinition Cosmetic(string primary, string secondary) => new(
        new CosmeticDefId("cos_test"),
        "Test Cosmetic",
        "A cosmetic for tests.",
        CosmeticSlot.Crown,
        CosmeticRarity.Rare,
        new CosmeticLook("halo_torus", primary, secondary),
        "Elite & Boss Trophy Drop");
}
