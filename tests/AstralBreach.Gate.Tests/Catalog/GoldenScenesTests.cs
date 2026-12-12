using AstralBreach.Gate.Catalog;

namespace AstralBreach.Gate.Tests.Catalog;

public sealed class GoldenScenesTests
{
    [Fact]
    public void ReadsOneSceneALine() =>
        Assert.Equal<GoldenScene>(
            [new GoldenScene("BoardGolden", "tests/Golden/BoardGolden.golden.txt"), new GoldenScene("ShopGolden", "tests/Golden/ShopGolden.golden.txt")],
            GoldenScenes.Parse("BoardGolden\ttests/Golden/BoardGolden.golden.txt\nShopGolden\ttests/Golden/ShopGolden.golden.txt\n"));

    [Theory]
    [InlineData("")]
    [InlineData("BoardGolden\n")]
    [InlineData("BoardGolden\ta\tb\n")]
    [InlineData("\ttests/Golden/BoardGolden.golden.txt\n")]
    public void AListingThatIsEmptyOrMisshapenThrows(string listing) => Assert.Throws<GateException>(() => GoldenScenes.Parse(listing));
}
