using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BakedUnitArtTests
{
    [Fact]
    public void BakedIdMatchesManifestRegardlessOfCaseAndReturnsCanonicalId()
    {
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"Forge_Sunblade_Duelist"}]}""",
            (_, _) => null!);

        Assert.Equal("Forge_Sunblade_Duelist", baked.BakedId("forge_sunblade_duelist"));
        Assert.Equal("Forge_Sunblade_Duelist", baked.BakedId("  FORGE_SUNBLADE_DUELIST  "));
        Assert.Null(baked.BakedId("unbaked_unit"));
    }

    [Fact]
    public void BlankManifestUnitIdThrowsInvalidOperationException()
    {
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"  "}]}""",
            (_, _) => null!);

        Assert.Throws<InvalidOperationException>(() => baked.BakedId("anything"));
    }

    [Fact]
    public void DuplicateCaseInsensitiveManifestIdsThrowArgumentException()
    {
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"forge_unit"},{"unitId":"FORGE_UNIT"}]}""",
            (_, _) => null!);

        Assert.Throws<ArgumentException>(() => baked.BakedId("forge_unit"));
    }

    [Fact]
    public void PortraitAndStripResolveCanonicalPathsAndRejectInvalidTiers()
    {
        var loaded = new List<(string Path, int Upscale)>();
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"forge_unit"}]}""",
            (path, upscale) =>
            {
                loaded.Add((path, upscale));
                return null!;
            });

        baked.Portrait("forge_unit", 1, 2);
        baked.Portrait("forge_unit", 2, 2);
        baked.Portrait("forge_unit", 3, 2);
        baked.Strip("forge_unit", 2);

        Assert.Equal(
            [
                ("res://Assets/Units/forge_unit_standard.png", 2),
                ("res://Assets/Units/forge_unit_elite.png", 2),
                ("res://Assets/Units/forge_unit_champion.png", 2),
                ("res://Assets/Units/forge_unit_strip.png", 2),
            ],
            loaded);
        Assert.Throws<ArgumentOutOfRangeException>(() => baked.Portrait("forge_unit", 0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => baked.Portrait("forge_unit", 4, 2));
    }

    [Fact]
    public void InstancesDoNotShareManifestState()
    {
        var first = new BakedUnitArt(() => """{"units":[{"unitId":"unit_a"}]}""", (_, _) => null!);
        var second = new BakedUnitArt(() => """{"units":[{"unitId":"unit_b"}]}""", (_, _) => null!);

        Assert.Equal("unit_a", first.BakedId("unit_a"));
        Assert.Null(first.BakedId("unit_b"));
        Assert.Equal("unit_b", second.BakedId("unit_b"));
        Assert.Null(second.BakedId("unit_a"));
    }
}
