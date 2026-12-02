using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Reviews;

/// <summary>
/// Exports review feedback into <c>art/unitforge/reviews/outbox/&lt;batchId&gt;/</c> with 4x annotated PNGs,
/// 8x padded annotation crops, <c>feedback_bundle.json</c>, and <c>agent_prompt.md</c>.
/// </summary>
public sealed class FeedbackExporter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
    };

    private readonly StudioPaths _paths;
    private readonly ReviewQueueService _queue;

    /// <summary>Initializes the feedback exporter.</summary>
    public FeedbackExporter(StudioPaths paths, ReviewQueueService queue)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(queue);
        _paths = paths;
        _queue = queue;
    }

    /// <summary>Exports annotated PNGs, 8x crops, bundle JSON, and agent markdown prompt for <paramref name="batchId"/>.</summary>
    public ExportResultDto ExportBatch(string batchId)
    {
        ReviewManifest manifest = _queue.GetBatch(batchId)
            ?? throw new KeyNotFoundException($"Review batch '{batchId}' not found.");

        string outDir = Path.Combine(_paths.ReviewsOutboxDir, batchId);
        string annotatedDir = Path.Combine(outDir, "annotated");
        string cropsDir = Path.Combine(outDir, "crops");
        Directory.CreateDirectory(annotatedDir);
        Directory.CreateDirectory(cropsDir);

        List<string> annotatedFiles = [];
        List<string> cropFiles = [];
        List<FeedbackBundleUnit> units = [];

        ExportDirs dirs = new(annotatedDir, cropsDir, annotatedFiles, cropFiles);
        foreach (ReviewManifestItem item in manifest.Items)
        {
            units.Add(ExportUnit(manifest.BatchId, item, dirs));
        }

        FeedbackBundle bundle = BuildBundle(manifest, units);
        string bundlePath = Path.Combine(outDir, "feedback_bundle.json");
        string promptPath = Path.Combine(outDir, "agent_prompt.md");
        string promptMd = BuildPromptMarkdown(manifest, bundle, units);

        WriteAtomic(bundlePath, JsonSerializer.Serialize(bundle, JsonOptions));
        WriteAtomic(promptPath, promptMd);

        return new ExportResultDto
        {
            BatchId = batchId,
            BundlePath = _paths.ToRepoRelative(bundlePath),
            PromptPath = _paths.ToRepoRelative(promptPath),
            PromptMarkdown = promptMd,
            AnnotatedFiles = annotatedFiles,
            CropFiles = cropFiles,
        };
    }

    private FeedbackBundleUnit ExportUnit(string batchId, ReviewManifestItem item, ExportDirs dirs)
    {
        UnitReviewState state = item.ReviewState ?? new UnitReviewState();
        List<FeedbackBundleAnnotation> exportedAnns = [];

        foreach (IGrouping<string, ReviewAnnotation> tierGroup in state.Annotations.GroupBy(a => a.Tier, StringComparer.OrdinalIgnoreCase))
        {
            ExportTierGroup(batchId, item, tierGroup, dirs, exportedAnns);
        }

        return new FeedbackBundleUnit
        {
            UnitId = item.UnitId,
            Decision = state.Decision,
            DesignFile = item.DesignFile,
            OverallNote = state.OverallNote,
            OverrideFile = state.OverrideFile,
            Annotations = [.. exportedAnns.OrderBy(a => a.Id)],
        };
    }

    private void ExportTierGroup(
        string batchId,
        ReviewManifestItem item,
        IGrouping<string, ReviewAnnotation> tierGroup,
        ExportDirs dirs,
        List<FeedbackBundleAnnotation> exportedAnns)
    {
        string tier = tierGroup.Key.ToLowerInvariant();
        RgbaImage? src = LoadTierImage(batchId, item, tier);
        string? annotatedRel = null;

        if (src is not null)
        {
            RgbaImage scaled4x = src.ScaleNearest(4);
            foreach (ReviewAnnotation ann in tierGroup)
            {
                RasterDrawer.DrawAnnotation(scaled4x, ann, 4);
            }

            string annPath = Path.Combine(dirs.AnnotatedDir, $"{item.UnitId}_{tier}_annotated.png");
            File.WriteAllBytes(annPath, RawPngCodec.Encode(scaled4x));
            annotatedRel = _paths.ToRepoRelative(annPath);
            dirs.AnnotatedFiles.Add(annotatedRel);
        }

        foreach (ReviewAnnotation ann in tierGroup)
        {
            string? cropRel = src is null ? null : WriteCropImage(src, item.UnitId, tier, ann, dirs);
            exportedAnns.Add(ToBundleAnnotation(ann, annotatedRel, cropRel));
        }
    }

    private RgbaImage? LoadTierImage(string batchId, ReviewManifestItem item, string tier)
    {
        if (!item.Renders.TryGetValue(tier, out string? relPath))
        {
            relPath = item.Renders.Values.FirstOrDefault();
        }

        if (string.IsNullOrWhiteSpace(relPath))
        {
            return null;
        }

        string? fullPath = _queue.ResolveBatchFile(batchId, relPath);
        return fullPath is null ? null : RawPngCodec.Decode(File.ReadAllBytes(fullPath));
    }

    private string WriteCropImage(
        RgbaImage src,
        string unitId,
        string tier,
        ReviewAnnotation ann,
        ExportDirs dirs)
    {
        (int cx, int cy, int cw, int ch) = ComputeCropWindow(src, ann);
        RgbaImage crop = src.Crop(cx, cy, cw, ch).ScaleNearest(8);
        RasterDrawer.DrawAnnotation(crop, ann, 8, cx, cy);
        string cropPath = Path.Combine(dirs.CropsDir, $"{unitId}_{tier}_ann_{ann.Id}.png");
        File.WriteAllBytes(cropPath, RawPngCodec.Encode(crop));
        string rel = _paths.ToRepoRelative(cropPath);
        dirs.CropFiles.Add(rel);
        return rel;
    }

    private static (int X, int Y, int W, int H) ComputeCropWindow(RgbaImage src, ReviewAnnotation ann)
    {
        int[] bbox = ann.BboxPx.Length == 4 ? ann.BboxPx : [0, 0, 16, 16];
        int pad = 8;
        int minWindow = 24;
        int w = Math.Max(minWindow, bbox[2] + (pad * 2));
        int h = Math.Max(minWindow, bbox[3] + (pad * 2));
        int midX = bbox[0] + (bbox[2] / 2);
        int midY = bbox[1] + (bbox[3] / 2);
        int x0 = Math.Clamp(midX - (w / 2), 0, Math.Max(0, src.Width - w));
        int y0 = Math.Clamp(midY - (h / 2), 0, Math.Max(0, src.Height - h));
        return (x0, y0, Math.Min(w, src.Width - x0), Math.Min(h, src.Height - y0));
    }

    private static FeedbackBundleAnnotation ToBundleAnnotation(
        ReviewAnnotation ann,
        string? annotatedImage,
        string? cropImage)
    {
        float cw = ann.CanvasSize.Length >= 1 && ann.CanvasSize[0] > 0 ? ann.CanvasSize[0] : 150f;
        float ch = ann.CanvasSize.Length >= 2 && ann.CanvasSize[1] > 0 ? ann.CanvasSize[1] : 150f;
        int[] bbox = ann.BboxPx.Length == 4 ? ann.BboxPx : [0, 0, 0, 0];

        return new FeedbackBundleAnnotation
        {
            Id = ann.Id,
            Tier = ann.Tier,
            AllTiers = ann.AllTiers,
            CanvasSize = ann.CanvasSize,
            Tool = ann.Tool,
            Category = ann.Category,
            Severity = ann.Severity,
            BboxPx = bbox,
            NormalizedBbox =
            [
                MathF.Round(bbox[0] / cw, 3),
                MathF.Round(bbox[1] / ch, 3),
                MathF.Round(bbox[2] / cw, 3),
                MathF.Round(bbox[3] / ch, 3),
            ],
            PolygonPx = ann.PolygonPx,
            ArrowTailPx = ann.ArrowTailPx,
            ArrowTipPx = ann.ArrowTipPx,
            PinPx = ann.PinPx,
            Note = ann.Note,
            AnnotatedImage = annotatedImage,
            CropImage = cropImage,
        };
    }

    private static FeedbackBundle BuildBundle(ReviewManifest manifest, List<FeedbackBundleUnit> units) =>
        new()
        {
            SchemaVersion = 1,
            BatchId = manifest.BatchId,
            ReviewedAt = DateTime.UtcNow.ToString("O"),
            SourceWorktree = manifest.SourceWorktree,
            Summary = new FeedbackBundleSummary
            {
                Total = units.Count,
                Approved = units.Count(u => u.Decision == "approved"),
                NeedsFix = units.Count(u => u.Decision == "needs_fix"),
                Redesign = units.Count(u => u.Decision == "redesign"),
                ManualOverrideCount = units.Count(u => !string.IsNullOrWhiteSpace(u.OverrideFile)),
            },
            Units = units,
        };

    private string BuildPromptMarkdown(ReviewManifest manifest, FeedbackBundle bundle, List<FeedbackBundleUnit> units)
    {
        StringBuilder sb = new();
        sb.AppendLine(CultureInfo.InvariantCulture, $"Review feedback exported for batch `{manifest.BatchId}`:");
        sb.AppendLine(CultureInfo.InvariantCulture, $"- Manifest: `{_paths.ToRepoRelative(Path.Combine(_paths.ReviewsOutboxDir, manifest.BatchId, "feedback_bundle.json"))}`");
        AppendDecisionSection(sb, "Approved", units.Where(u => u.Decision == "approved"));
        AppendNeedsActionSection(sb, "Needs Fix", units.Where(u => u.Decision == "needs_fix"));
        AppendNeedsActionSection(sb, "Redesign", units.Where(u => u.Decision == "redesign"));
        if (bundle.Summary.ManualOverrideCount > 0)
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"- Manual `.pfo.json` overrides saved: {bundle.Summary.ManualOverrideCount}");
        }

        return sb.ToString();
    }

    private static void AppendDecisionSection(StringBuilder sb, string label, IEnumerable<FeedbackBundleUnit> list)
    {
        List<FeedbackBundleUnit> items = [.. list];
        if (items.Count == 0)
        {
            return;
        }

        IEnumerable<string> labels = items.Select(u =>
            string.IsNullOrWhiteSpace(u.OverrideFile) ? $"`{u.UnitId}`" : $"`{u.UnitId}` (override `{u.OverrideFile}`)");
        sb.AppendLine(CultureInfo.InvariantCulture, $"- {label} ({items.Count}): {string.Join(", ", labels)}");
    }

    private static void AppendNeedsActionSection(StringBuilder sb, string label, IEnumerable<FeedbackBundleUnit> list)
    {
        List<FeedbackBundleUnit> items = [.. list];
        if (items.Count == 0)
        {
            return;
        }

        sb.AppendLine(CultureInfo.InvariantCulture, $"- {label} ({items.Count}):");
        foreach (FeedbackBundleUnit unit in items)
        {
            string fileNote = string.IsNullOrWhiteSpace(unit.DesignFile) ? string.Empty : $" (`{unit.DesignFile}`)";
            sb.AppendLine(CultureInfo.InvariantCulture, $"  - `{unit.UnitId}`{fileNote}: {unit.OverallNote}");
            foreach (FeedbackBundleAnnotation ann in unit.Annotations)
            {
                string coord = ann.ArrowTipPx is { Length: 2 } tip
                    ? $"tip [{tip[0]},{tip[1]}]"
                    : $"bbox [{ann.BboxPx[0]},{ann.BboxPx[1]},{ann.BboxPx[2]}x{ann.BboxPx[3]}]";
                sb.AppendLine(CultureInfo.InvariantCulture, $"    - **#{ann.Id} [{ann.Tier} | {ann.Category} | {ann.Severity}]** `{coord}`: {ann.Note}");
                if (!string.IsNullOrWhiteSpace(ann.CropImage))
                {
                    sb.AppendLine(CultureInfo.InvariantCulture, $"      Inspect: `{ann.AnnotatedImage}` & `{ann.CropImage}`");
                }
            }
        }
    }

    private static void WriteAtomic(string path, string content)
    {
        string dir = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(dir);
        string tmp = Path.Combine(dir, $".{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");
        File.WriteAllText(tmp, content);
        File.Move(tmp, path, overwrite: true);
    }

    private sealed record ExportDirs(
        string AnnotatedDir,
        string CropsDir,
        List<string> AnnotatedFiles,
        List<string> CropFiles);
}
