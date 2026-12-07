using System.Diagnostics;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Export;

/// <summary>
/// Bakes the opaque tier portraits, transparent tier cutouts, and wide card strip per UnitForge unit, with procedural
/// tweaks and saved pixel overrides applied, into <c>src/AstralBreach.Client/Assets/Units</c>. Unchanged units are
/// reused via SHA-256 content hashes unless forced, and dirty units render in parallel across CPU cores.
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

    /// <summary>Exports baked PNG portraits, cutouts, and wide card strips matching <paramref name="request"/>.</summary>
    public async Task<GodotExportResponse> ExportAsync(GodotExportRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        Stopwatch stopwatch = Stopwatch.StartNew();
        string outDir = _runner.ResolveOutputDirectory(request.OutDir, _paths.DefaultGodotUnitsDir);
        Directory.CreateDirectory(outDir);

        List<AssetSummary> targets = await _runner
            .SelectTargetUnitsAsync(request.UnitId, request.OnlyOverridden, cancellationToken)
            .ConfigureAwait(false);
        string manifestPath = Path.Combine(outDir, "manifest.json");
        (SpriteManifestUnit[] results, List<PendingBake> toBake) = PartitionTargets(targets, outDir, manifestPath, request.Force);

        if (toBake.Count > 0)
        {
            await _harness.RunAsync(ctx =>
            {
                BakePendingUnitsInParallel(ctx, toBake, outDir, results, cancellationToken);
                return true;
            }, cancellationToken).ConfigureAwait(false);
        }

        List<string> allFiles = CollectOrderedFiles(results);
        bool isPartial = !string.IsNullOrWhiteSpace(request.UnitId) || request.OnlyOverridden;
        _runner.WriteOrMergeManifest(manifestPath, results, isPartial);
        stopwatch.Stop();

        return new GodotExportResponse
        {
            ExportDir = _runner.FormatPath(outDir),
            ManifestPath = _runner.FormatPath(manifestPath),
            ExportedUnits = results.Length,
            BakedUnits = toBake.Count,
            CachedUnits = results.Length - toBake.Count,
            ElapsedMs = stopwatch.ElapsedMilliseconds,
            Files = allFiles,
        };
    }

    private (SpriteManifestUnit[] Results, List<PendingBake> ToBake) PartitionTargets(
        List<AssetSummary> targets,
        string outDir,
        string manifestPath,
        bool force)
    {
        Dictionary<string, SpriteManifestUnit> existingManifest = force ? [] : LoadExistingManifest(manifestPath);
        HashSet<string> existingPngs = force ? [] : ListExactPngNames(outDir);
        string harnessFingerprint = UnitBakeHasher.ComputeHarnessFingerprint(_paths.HarnessDllPath);

        var results = new SpriteManifestUnit[targets.Count];
        var toBake = new List<PendingBake>();

        for (int i = 0; i < targets.Count; i++)
        {
            AssetSummary unit = targets[i];
            string? overrideRepoPath = _overrideStore.FindOverrideRepoPath(unit.UnitId);
            string? overrideFullPath = overrideRepoPath is null ? null : Path.Combine(_paths.RepoRoot, overrideRepoPath);
            string contentHash = UnitBakeHasher.ComputeUnitHash(harnessFingerprint, unit.UnitId, unit.Spec, overrideFullPath);

            existingManifest.TryGetValue(unit.UnitId, out SpriteManifestUnit? cached);
            if (!force && UnitBakeHasher.CanReuseCachedUnit(cached, unit, contentHash, overrideFullPath is not null, existingPngs))
            {
                results[i] = cached!;
            }
            else
            {
                toBake.Add(new PendingBake(i, unit, contentHash));
            }
        }

        return (results, toBake);
    }

    private void BakePendingUnitsInParallel(
        HarnessPipelineContext ctx,
        List<PendingBake> toBake,
        string outDir,
        SpriteManifestUnit[] results,
        CancellationToken cancellationToken)
    {
        MethodInfo renderPack = ctx.UnitForgeApiType!.GetMethod("RenderGodotPack")
            ?? throw new MissingMethodException("UnitForgeApi.RenderGodotPack not found.");
        if (toBake.Count == 1)
        {
            PendingBake single = toBake[0];
            results[single.Index] = BakeOneUnit(ctx, renderPack, single.Unit, single.ContentHash, outDir);
            return;
        }

        ParallelOptions options = new()
        {
            MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount),
            CancellationToken = cancellationToken,
        };

        try
        {
            Parallel.ForEach(toBake, options, job =>
            {
                results[job.Index] = BakeOneUnit(ctx, renderPack, job.Unit, job.ContentHash, outDir);
            });
        }
        catch (AggregateException ex)
        {
            if (ex.Flatten().InnerExceptions.FirstOrDefault(e => e is ArgumentException) is ArgumentException badInput)
            {
                ExceptionDispatchInfo.Capture(badInput).Throw();
            }

            throw;
        }
    }

    private SpriteManifestUnit BakeOneUnit(
        HarnessPipelineContext ctx,
        MethodInfo renderPack,
        AssetSummary unit,
        string contentHash,
        string outDir)
    {
        OverrideDocument? saved = _overrideStore.Load(unit.UnitId);
        object pack = InvokeRenderPack(ctx, renderPack, unit, saved);
        Dictionary<string, string> files = WritePackOutputs(ctx, pack, unit.UnitId, outDir);

        return new SpriteManifestUnit
        {
            UnitId = unit.UnitId,
            Spec = unit.Spec,
            HasOverride = saved is not null,
            ContentHash = contentHash,
            Files = files,
        };
    }

    private object InvokeRenderPack(
        HarnessPipelineContext ctx,
        MethodInfo renderPack,
        AssetSummary unit,
        OverrideDocument? saved)
    {
        object? stdOvr = BuildTierOverride(ctx, saved, "standard");
        object? eltOvr = BuildTierOverride(ctx, saved, "elite");
        object? chmOvr = BuildTierOverride(ctx, saved, "champion");
        object? tweaks = UnitForgeApiExecutor.BuildTweaks(ctx, saved?.ProceduralTweaks);
        return UnitForgeApiExecutor.InvokeRejectingBadOverrides(
            renderPack,
            [unit.UnitId, unit.Spec, stdOvr, eltOvr, chmOvr, tweaks, _paths.UnitsTxtPath]);
    }

    private Dictionary<string, string> WritePackOutputs(
        HarnessPipelineContext ctx,
        object pack,
        string unitId,
        string outDir)
    {
        Dictionary<string, string> files = new(StringComparer.OrdinalIgnoreCase);
        foreach (GodotPackOutput output in GodotPackLayout.Outputs)
        {
            object canvas = GodotPackLayout.ResolveCanvas(pack, output);
            string fullPath = Path.Combine(outDir, GodotPackLayout.FileNameFor(unitId, output));
            WriteCanvas(ctx, canvas, fullPath);
            files[output.ManifestKey] = _runner.FormatPath(fullPath);
        }

        return files;
    }

    private void WriteCanvas(HarnessPipelineContext ctx, object canvas, string fullPath)
    {
        int width = (int)canvas.GetType().GetProperty("Width")!.GetValue(canvas)!;
        int height = (int)canvas.GetType().GetProperty("Height")!.GetValue(canvas)!;
        byte[] rgba = _encoder.ExtractCanvasRgba(ctx, canvas);
        byte[] png = RawPngCodec.Encode(new RgbaImage(width, height, rgba));
        File.WriteAllBytes(fullPath, png);
    }

    private static List<string> CollectOrderedFiles(SpriteManifestUnit[] results)
    {
        var allFiles = new List<string>(results.Length * GodotPackLayout.Outputs.Count);
        foreach (SpriteManifestUnit entry in results)
        {
            foreach (GodotPackOutput output in GodotPackLayout.Outputs)
            {
                if (entry.Files.TryGetValue(output.ManifestKey, out string? path))
                {
                    allFiles.Add(path);
                }
            }
        }

        return allFiles;
    }

    private static Dictionary<string, SpriteManifestUnit> LoadExistingManifest(string manifestPath)
    {
        Dictionary<string, SpriteManifestUnit> byId = new(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(manifestPath))
        {
            return byId;
        }

        SpriteManifest? existing = JsonSerializer.Deserialize<SpriteManifest>(
            File.ReadAllText(manifestPath),
            StudioJson.CamelCaseIndented);
        if (existing is null)
        {
            return byId;
        }

        foreach (SpriteManifestUnit item in existing.Units)
        {
            if (!string.IsNullOrWhiteSpace(item.UnitId))
            {
                byId[item.UnitId] = item;
            }
        }

        return byId;
    }

    private static HashSet<string> ListExactPngNames(string outDir) =>
        [.. Directory.GetFiles(outDir, "*.png").Select(Path.GetFileName).OfType<string>()];

    private static object? BuildTierOverride(HarnessPipelineContext ctx, OverrideDocument? doc, string tier)
    {
        if (doc is null || !doc.Tiers.TryGetValue(tier, out PfoTierData? tierData))
        {
            return null;
        }

        return UnitForgeApiExecutor.BuildOverrideSet(ctx, tierData);
    }

    private readonly record struct PendingBake(int Index, AssetSummary Unit, string ContentHash);
}
