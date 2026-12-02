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
    public string? FindOverrideRepoPath(string unitId)
    {
        string file = ResolveFilePath(unitId);
        return File.Exists(file) ? _paths.ToRepoRelative(file) : null;
    }

    /// <summary>Loads the saved <see cref="OverrideDocument"/> for <paramref name="unitId"/>, or returns null.</summary>
    public OverrideDocument? Load(string unitId)
    {
        string file = ResolveFilePath(unitId);
        if (!File.Exists(file))
        {
            return null;
        }

        string json = File.ReadAllText(file);
        return JsonSerializer.Deserialize<OverrideDocument>(json, JsonOptions);
    }

    /// <summary>Atomically writes <paramref name="document"/> to <c>art/unitforge/overrides/&lt;unitId&gt;.pfo.json</c>.</summary>
    public OverrideDocument Save(string unitId, OverrideDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        string file = ResolveFilePath(unitId);
        Directory.CreateDirectory(_paths.OverridesDir);

        OverrideDocument normalized = new()
        {
            SchemaVersion = document.SchemaVersion <= 0 ? 1 : document.SchemaVersion,
            AssetKind = string.IsNullOrWhiteSpace(document.AssetKind) ? "unitforge" : document.AssetKind,
            UnitId = unitId,
            Spec = document.Spec,
            UpdatedAt = DateTime.UtcNow.ToString("O"),
            ProceduralTweaks = document.ProceduralTweaks,
            Tiers = document.Tiers,
        };

        string tempPath = Path.Combine(_paths.OverridesDir, $".{unitId}.{Guid.NewGuid():N}.tmp");
        string json = JsonSerializer.Serialize(normalized, JsonOptions);
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, file, overwrite: true);
        return normalized;
    }

    private string ResolveFilePath(string unitId)
    {
        if (string.IsNullOrWhiteSpace(unitId) || !IsSafeId(unitId))
        {
            throw new ArgumentException($"Invalid unitId '{unitId}'.", nameof(unitId));
        }

        return Path.Combine(_paths.OverridesDir, $"{unitId}.pfo.json");
    }

    private static bool IsSafeId(string id) =>
        id.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-');
}
