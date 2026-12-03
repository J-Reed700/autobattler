using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Export;

/// <summary>
/// Bakes opaque <c>150x150</c> portraits across Standard/Elite/Champion tiers plus a <c>160x80</c> wide
/// card strip per UnitForge unit (with saved <c>.pfo.json</c> overrides applied) into
/// <c>src/AstralBreach.Client/Assets/Units</c>.
/// </summary>
public sealed class GodotAssetExportService
{
    private const int TokenSize = 150;
    private const int StripWidth = 160;
    private const int StripHeight = 80;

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
    private readonly DiagnosticEncoder _encoder;

    /// <summary>Initializes the Godot asset export service.</summary>
    public GodotAssetExportService(
        StudioPaths paths,
        AssetCatalogService catalog,
        OverrideStore overrideStore,
        HarnessAssemblyHost harness,
        DiagnosticEncoder encoder)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(overrideStore);
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(encoder);
        _paths = paths;
        _catalog = catalog;
        _overrideStore = overrideStore;
        _harness = harness;
        _encoder = encoder;
    }

    /// <summary>Exports baked PNG portraits and wide card strips matching <paramref name="request"/>.</summary>
    public async Task<GodotExportResponse> ExportAsync(GodotExportRequest request, CancellationToken cancellationToken = default)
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

        string manifestPath = Path.Combine(outDir, "manifest.json");
        WriteAtomic(manifestPath, JsonSerializer.Serialize(manifest, JsonOptions));

        return new GodotExportResponse
        {
            ExportDir = FormatPath(outDir),
            ManifestPath = FormatPath(manifestPath),
            ExportedUnits = manifestUnits.Count,
            Files = allFiles,
        };
    }

    private List<AssetSummary> SelectTargetUnits(GodotExportRequest request)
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
        Dictionary<string, string> files = new(StringComparer.OrdinalIgnoreCase);

        await _harness.RunAsync(ctx =>
        {
            MethodInfo renderPack = ctx.UnitForgeApiType!.GetMethod("RenderGodotPack")!;
            object? stdOvr = BuildOverrideSet(ctx, saved, "standard");
            object? eltOvr = BuildOverrideSet(ctx, saved, "elite");
            object? chmOvr = BuildOverrideSet(ctx, saved, "champion");
            object pack = renderPack.Invoke(null, [unit.UnitId, unit.Spec, stdOvr, eltOvr, chmOvr])!;

            (string Prop, int W, int H, string Key, string FileName)[] outputs =
            [
                ("StandardToken", TokenSize, TokenSize, "standard", $"{unit.UnitId}_standard.png"),
                ("EliteToken", TokenSize, TokenSize, "elite", $"{unit.UnitId}_elite.png"),
                ("ChampionToken", TokenSize, TokenSize, "champion", $"{unit.UnitId}_champion.png"),
                ("WideStrip", StripWidth, StripHeight, "strip", $"{unit.UnitId}_strip.png"),
            ];

            foreach ((string prop, int w, int h, string key, string fileName) in outputs)
            {
                object canvas = pack.GetType().GetProperty(prop)!.GetValue(pack)!;
                string fullPath = Path.Combine(outDir, fileName);
                WriteCanvas(ctx, canvas, w, h, fullPath);
                string formatted = FormatPath(fullPath);
                files[key] = formatted;
                allFiles.Add(formatted);
            }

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

    private void WriteCanvas(
        HarnessPipelineContext ctx,
        object canvas,
        int width,
        int height,
        string fullPath)
    {
        byte[] rgba = _encoder.ExtractCanvasRgba(ctx, canvas);
        byte[] png = RawPngCodec.Encode(new RgbaImage(width, height, rgba));
        File.WriteAllBytes(fullPath, png);
    }

    private static object? BuildOverrideSet(HarnessPipelineContext ctx, OverrideDocument? doc, string tier)
    {
        if (doc is null || !doc.Tiers.TryGetValue(tier, out PfoTierData? tierData))
        {
            return null;
        }

        Type? loaderType = ctx.HarnessAssembly.GetType("OverrideLoader", throwOnError: false);
        MethodInfo? parseMethod = loaderType?.GetMethod("ParseTierElement");
        if (parseMethod is null)
        {
            return null;
        }

        JsonElement element = JsonSerializer.SerializeToElement(tierData, JsonOptions);
        return parseMethod.Invoke(null, [element]);
    }

    private string ResolveOutputDirectory(string? outDir)
    {
        if (string.IsNullOrWhiteSpace(outDir))
        {
            return _paths.DefaultGodotUnitsDir;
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

    private static void WriteAtomic(string path, string content)
    {
        string dir = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(dir);
        string tmp = Path.Combine(dir, $".{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");
        File.WriteAllText(tmp, content);
        File.Move(tmp, path, overwrite: true);
    }
}
