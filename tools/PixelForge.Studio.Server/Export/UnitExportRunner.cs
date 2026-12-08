using System.Text.Json;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Export;

/// <summary>
/// Shared unit selection, safe output directory resolution, and partial-manifest merge runner
/// used by both <see cref="GodotAssetExportService"/> and <see cref="SpriteExportService"/>.
/// </summary>
public sealed class UnitExportRunner
{
    private readonly StudioPaths _paths;
    private readonly AssetCatalogService _catalog;
    private readonly OverrideStore _overrideStore;

    /// <summary>Initializes the shared unit export runner.</summary>
    public UnitExportRunner(StudioPaths paths, AssetCatalogService catalog, OverrideStore overrideStore)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(overrideStore);
        _paths = paths;
        _catalog = catalog;
        _overrideStore = overrideStore;
    }

    /// <summary>Resolves <paramref name="requestedOutDir"/> under allowlisted export roots.</summary>
    public string ResolveOutputDirectory(string? requestedOutDir, string defaultDir) =>
        SafePathGuard.ResolveContainedDirectory(
            requestedOutDir,
            defaultDir,
            _paths.RepoRoot,
            [_paths.UnitForgeDir, _paths.DefaultGodotUnitsDir],
            "outDir");

    /// <summary>Selects target UnitForge units matching <paramref name="unitId"/> or <paramref name="onlyOverridden"/>.</summary>
    public async Task<List<AssetSummary>> SelectTargetUnitsAsync(
        string? unitId,
        bool onlyOverridden,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<AssetSummary> all = await _catalog.ListAssetsAsync(cancellationToken).ConfigureAwait(false);
        List<AssetSummary> unitForgeAssets = [.. all.Where(a => a.AssetKind == "unitforge")];
        if (!string.IsNullOrWhiteSpace(unitId))
        {
            string targetId = SafePathGuard.ValidateId(unitId, nameof(unitId));
            AssetSummary? found = unitForgeAssets.FirstOrDefault(
                a => string.Equals(a.UnitId, targetId, StringComparison.OrdinalIgnoreCase));
            if (found is not null)
            {
                return [found];
            }

            string spec = await _catalog.ResolveSpecAsync(targetId, cancellationToken).ConfigureAwait(false);
            return
            [
                new AssetSummary
                {
                    UnitId = targetId,
                    Spec = spec,
                    HasOverride = _overrideStore.FindOverrideRepoPath(targetId) is not null,
                },
            ];
        }

        return onlyOverridden ? [.. unitForgeAssets.Where(a => a.HasOverride)] : unitForgeAssets;
    }

    /// <summary>
    /// Writes or merges <paramref name="exportedUnits"/> into <paramref name="manifestPath"/>.
    /// When <paramref name="isPartial"/> is true and an existing manifest exists, existing entries
    /// are preserved and updated by exact <c>unitId</c> in deterministic order.
    /// </summary>
    public SpriteManifest WriteOrMergeManifest(
        string manifestPath,
        IReadOnlyList<SpriteManifestUnit> exportedUnits,
        bool isPartial)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(manifestPath);
        ArgumentNullException.ThrowIfNull(exportedUnits);

        List<SpriteManifestUnit> merged = BuildMergedUnitList(manifestPath, exportedUnits, isPartial);
        SpriteManifest manifest = new()
        {
            SchemaVersion = 1,
            ExportedAt = DateTime.UtcNow.ToString("O"),
            UnitCount = merged.Count,
            Units = merged,
        };

        AtomicFileWriter.WriteAllText(manifestPath, JsonSerializer.Serialize(manifest, StudioJson.CamelCaseIndented));
        return manifest;
    }

    /// <summary>Formats <paramref name="fullPath"/> relative to the repo root when contained inside it.</summary>
    public string FormatPath(string fullPath)
    {
        string normalizedPath = Path.GetFullPath(fullPath);
        return SafePathGuard.IsContainedInRoot(normalizedPath, _paths.RepoRoot)
            ? _paths.ToRepoRelative(normalizedPath)
            : normalizedPath;
    }

    /// <summary>
    /// The units <paramref name="manifestPath"/> lists, by unit id; none when the manifest hasn't been written yet.
    /// Unit ids compare exactly, as the baked PNG names do.
    /// </summary>
    /// <exception cref="InvalidDataException">The manifest exists but holds no manifest, or a unit with no id or a unit id twice.</exception>
    public static Dictionary<string, SpriteManifestUnit> ReadManifest(string manifestPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(manifestPath);
        Dictionary<string, SpriteManifestUnit> byId = new(StringComparer.Ordinal);
        if (!File.Exists(manifestPath))
        {
            return byId;
        }

        SpriteManifest existing = JsonSerializer.Deserialize<SpriteManifest>(File.ReadAllText(manifestPath), StudioJson.CamelCaseIndented)
            ?? throw new InvalidDataException($"The manifest {manifestPath} holds no manifest.");
        foreach (SpriteManifestUnit item in existing.Units)
        {
            if (string.IsNullOrWhiteSpace(item.UnitId))
            {
                throw new InvalidDataException($"The manifest {manifestPath} lists a unit with no id.");
            }

            if (!byId.TryAdd(item.UnitId, item))
            {
                throw new InvalidDataException($"The manifest {manifestPath} lists unit '{item.UnitId}' twice.");
            }
        }

        return byId;
    }

    private static List<SpriteManifestUnit> BuildMergedUnitList(
        string manifestPath,
        IReadOnlyList<SpriteManifestUnit> exportedUnits,
        bool isPartial)
    {
        Dictionary<string, SpriteManifestUnit> byId = isPartial ? ReadManifest(manifestPath) : new(StringComparer.Ordinal);
        foreach (SpriteManifestUnit exported in exportedUnits)
        {
            byId[exported.UnitId] = exported;
        }

        return [.. byId.Values.OrderBy(u => u.UnitId, StringComparer.Ordinal)];
    }
}
