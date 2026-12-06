using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BakedUnitArtTests
{
    [Fact]
    public void BakedIdMatchesManifestRegardlessOfCaseAndReturnsCanonicalId()
    {
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"Forge_Sunblade_Duelist"}]}""",
            _ => null!);

        Assert.Equal("Forge_Sunblade_Duelist", baked.BakedId("forge_sunblade_duelist"));
        Assert.Equal("Forge_Sunblade_Duelist", baked.BakedId("  FORGE_SUNBLADE_DUELIST  "));
        Assert.Null(baked.BakedId("unbaked_unit"));
    }

    [Fact]
    public void BlankManifestUnitIdThrowsInvalidOperationException()
    {
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"  "}]}""",
            _ => null!);

        Assert.Throws<InvalidOperationException>(() => baked.BakedId("anything"));
    }

    [Fact]
    public void DuplicateCaseInsensitiveManifestIdsThrowArgumentException()
    {
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"forge_unit"},{"unitId":"FORGE_UNIT"}]}""",
            _ => null!);

        Assert.Throws<ArgumentException>(() => baked.BakedId("forge_unit"));
    }

    [Fact]
    public void PortraitCutoutAndStripResolveCanonicalPathsAndRejectInvalidTiers()
    {
        var loaded = new List<string>();
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"forge_unit"}]}""",
            path =>
            {
                loaded.Add(path);
                return null!;
            });

        baked.Portrait("forge_unit", 1);
        baked.Portrait("forge_unit", 2);
        baked.Portrait("forge_unit", 3);
        baked.Cutout("forge_unit", 1);
        baked.Cutout("forge_unit", 2);
        baked.Cutout("forge_unit", 3);
        baked.Strip("forge_unit");

        Assert.Equal(
            [
                "res://Assets/Units/forge_unit_standard.png",
                "res://Assets/Units/forge_unit_elite.png",
                "res://Assets/Units/forge_unit_champion.png",
                "res://Assets/Units/forge_unit_cutout_standard.png",
                "res://Assets/Units/forge_unit_cutout_elite.png",
                "res://Assets/Units/forge_unit_cutout_champion.png",
                "res://Assets/Units/forge_unit_strip.png",
            ],
            loaded);
        Assert.Throws<ArgumentOutOfRangeException>(() => baked.Portrait("forge_unit", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => baked.Portrait("forge_unit", 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => baked.Cutout("forge_unit", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => baked.Cutout("forge_unit", 4));
    }

    [Fact]
    public void InstancesDoNotShareManifestState()
    {
        var first = new BakedUnitArt(() => """{"units":[{"unitId":"unit_a"}]}""", _ => null!);
        var second = new BakedUnitArt(() => """{"units":[{"unitId":"unit_b"}]}""", _ => null!);

        Assert.Equal("unit_a", first.BakedId("unit_a"));
        Assert.Null(first.BakedId("unit_b"));
        Assert.Equal("unit_b", second.BakedId("unit_b"));
        Assert.Null(second.BakedId("unit_a"));
    }
}
