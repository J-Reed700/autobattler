using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Export;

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

    /// <summary>Cached entries are reused only when hash, metadata, manifest keys, and exact on-disk filenames all match.</summary>
    [Fact]
    public void CanReuseCachedUnitValidatesHashMetadataAndAllSevenOutputs()
    {
        AssetSummary unit = new() { UnitId = "knight", Spec = "u:knight:Sword_Idle:0.3", HasOverride = false };
        const string hash = "abc123";
        Dictionary<string, string> files = GodotPackLayout.Outputs.ToDictionary(
            o => o.ManifestKey,
            o => $"src/AstralBreach.Client/Assets/Units/{GodotPackLayout.FileNameFor("knight", o)}",
            StringComparer.OrdinalIgnoreCase);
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
}
