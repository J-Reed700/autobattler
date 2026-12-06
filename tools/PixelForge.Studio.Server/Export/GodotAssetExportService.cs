using System.Reflection;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Export;

/// <summary>
/// Bakes the opaque tier portraits, transparent tier cutouts, and wide card strip per UnitForge unit, with its
/// procedural tweaks and saved pixel overrides applied, into <c>src/AstralBreach.Client/Assets/Units</c>. Each file
/// takes its size from the canvas the harness rendered.
/// </summary>
public sealed class GodotAssetExportService
{
    private readonly StudioPaths _paths;
    private readonly UnitExportRunner _runner;
    private readonly OverrideStore _overrideStore;
    private readonly HarnessAssemblyHost _harness;
    private readonly DiagnosticEncoder _encoder;

    /// <summary>Initializes the Godot asset export service.</summary>
    public GodotAssetExportService(
        StudioPaths paths,
        UnitExportRunner runner,
        OverrideStore overrideStore,
        HarnessAssemblyHost harness,
        DiagnosticEncoder encoder)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(runner);
        ArgumentNullException.ThrowIfNull(overrideStore);
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(encoder);
        _paths = paths;
        _runner = runner;
        _overrideStore = overrideStore;
        _harness = harness;
        _encoder = encoder;
    }

    /// <summary>Exports baked PNG portraits and wide card strips matching <paramref name="request"/>.</summary>
    public async Task<GodotExportResponse> ExportAsync(GodotExportRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        string outDir = _runner.ResolveOutputDirectory(request.OutDir, _paths.DefaultGodotUnitsDir);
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

        string manifestPath = Path.Combine(outDir, "manifest.json");
        bool isPartial = !string.IsNullOrWhiteSpace(request.UnitId) || request.OnlyOverridden;
        _runner.WriteOrMergeManifest(manifestPath, manifestUnits, isPartial);

        return new GodotExportResponse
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
        Dictionary<string, string> files = new(StringComparer.OrdinalIgnoreCase);

        await _harness.RunAsync(ctx =>
        {
            object pack = InvokeRenderPack(ctx, unit, saved);
            WritePackOutputs(ctx, pack, unit.UnitId, outDir, files, allFiles);
            return true;
        }, cancellationToken).ConfigureAwait(false);

        return new SpriteManifestUnit
        {
            UnitId = unit.UnitId,
            Spec = unit.Spec,
            HasOverride = saved is not null,
            Files = files,
        };
    }

    private object InvokeRenderPack(HarnessPipelineContext ctx, AssetSummary unit, OverrideDocument? saved)
    {
        MethodInfo renderPack = ctx.UnitForgeApiType!.GetMethod("RenderGodotPack")!;
        object? stdOvr = BuildTierOverride(ctx, saved, "standard");
        object? eltOvr = BuildTierOverride(ctx, saved, "elite");
        object? chmOvr = BuildTierOverride(ctx, saved, "champion");
        object? tweaks = UnitForgeApiExecutor.BuildTweaks(ctx, saved?.ProceduralTweaks);
        return UnitForgeApiExecutor.InvokeRejectingBadOverrides(
            renderPack,
            [unit.UnitId, unit.Spec, stdOvr, eltOvr, chmOvr, tweaks, _paths.UnitsTxtPath]);
    }

    private void WritePackOutputs(
        HarnessPipelineContext ctx,
        object pack,
        string unitId,
        string outDir,
        Dictionary<string, string> files,
        List<string> allFiles)
    {
        (string Prop, string Key, string FileName)[] outputs =
        [
            ("StandardToken", "standard", $"{unitId}_standard.png"),
            ("EliteToken", "elite", $"{unitId}_elite.png"),
            ("ChampionToken", "champion", $"{unitId}_champion.png"),
            ("StandardCutout", "cutout_standard", $"{unitId}_cutout_standard.png"),
            ("EliteCutout", "cutout_elite", $"{unitId}_cutout_elite.png"),
            ("ChampionCutout", "cutout_champion", $"{unitId}_cutout_champion.png"),
            ("WideStrip", "strip", $"{unitId}_strip.png"),
        ];

        foreach ((string prop, string key, string fileName) in outputs)
        {
            object canvas = pack.GetType().GetProperty(prop)!.GetValue(pack)!;
            string fullPath = Path.Combine(outDir, fileName);
            WriteCanvas(ctx, canvas, fullPath);
            string formatted = _runner.FormatPath(fullPath);
            files[key] = formatted;
            allFiles.Add(formatted);
        }
    }

    private void WriteCanvas(HarnessPipelineContext ctx, object canvas, string fullPath)
    {
        int width = (int)canvas.GetType().GetProperty("Width")!.GetValue(canvas)!;
        int height = (int)canvas.GetType().GetProperty("Height")!.GetValue(canvas)!;
        byte[] rgba = _encoder.ExtractCanvasRgba(ctx, canvas);
        byte[] png = RawPngCodec.Encode(new RgbaImage(width, height, rgba));
        File.WriteAllBytes(fullPath, png);
    }

    private static object? BuildTierOverride(HarnessPipelineContext ctx, OverrideDocument? doc, string tier)
    {
        if (doc is null || !doc.Tiers.TryGetValue(tier, out PfoTierData? tierData))
        {
            return null;
        }

        return UnitForgeApiExecutor.BuildOverrideSet(ctx, tierData);
    }
}
