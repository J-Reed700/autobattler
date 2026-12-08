using System.Text.Json;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Export;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Tests.Export;

/// <summary>Tests for <see cref="UnitExportRunner"/> manifest merge and directory safety.</summary>
public sealed class UnitExportRunnerTests : IDisposable
{
    private readonly string _tempRoot;
    private readonly StudioPaths _paths;
    private readonly HarnessAssemblyHost _harness;
    private readonly SdfAssetCatalog _sdfCatalog;
    private readonly AssetCatalogService _catalog;
    private readonly UnitExportRunner _runner;

    /// <summary>Creates an isolated temporary repository tree for export runner tests.</summary>
    public UnitExportRunnerTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), $"pfs_export_{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(_tempRoot, "art", "unitforge", "harness"));
        Directory.CreateDirectory(Path.Combine(_tempRoot, "art", "unitforge", "overrides"));
        Directory.CreateDirectory(Path.Combine(_tempRoot, "data", "art_overrides"));
        Directory.CreateDirectory(Path.Combine(_tempRoot, "src", "AstralBreach.Client", "Assets", "Units"));
        File.WriteAllText(Path.Combine(_tempRoot, "art", "unitforge", "units.txt"), "knight:1:A:0.30\n");
        File.WriteAllText(Path.Combine(_tempRoot, "data", "units.json"), "[]");

        _paths = new StudioPaths(_tempRoot);
        OverrideStore store = new(_paths);
        _harness = new HarnessAssemblyHost(_paths);
        _sdfCatalog = new SdfAssetCatalog(_harness, store);
        _catalog = new AssetCatalogService(_paths, _sdfCatalog, _harness, store);
        _runner = new UnitExportRunner(_paths, _catalog, store);
    }

    /// <summary>Cleans up temporary directories and catalogs created during testing.</summary>
    public void Dispose()
    {
        _catalog.Dispose();
        _sdfCatalog.Dispose();
        _harness.Dispose();
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    /// <summary>Partial export upserts updated units by exact id without dropping existing entries.</summary>
    [Fact]
    public void WriteOrMergeManifestPartialExportPreservesAndUpsertsEntries()
    {
        string manifestPath = Path.Combine(_paths.DefaultGodotUnitsDir, "manifest.json");
        SpriteManifest initial = new()
        {
            SchemaVersion = 1,
            ExportedAt = "2026-01-01T00:00:00Z",
            UnitCount = 2,
            Units =
            [
                new SpriteManifestUnit { UnitId = "archer", Spec = "archer:1", HasOverride = false },
                new SpriteManifestUnit { UnitId = "knight", Spec = "knight:old", HasOverride = false },
            ],
        };
        File.WriteAllText(manifestPath, JsonSerializer.Serialize(initial, StudioJson.CamelCaseIndented));

        SpriteManifest merged = _runner.WriteOrMergeManifest(
            manifestPath,
            [
                new SpriteManifestUnit { UnitId = "knight", Spec = "knight:new", HasOverride = true },
                new SpriteManifestUnit { UnitId = "mage", Spec = "mage:new", HasOverride = true },
            ],
            isPartial: true);

        Assert.Equal(3, merged.UnitCount);
        Assert.Equal(["archer", "knight", "mage"], [.. merged.Units.Select(u => u.UnitId)]);
        Assert.Equal("knight:new", merged.Units[1].Spec);
        Assert.True(merged.Units[1].HasOverride);
    }

    /// <summary>Unit ids compare exactly, as the baked PNG names do, so ids differing only by case are different units.</summary>
    [Fact]
    public void ReadManifestKeepsIdsThatDifferOnlyByCaseApart()
    {
        string manifestPath = Path.Combine(_paths.DefaultGodotUnitsDir, "manifest.json");
        File.WriteAllText(
            manifestPath,
            JsonSerializer.Serialize(
                new SpriteManifest { Units = [new SpriteManifestUnit { UnitId = "knight" }, new SpriteManifestUnit { UnitId = "Knight" }] },
                StudioJson.CamelCaseIndented));

        Dictionary<string, SpriteManifestUnit> read = UnitExportRunner.ReadManifest(manifestPath);

        Assert.Equal(["Knight", "knight"], [.. read.Keys.Order(StringComparer.Ordinal)]);
        Assert.False(read.ContainsKey("KNIGHT"));
    }

    /// <summary>Merged units are ordered by exact id, so ids whose exact and case-folded orders disagree sort by the exact one.</summary>
    [Fact]
    public void WriteOrMergeManifestOrdersUnitsByExactId()
    {
        string manifestPath = Path.Combine(_paths.DefaultGodotUnitsDir, "manifest.json");

        SpriteManifest written = _runner.WriteOrMergeManifest(
            manifestPath,
            [
                new SpriteManifestUnit { UnitId = "archer" },
                new SpriteManifestUnit { UnitId = "Zealot" },
            ],
            isPartial: false);

        Assert.Equal(["Zealot", "archer"], [.. written.Units.Select(unit => unit.UnitId)]);
    }

    /// <summary>A manifest not written yet lists no units.</summary>
    [Fact]
    public void ReadManifestOfAMissingFileListsNoUnits() =>
        Assert.Empty(UnitExportRunner.ReadManifest(Path.Combine(_paths.DefaultGodotUnitsDir, "missing.json")));

    /// <summary>A manifest that can't be read as one, or lists a unit with no id, is reported, not skipped.</summary>
    [Theory]
    [InlineData("null")]
    [InlineData("""{"units":[{"unitId":" "}]}""")]
    [InlineData("""{"units":[{"unitId":"knight"},{"unitId":"knight"}]}""")]
    public void ReadManifestRejectsAManifestItCannotRead(string json)
    {
        string manifestPath = Path.Combine(_paths.DefaultGodotUnitsDir, "manifest.json");
        File.WriteAllText(manifestPath, json);

        Assert.Throws<InvalidDataException>(() => UnitExportRunner.ReadManifest(manifestPath));
    }

    /// <summary>Full export replaces existing manifest entries cleanly.</summary>
    [Fact]
    public void WriteOrMergeManifestFullExportReplacesExistingEntries()
    {
        string manifestPath = Path.Combine(_paths.DefaultGodotUnitsDir, "manifest.json");
        File.WriteAllText(
            manifestPath,
            JsonSerializer.Serialize(
                new SpriteManifest { UnitCount = 1, Units = [new SpriteManifestUnit { UnitId = "stale" }] },
                StudioJson.CamelCaseIndented));

        SpriteManifest full = _runner.WriteOrMergeManifest(
            manifestPath,
            [new SpriteManifestUnit { UnitId = "knight", Spec = "knight:fresh" }],
            isPartial: false);

        Assert.Equal(1, full.UnitCount);
        Assert.Single(full.Units);
        Assert.Equal("knight", full.Units[0].UnitId);
    }

    /// <summary>Rejects escaping output directories while accepting paths inside allowlisted roots.</summary>
    [Fact]
    public void ResolveOutputDirectoryRejectsEscapingPath()
    {
        Assert.Throws<ArgumentException>(() =>
            _runner.ResolveOutputDirectory("../../outside", _paths.DefaultGodotUnitsDir));

        string valid = _runner.ResolveOutputDirectory(
            "art/unitforge/exports/custom",
            _paths.DefaultExportsDir);
        Assert.StartsWith(_paths.UnitForgeDir, valid, StringComparison.Ordinal);
    }
}
