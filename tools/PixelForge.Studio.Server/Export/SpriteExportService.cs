using System.Collections.Immutable;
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

    private readonly StudioPaths _paths;
    private readonly UnitExportRunner _runner;
    private readonly OverrideStore _overrideStore;
    private readonly HarnessAssemblyHost _harness;
    private readonly UnitForgeApiExecutor _apiExecutor;

    /// <summary>Initializes the sprite export service.</summary>
    public SpriteExportService(
        StudioPaths paths,
        UnitExportRunner runner,
        OverrideStore overrideStore,
        HarnessAssemblyHost harness,
        UnitForgeApiExecutor apiExecutor)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(runner);
        ArgumentNullException.ThrowIfNull(overrideStore);
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(apiExecutor);
        _paths = paths;
        _runner = runner;
        _overrideStore = overrideStore;
        _harness = harness;
        _apiExecutor = apiExecutor;
    }

    /// <summary>Exports transparent PNGs and <c>sprites_manifest.json</c> matching <paramref name="request"/>.</summary>
    public async Task<SpriteExportResponse> ExportAsync(SpriteExportRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        string outDir = _runner.ResolveOutputDirectory(request.OutDir, _paths.DefaultExportsDir);
        Directory.CreateDirectory(outDir);

        List<AssetSummary> targets = await _runner
            .SelectTargetUnitsAsync(request.UnitId, request.OnlyOverridden, cancellationToken)
            .ConfigureAwait(false);
        List<string> allFiles = [];
        List<SpriteManifestUnit> manifestUnits = [];

        foreach (AssetSummary unit in targets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SpriteManifestUnit entry = await ExportOneUnitAsync(unit, outDir, allFiles, cancellationToken).ConfigureAwait(false);
            manifestUnits.Add(entry);
        }

        string manifestPath = Path.Combine(outDir, "sprites_manifest.json");
        bool isPartial = !string.IsNullOrWhiteSpace(request.UnitId) || request.OnlyOverridden;
        _runner.WriteOrMergeManifest(manifestPath, manifestUnits, isPartial);

        return new SpriteExportResponse
        {
            ExportDir = _runner.FormatPath(outDir),
            ManifestPath = _runner.FormatPath(manifestPath),
            ExportedUnits = manifestUnits.Count,
            Files = allFiles,
        };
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
                UnitForgeRenderJob job = new(unit.UnitId, unit.Spec, tierArg, size, saved?.ProceduralTweaks, tierOverride);
                HarnessRenderResult rendered = _apiExecutor.RenderFrame(ctx, job).Main;
                WriteTierPng(unit.UnitId, key, size, unitDir, rendered, tierFiles, allFiles);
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

    private void WriteTierPng(
        string unitId,
        string key,
        int size,
        string unitDir,
        HarnessRenderResult rendered,
        Dictionary<string, string> tierFiles,
        List<string> allFiles)
    {
        byte[] rgba = rendered.Channels["final"];
        byte[] png = RawPngCodec.Encode(new RgbaImage(rendered.Width, rendered.Height, rgba));
        string fileName = $"{unitId}_{key}_{size}.png";
        string fullPath = Path.Combine(unitDir, fileName);
        File.WriteAllBytes(fullPath, png);
        string formatted = _runner.FormatPath(fullPath);
        tierFiles[key] = formatted;
        allFiles.Add(formatted);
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
}
