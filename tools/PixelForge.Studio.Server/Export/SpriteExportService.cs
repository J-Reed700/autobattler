using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Export;

/// <summary>
/// Bakes transparent cutout PNGs (<c>150x150</c> across tiers + <c>96x96</c> board) with saved
/// <c>.pfo.json</c> overrides applied and writes <c>sprites_manifest.json</c>.
/// </summary>
public sealed class SpriteExportService
{
    private static readonly ImmutableArray<(string Key, string TierArg, int Size)> ExportTargets =
    [
        ("standard", "standard", 150),
        ("elite", "elite", 150),
        ("champion", "champion", 150),
        ("board", "board", 96),
    ];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
    };

    private readonly StudioPaths _paths;
    private readonly AssetCatalogService _catalog;
    private readonly OverrideStore _overrideStore;
    private readonly HarnessAssemblyHost _harness;
    private readonly UnitForgeApiExecutor _apiExecutor;
    private readonly HarnessPipelineExecutor _executor;

    /// <summary>Initializes the sprite export service.</summary>
    public SpriteExportService(
        StudioPaths paths,
        AssetCatalogService catalog,
        OverrideStore overrideStore,
        HarnessAssemblyHost harness,
        UnitForgeApiExecutor apiExecutor,
        HarnessPipelineExecutor executor)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(overrideStore);
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(apiExecutor);
        ArgumentNullException.ThrowIfNull(executor);
        _paths = paths;
        _catalog = catalog;
        _overrideStore = overrideStore;
        _harness = harness;
        _apiExecutor = apiExecutor;
        _executor = executor;
    }

    /// <summary>Exports transparent PNGs and <c>sprites_manifest.json</c> matching <paramref name="request"/>.</summary>
    public async Task<SpriteExportResponse> ExportAsync(SpriteExportRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        string outDir = ResolveOutputDirectory(request.OutDir);
        Directory.CreateDirectory(outDir);

        List<AssetSummary> targets = SelectTargetUnits(request);
        List<string> allFiles = [];
        List<SpriteManifestUnit> manifestUnits = [];

        foreach (AssetSummary unit in targets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SpriteManifestUnit entry = await ExportOneUnitAsync(unit, outDir, allFiles, cancellationToken).ConfigureAwait(false);
            manifestUnits.Add(entry);
        }

        SpriteManifest manifest = new()
        {
            SchemaVersion = 1,
            ExportedAt = DateTime.UtcNow.ToString("O"),
            UnitCount = manifestUnits.Count,
            Units = manifestUnits,
        };

        string manifestPath = Path.Combine(outDir, "sprites_manifest.json");
        WriteAtomic(manifestPath, JsonSerializer.Serialize(manifest, JsonOptions));

        return new SpriteExportResponse
        {
            ExportDir = FormatPath(outDir),
            ManifestPath = FormatPath(manifestPath),
            ExportedUnits = manifestUnits.Count,
            Files = allFiles,
        };
    }

    private List<AssetSummary> SelectTargetUnits(SpriteExportRequest request)
    {
        List<AssetSummary> unitForgeAssets = [.. _catalog.ListAssets().Where(a => a.AssetKind == "unitforge")];
        if (!string.IsNullOrWhiteSpace(request.UnitId))
        {
            string targetId = request.UnitId.Trim();
            AssetSummary? found = unitForgeAssets.FirstOrDefault(a => string.Equals(a.UnitId, targetId, StringComparison.OrdinalIgnoreCase));
            return found is not null
                ? [found]
                : [new AssetSummary { UnitId = targetId, Spec = _catalog.ResolveSpec(targetId), HasOverride = _overrideStore.FindOverrideRepoPath(targetId) is not null }];
        }

        return request.OnlyOverridden ? [.. unitForgeAssets.Where(a => a.HasOverride)] : unitForgeAssets;
    }

    private async Task<SpriteManifestUnit> ExportOneUnitAsync(
        AssetSummary unit,
        string outDir,
        List<string> allFiles,
        CancellationToken cancellationToken)
    {
        OverrideDocument? saved = _overrideStore.Load(unit.UnitId);
        string unitDir = Path.Combine(outDir, unit.UnitId);
        Directory.CreateDirectory(unitDir);
        Dictionary<string, string> tierFiles = new(StringComparer.OrdinalIgnoreCase);

        await _harness.RunAsync(ctx =>
        {
            foreach ((string key, string tierArg, int size) in ExportTargets)
            {
                PfoTierData? tierOverride = ResolveTierData(saved, tierArg);
                HarnessRenderResult rendered = RenderUnitTier(ctx, unit, tierArg, size, saved?.ProceduralTweaks, tierOverride);
                byte[] rgba = rendered.Channels["final"];
                byte[] png = RawPngCodec.Encode(new RgbaImage(rendered.Width, rendered.Height, rgba));
                string fileName = $"{unit.UnitId}_{key}_{size}.png";
                string fullPath = Path.Combine(unitDir, fileName);
                File.WriteAllBytes(fullPath, png);
                string formatted = FormatPath(fullPath);
                tierFiles[key] = formatted;
                allFiles.Add(formatted);
            }

            return true;
        }, cancellationToken).ConfigureAwait(false);

        return new SpriteManifestUnit
        {
            UnitId = unit.UnitId,
            Spec = unit.Spec,
            HasOverride = saved is not null,
            Files = tierFiles,
        };
    }

    private HarnessRenderResult RenderUnitTier(
        HarnessPipelineContext ctx,
        AssetSummary unit,
        string tierArg,
        int size,
        PfoProceduralTweaks? tweaks,
        PfoTierData? tierOverride)
    {
        bool hasTweaks = tweaks is not null && (MathF.Abs(tweaks.ExtraYawDeg) > 0.001f || tweaks.PosePhase is not null || tweaks.PaletteOverrides.Count > 0);
        if (!hasTweaks && _apiExecutor.TryRenderFrame(ctx, unit.UnitId, unit.Spec, tierArg, size, tierOverride) is { } apiResult)
        {
            return apiResult;
        }

        return _executor.RenderFrame(ctx, unit.Spec, tierArg, size, tweaks, tierOverride);
    }

    private string ResolveOutputDirectory(string? outDir)
    {
        if (string.IsNullOrWhiteSpace(outDir))
        {
            return _paths.DefaultExportsDir;
        }

        return Path.IsPathRooted(outDir) ? Path.GetFullPath(outDir) : Path.GetFullPath(Path.Combine(_paths.RepoRoot, outDir));
    }

    private string FormatPath(string fullPath)
    {
        string normalizedRoot = Path.GetFullPath(_paths.RepoRoot).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        string normalizedPath = Path.GetFullPath(fullPath);
        return normalizedPath.StartsWith(normalizedRoot, StringComparison.Ordinal)
            ? _paths.ToRepoRelative(normalizedPath)
            : normalizedPath;
    }

    private static PfoTierData? ResolveTierData(OverrideDocument? doc, string tier)
    {
        if (doc is null || doc.Tiers.Count == 0)
        {
            return null;
        }

        string key = tier == "board" ? "board_96" : tier;
        return doc.Tiers.TryGetValue(key, out PfoTierData? found) ? found : null;
    }

    private static void WriteAtomic(string path, string content)
    {
        string dir = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(dir);
        string tmp = Path.Combine(dir, $".{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");
        File.WriteAllText(tmp, content);
        File.Move(tmp, path, overwrite: true);
    }
}
