using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Tests.Web;

/// <summary>Tests for <see cref="SafePathGuard"/> identifier and path containment checks.</summary>
public sealed class SafePathGuardTests
{
    /// <summary>Accepts alphanumeric, underscore, and hyphen identifiers.</summary>
    [Theory]
    [InlineData("knight")]
    [InlineData("rift_hound")]
    [InlineData("eclipse-pyromancer_02")]
    public void ValidateIdAcceptsSafeIdentifiers(string id)
    {
        Assert.Equal(id, SafePathGuard.ValidateId(id, "unitId"));
        Assert.True(SafePathGuard.IsSafeId(id));
    }

    /// <summary>Rejects path traversal and unsafe characters in identifiers.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData("../knight")]
    [InlineData("a/b")]
    [InlineData("a\\b")]
    [InlineData("knight.pfo")]
    public void ValidateIdRejectsTraversalAndUnsafeIds(string unsafeId)
    {
        Assert.False(SafePathGuard.IsSafeId(unsafeId));
        Assert.Throws<ArgumentException>(() => SafePathGuard.ValidateId(unsafeId, "unitId"));
    }

    /// <summary>Preserves UnitForge and SDF tier keys without collapsing SDF layers.</summary>
    [Theory]
    [InlineData("standard", "standard")]
    [InlineData("Elite", "elite")]
    [InlineData("board", "board_96")]
    [InlineData("board_96", "board_96")]
    [InlineData("sky", "sky")]
    [InlineData("FAR", "far")]
    [InlineData("near", "near")]
    [InlineData("default", "default")]
    [InlineData("strip", "strip")]
    public void NormalizeTierKeyPreservesExpectedTiers(string input, string expected)
    {
        Assert.Equal(expected, SafePathGuard.NormalizeTierKey(input));
    }

    /// <summary>Rejects unknown asset kinds and unknown tier keys.</summary>
    [Fact]
    public void NormalizeAssetKindAndTierKeyRejectsUnknownValues()
    {
        Assert.Throws<ArgumentException>(() => SafePathGuard.NormalizeAssetKind("../evil"));
        Assert.Throws<ArgumentException>(() => SafePathGuard.NormalizeTierKey("../../etc"));
    }

    /// <summary>Resolves paths inside allowlisted roots and rejects paths escaping them.</summary>
    [Fact]
    public void ResolveContainedDirectoryEnforcesAllowlistedRoots()
    {
        string repoRoot = Path.Combine(Path.GetTempPath(), $"safepath_{Guid.NewGuid():N}");
        string allowed = Path.Combine(repoRoot, "src", "AstralBreach.Client", "Assets", "Units");
        string defaultDir = allowed;

        string sub = SafePathGuard.ResolveContainedDirectory(
            "src/AstralBreach.Client/Assets/Units/sub",
            defaultDir,
            repoRoot,
            [allowed],
            "outDir");

        Assert.Equal(Path.GetFullPath(Path.Combine(allowed, "sub")), sub);
        Assert.Throws<ArgumentException>(() =>
            SafePathGuard.ResolveContainedDirectory("../../outside", defaultDir, repoRoot, [allowed], "outDir"));
        Assert.Throws<ArgumentException>(() =>
            SafePathGuard.ResolveContainedDirectory(Path.GetTempPath(), defaultDir, repoRoot, [allowed], "outDir"));
    }
}
