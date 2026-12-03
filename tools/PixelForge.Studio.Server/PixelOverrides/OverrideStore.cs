using System.Text.Json;
using System.Text.Json.Serialization;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Atomic reader and writer for <c>art/unitforge/overrides/&lt;unitId&gt;.pfo.json</c>.</summary>
public sealed class OverrideStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
    };

    private readonly StudioPaths _paths;

    /// <summary>Initializes the override store.</summary>
    public OverrideStore(StudioPaths paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        _paths = paths;
    }

    /// <summary>Returns the repo-relative path if an override exists for <paramref name="unitId"/>, else null.</summary>
    public string? FindOverrideRepoPath(string unitId, string assetKind = "unitforge")
    {
        string file = ResolveFilePath(unitId, assetKind);
        return File.Exists(file) ? _paths.ToRepoRelative(file) : null;
    }

    /// <summary>Loads the saved <see cref="OverrideDocument"/> for <paramref name="unitId"/>, or returns null.</summary>
    public OverrideDocument? Load(string unitId, string assetKind = "unitforge")
    {
        string file = ResolveFilePath(unitId, assetKind);
        if (!File.Exists(file))
        {
            return null;
        }

        string json = File.ReadAllText(file);
        return JsonSerializer.Deserialize<OverrideDocument>(json, JsonOptions);
    }

    /// <summary>Atomically writes <paramref name="document"/> to the override file for <paramref name="unitId"/>.</summary>
    public OverrideDocument Save(string unitId, OverrideDocument document, string? assetKind = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        string kind = NormalizeKind(assetKind ?? document.AssetKind);
        string file = ResolveFilePath(unitId, kind);
        string dir = Path.GetDirectoryName(file)!;
        Directory.CreateDirectory(dir);

        OverrideDocument normalized = new()
        {
            SchemaVersion = document.SchemaVersion <= 0 ? 1 : document.SchemaVersion,
            AssetKind = kind,
            UnitId = unitId,
            Spec = document.Spec,
            UpdatedAt = DateTime.UtcNow.ToString("O"),
            ProceduralTweaks = document.ProceduralTweaks,
            Tiers = document.Tiers,
        };

        string tempPath = Path.Combine(dir, $".{unitId}.{Guid.NewGuid():N}.tmp");
        string json = JsonSerializer.Serialize(normalized, JsonOptions);
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, file, overwrite: true);
        return normalized;
    }

    private string ResolveFilePath(string unitId, string assetKind)
    {
        if (string.IsNullOrWhiteSpace(unitId) || !IsSafeId(unitId))
        {
            throw new ArgumentException($"Invalid unitId '{unitId}'.", nameof(unitId));
        }

        string kind = NormalizeKind(assetKind);
        return kind == "unitforge"
            ? Path.Combine(_paths.OverridesDir, $"{unitId}.pfo.json")
            : Path.Combine(_paths.DataArtOverridesDir, $"{kind}_{unitId}.pfo.json");
    }

    private static string NormalizeKind(string? assetKind) => (assetKind ?? "unitforge").Trim().ToLowerInvariant() switch
    {
        "emblem" => "emblem",
        "card" => "card",
        "backdrop" => "backdrop",
        _ => "unitforge",
    };

    private static bool IsSafeId(string id) =>
        id.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-');
}
