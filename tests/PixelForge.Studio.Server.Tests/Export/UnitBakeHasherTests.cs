using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Export;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Tests.Export;

/// <summary>Tests for <see cref="UnitBakeHasher"/> incremental cache fingerprinting and output verification.</summary>
public sealed class UnitBakeHasherTests : IDisposable
{
    private readonly string _tempDir;

    /// <summary>Creates an isolated temporary directory for hash tests.</summary>
    public UnitBakeHasherTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"pfs_hash_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    /// <summary>Removes temporary test files.</summary>
    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    /// <summary>Unit hashes are deterministic and change whenever harness, spec, unit id, or override bytes change.</summary>
    [Fact]
    public void ComputeUnitHashChangesWhenAnyInputChanges()
    {
        string ovPath = Path.Combine(_tempDir, "knight.pfo.json");
        string baseline = UnitBakeHasher.ComputeUnitHash("harness-a", "knight", "u:knight:Sword_Idle:0.3", null);
        string repeated = UnitBakeHasher.ComputeUnitHash("harness-a", "knight", "u:knight:Sword_Idle:0.3", null);

        Assert.Equal(baseline, repeated);
        Assert.NotEqual(baseline, UnitBakeHasher.ComputeUnitHash("harness-b", "knight", "u:knight:Sword_Idle:0.3", null));
        Assert.NotEqual(baseline, UnitBakeHasher.ComputeUnitHash("harness-a", "knight", "u:knight:Sword_Slash:0.3", null));
        Assert.NotEqual(baseline, UnitBakeHasher.ComputeUnitHash("harness-a", "archer", "u:knight:Sword_Idle:0.3", null));

        File.WriteAllText(ovPath, """{"schemaVersion":1}""");
        string withOverride = UnitBakeHasher.ComputeUnitHash("harness-a", "knight", "u:knight:Sword_Idle:0.3", ovPath);
        Assert.NotEqual(baseline, withOverride);

        File.WriteAllText(ovPath, """{"schemaVersion":2}""");
        string withEditedOverride = UnitBakeHasher.ComputeUnitHash("harness-a", "knight", "u:knight:Sword_Idle:0.3", ovPath);
        Assert.NotEqual(withOverride, withEditedOverride);
    }

    /// <summary>An override path that is given must lead to a file: a missing one is reported, not hashed as no override.</summary>
    [Fact]
    public void ComputeUnitHashRejectsAnOverridePathWhoseFileIsMissing() =>
        Assert.Throws<FileNotFoundException>(() => UnitBakeHasher.ComputeUnitHash(
            "harness-a", "knight", "u:knight:Sword_Idle:0.3", Path.Combine(_tempDir, "missing.pfo.json")));

    /// <summary>Every input the bake reads changes the fingerprint: the harness, the engine and art assemblies, the rig and the unit list.</summary>
    [Theory]
    [InlineData("Harness.dll")]
    [InlineData("PixelForge.dll")]
    [InlineData("AstralBreach.Art.dll")]
    [InlineData("SharpGLTF.Core.dll")]
    [InlineData("rig")]
    [InlineData("units")]
    public void TheInputsFingerprintChangesWhenAnyInputChanges(string input)
    {
        StudioPaths paths = BakeInputs();
        string before = UnitBakeHasher.ComputeInputsFingerprint(paths);
        Assert.Equal(before, UnitBakeHasher.ComputeInputsFingerprint(paths));

        File.AppendAllText(PathOf(paths, input), "changed");

        Assert.NotEqual(before, UnitBakeHasher.ComputeInputsFingerprint(paths));
    }

    /// <summary>An input the bake needs that is missing fails the fingerprint instead of being skipped.</summary>
    [Theory]
    [InlineData("Harness.dll")]
    [InlineData("PixelForge.dll")]
    [InlineData("AstralBreach.Art.dll")]
    [InlineData("rig")]
    [InlineData("units")]
    public void TheInputsFingerprintThrowsWhenAnInputIsMissing(string input)
    {
        StudioPaths paths = BakeInputs();
        File.Delete(PathOf(paths, input));

        FileNotFoundException error = Assert.Throws<FileNotFoundException>(() => UnitBakeHasher.ComputeInputsFingerprint(paths));
        Assert.Contains(Path.GetFileName(PathOf(paths, input)), error.Message, StringComparison.Ordinal);
    }

    /// <summary>Cached entries are reused only when hash, metadata, manifest keys, and exact on-disk filenames all match.</summary>
    [Fact]
    public void CanReuseCachedUnitValidatesHashMetadataAndEveryOutput()
    {
        AssetSummary unit = new() { UnitId = "knight", Spec = "u:knight:Sword_Idle:0.3", HasOverride = false };
        const string hash = "abc123";
        Dictionary<string, string> files = GodotPackLayout.Outputs.ToDictionary(
            o => o.ManifestKey,
            o => $"src/AstralBreach.Client/Assets/Units/{GodotPackLayout.FileNameFor("knight", o)}",
            StringComparer.Ordinal);
        HashSet<string> diskFiles = [.. GodotPackLayout.Outputs.Select(o => GodotPackLayout.FileNameFor("knight", o))];

        SpriteManifestUnit cached = new()
        {
            UnitId = "knight",
            Spec = "u:knight:Sword_Idle:0.3",
            HasOverride = false,
            ContentHash = hash,
            Files = files,
        };

        Assert.True(UnitBakeHasher.CanReuseCachedUnit(cached, unit, hash, hasOverride: false, diskFiles));
        Assert.False(UnitBakeHasher.CanReuseCachedUnit(null, unit, hash, hasOverride: false, diskFiles));
        Assert.False(UnitBakeHasher.CanReuseCachedUnit(cached, unit, "different", hasOverride: false, diskFiles));
        Assert.False(UnitBakeHasher.CanReuseCachedUnit(cached, unit, hash, hasOverride: true, diskFiles));

        HashSet<string> missingCutout = [.. diskFiles.Where(f => !f.Contains("_cutout_elite.png", StringComparison.Ordinal))];
        Assert.False(UnitBakeHasher.CanReuseCachedUnit(cached, unit, hash, hasOverride: false, missingCutout));

        HashSet<string> wrongCase = [.. diskFiles.Select(f => f == "knight_strip.png" ? "KNIGHT_strip.png" : f)];
        Assert.False(UnitBakeHasher.CanReuseCachedUnit(cached, unit, hash, hasOverride: false, wrongCase));
    }

    private StudioPaths BakeInputs()
    {
        string harnessDir = Path.Combine(_tempDir, "harness-bin");
        Directory.CreateDirectory(harnessDir);
        Directory.CreateDirectory(Path.Combine(_tempDir, "art", "unitforge", "assets"));
        StudioPaths paths = new(_tempDir, Path.Combine(harnessDir, "Harness.dll"));
        foreach (string input in new[] { "Harness.dll", "PixelForge.dll", "AstralBreach.Art.dll", "SharpGLTF.Core.dll", "rig", "units" })
        {
            File.WriteAllText(PathOf(paths, input), input);
        }

        return paths;
    }

    private static string PathOf(StudioPaths paths, string input) => input switch
    {
        "rig" => paths.RigPath,
        "units" => paths.UnitsTxtPath,
        _ => Path.Combine(Path.GetDirectoryName(paths.HarnessDllPath)!, input),
    };
}
