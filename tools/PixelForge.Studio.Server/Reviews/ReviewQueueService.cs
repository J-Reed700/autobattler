using System.Text.Json;
using System.Text.Json.Serialization;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Reviews;

/// <summary>Manages review batch manifests and persisted annotations under <c>art/unitforge/reviews/inbox/</c>.</summary>
public sealed class ReviewQueueService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
    };

    private readonly StudioPaths _paths;
    private readonly OverrideStore _overrideStore;
    private readonly Lock _stateLock = new();

    /// <summary>Initializes the review queue service.</summary>
    public ReviewQueueService(StudioPaths paths, OverrideStore overrideStore)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(overrideStore);
        _paths = paths;
        _overrideStore = overrideStore;
    }

    /// <summary>Lists all review batches in <c>inbox/</c> with decision counts.</summary>
    public IReadOnlyList<ReviewBatchSummary> ListBatches()
    {
        if (!Directory.Exists(_paths.ReviewsInboxDir))
        {
            return [];
        }

        List<ReviewBatchSummary> summaries = [];
        foreach (string dir in Directory.EnumerateDirectories(_paths.ReviewsInboxDir))
        {
            string manifestPath = Path.Combine(dir, "review_manifest.json");
            if (!File.Exists(manifestPath))
            {
                continue;
            }

            ReviewManifest? manifest = ReadJson<ReviewManifest>(manifestPath);
            if (manifest is null || string.IsNullOrWhiteSpace(manifest.BatchId))
            {
                continue;
            }

            ReviewStateFile state = ReadStateFile(dir);
            summaries.Add(BuildSummary(manifest, state));
        }

        return [.. summaries.OrderByDescending(s => s.CreatedAt, StringComparer.Ordinal)];
    }

    /// <summary>Loads one batch manifest with merged per-unit review states, or null if missing.</summary>
    public ReviewManifest? GetBatch(string batchId)
    {
        string batchDir = ResolveBatchDir(batchId);
        string manifestPath = Path.Combine(batchDir, "review_manifest.json");
        if (!File.Exists(manifestPath))
        {
            return null;
        }

        ReviewManifest? manifest = ReadJson<ReviewManifest>(manifestPath);
        if (manifest is null)
        {
            return null;
        }

        ReviewStateFile state = ReadStateFile(batchDir);
        foreach (ReviewManifestItem item in manifest.Items)
        {
            state.Units.TryGetValue(item.UnitId, out UnitReviewState? unitState);
            item.ReviewState = MergeUnitState(item.UnitId, unitState);
        }

        return manifest;
    }

    /// <summary>Safely resolves a batch-relative file path inside <c>inbox/&lt;batchId&gt;/</c>.</summary>
    public string? ResolveBatchFile(string batchId, string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return null;
        }

        string batchDir = Path.GetFullPath(ResolveBatchDir(batchId));
        string prefix = batchDir.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        string cleaned = relativePath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
        string candidate = Path.GetFullPath(Path.Combine(batchDir, cleaned));
        if (!candidate.StartsWith(prefix, StringComparison.Ordinal) || !File.Exists(candidate))
        {
            return null;
        }

        return candidate;
    }

    /// <summary>Atomically saves review decision, notes, and annotations for one unit in a batch.</summary>
    public UnitReviewState? SaveUnitReview(string batchId, string unitId, UnitReviewState incoming)
    {
        ArgumentNullException.ThrowIfNull(incoming);
        string batchDir = ResolveBatchDir(batchId);
        if (!File.Exists(Path.Combine(batchDir, "review_manifest.json")))
        {
            return null;
        }

        UnitReviewState saved = new()
        {
            Decision = NormalizeDecision(incoming.Decision),
            OverallNote = incoming.OverallNote ?? string.Empty,
            OverrideFile = incoming.OverrideFile ?? _overrideStore.FindOverrideRepoPath(unitId),
            UpdatedAt = DateTime.UtcNow.ToString("O"),
            Annotations = incoming.Annotations ?? [],
        };

        lock (_stateLock)
        {
            ReviewStateFile state = ReadStateFile(batchDir);
            state.Units[unitId] = saved;
            WriteJsonAtomic(Path.Combine(batchDir, "review_state.json"), state);
        }

        return saved;
    }

    /// <summary>Imports a <c>review_manifest.json</c> file and its referenced images into <c>inbox/&lt;batchId&gt;/</c>.</summary>
    public ReviewManifest RegisterFromManifestFile(string manifestPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(manifestPath);
        string fullManifestPath = Path.GetFullPath(manifestPath);
        if (!File.Exists(fullManifestPath))
        {
            throw new FileNotFoundException($"Manifest not found at '{fullManifestPath}'.", fullManifestPath);
        }

        ReviewManifest manifest = ReadJson<ReviewManifest>(fullManifestPath)
            ?? throw new InvalidDataException($"Could not parse '{fullManifestPath}' as ReviewManifest.");
        string sourceDir = Path.GetDirectoryName(fullManifestPath)!;
        return RegisterManifest(manifest, sourceDir);
    }

    /// <summary>Persists a <see cref="ReviewManifest"/> into <c>inbox/&lt;batchId&gt;/</c> and copies referenced files if external.</summary>
    public ReviewManifest RegisterManifest(ReviewManifest manifest, string? sourceDir = null)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        string targetDir = ResolveBatchDir(manifest.BatchId);
        Directory.CreateDirectory(targetDir);

        if (sourceDir is not null && !PathsEqual(sourceDir, targetDir))
        {
            CopyReferencedFiles(manifest, sourceDir, targetDir);
        }

        WriteJsonAtomic(Path.Combine(targetDir, "review_manifest.json"), manifest);
        return manifest;
    }

    private string ResolveBatchDir(string batchId)
    {
        if (string.IsNullOrWhiteSpace(batchId) || !batchId.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.'))
        {
            throw new ArgumentException($"Invalid batchId '{batchId}'.", nameof(batchId));
        }

        if (batchId.Contains("..", StringComparison.Ordinal))
        {
            throw new ArgumentException($"Invalid batchId '{batchId}'.", nameof(batchId));
        }

        return Path.Combine(_paths.ReviewsInboxDir, batchId);
    }

    private UnitReviewState MergeUnitState(string unitId, UnitReviewState? existing)
    {
        string? overrideFile = existing?.OverrideFile ?? _overrideStore.FindOverrideRepoPath(unitId);
        return new UnitReviewState
        {
            Decision = NormalizeDecision(existing?.Decision),
            OverallNote = existing?.OverallNote ?? string.Empty,
            OverrideFile = overrideFile,
            UpdatedAt = existing?.UpdatedAt ?? string.Empty,
            Annotations = existing?.Annotations ?? [],
        };
    }

    private static ReviewStateFile ReadStateFile(string batchDir)
    {
        string path = Path.Combine(batchDir, "review_state.json");
        return File.Exists(path) ? ReadJson<ReviewStateFile>(path) ?? new ReviewStateFile() : new ReviewStateFile();
    }

    private static ReviewBatchSummary BuildSummary(ReviewManifest manifest, ReviewStateFile state)
    {
        int approved = 0;
        int needsFix = 0;
        int redesign = 0;
        int pending = 0;
        foreach (ReviewManifestItem item in manifest.Items)
        {
            string decision = state.Units.TryGetValue(item.UnitId, out UnitReviewState? u) ? NormalizeDecision(u.Decision) : "pending";
            if (decision == "approved") approved++;
            else if (decision == "needs_fix") needsFix++;
            else if (decision == "redesign") redesign++;
            else pending++;
        }

        return new ReviewBatchSummary
        {
            BatchId = manifest.BatchId,
            Title = manifest.Title,
            CreatedAt = manifest.CreatedAt,
            SubmittedBy = manifest.SubmittedBy,
            Total = manifest.Items.Count,
            Pending = pending,
            Approved = approved,
            NeedsFix = needsFix,
            Redesign = redesign,
        };
    }

    private static void CopyReferencedFiles(ReviewManifest manifest, string sourceDir, string targetDir)
    {
        foreach (ReviewManifestItem item in manifest.Items)
        {
            foreach (string rel in item.Renders.Values)
            {
                CopyIfExists(sourceDir, targetDir, rel);
            }

            if (item.Before is null)
            {
                continue;
            }

            foreach (string rel in item.Before.Values)
            {
                CopyIfExists(sourceDir, targetDir, rel);
            }
        }
    }

    private static void CopyIfExists(string sourceDir, string targetDir, string relPath)
    {
        if (string.IsNullOrWhiteSpace(relPath))
        {
            return;
        }

        string cleaned = relPath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
        string src = Path.GetFullPath(Path.Combine(sourceDir, cleaned));
        string srcRoot = Path.GetFullPath(sourceDir).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!src.StartsWith(srcRoot, StringComparison.Ordinal) || !File.Exists(src))
        {
            return;
        }

        string dst = Path.GetFullPath(Path.Combine(targetDir, cleaned));
        string dstRoot = Path.GetFullPath(targetDir).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!dst.StartsWith(dstRoot, StringComparison.Ordinal))
        {
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
        File.Copy(src, dst, overwrite: true);
    }

    private static string NormalizeDecision(string? decision) => (decision ?? "pending").Trim().ToLowerInvariant() switch
    {
        "approved" => "approved",
        "needs_fix" or "needsfix" => "needs_fix",
        "redesign" => "redesign",
        _ => "pending",
    };

    private static T? ReadJson<T>(string path) => JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions);

    private static void WriteJsonAtomic<T>(string path, T value)
    {
        string dir = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(dir);
        string tmp = Path.Combine(dir, $".{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");
        File.WriteAllText(tmp, JsonSerializer.Serialize(value, JsonOptions));
        File.Move(tmp, path, overwrite: true);
    }

    private static bool PathsEqual(string a, string b) =>
        string.Equals(
            Path.GetFullPath(a).TrimEnd(Path.DirectorySeparatorChar),
            Path.GetFullPath(b).TrimEnd(Path.DirectorySeparatorChar),
            StringComparison.Ordinal);
}
