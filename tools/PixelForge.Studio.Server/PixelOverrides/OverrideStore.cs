using System.Text.Json;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Atomic reader and writer for <c>art/unitforge/overrides/&lt;unitId&gt;.pfo.json</c> and SDF overrides.</summary>
public sealed class OverrideStore
{
    private readonly StudioPaths _paths;

    /// <summary>Initializes the override store.</summary>
    public OverrideStore(StudioPaths paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        _paths = paths;
    }

    /// <summary>Raised after an override document is saved with <c>(unitId, assetKind)</c>.</summary>
    public event Action<string, string>? Saved;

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
        return JsonSerializer.Deserialize<OverrideDocument>(json, StudioJson.CamelCaseIndented);
    }

    /// <summary>Atomically writes <paramref name="document"/> to the override file for <paramref name="unitId"/>.</summary>
    public OverrideDocument Save(string unitId, OverrideDocument document, string? assetKind = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        string safeId = SafePathGuard.ValidateId(unitId, nameof(unitId));
        string kind = SafePathGuard.NormalizeAssetKind(assetKind ?? document.AssetKind);
        string file = ResolveFilePath(safeId, kind);

        OverrideDocument normalized = new()
        {
            SchemaVersion = document.SchemaVersion <= 0 ? 1 : document.SchemaVersion,
            AssetKind = kind,
            UnitId = safeId,
            Spec = document.Spec,
            UpdatedAt = DateTime.UtcNow.ToString("O"),
            ProceduralTweaks = document.ProceduralTweaks,
            Tiers = document.Tiers,
        };

        string json = JsonSerializer.Serialize(normalized, StudioJson.CamelCaseIndented);
        AtomicFileWriter.WriteAllText(file, json);
        Saved?.Invoke(safeId, kind);
        return normalized;
    }

    private string ResolveFilePath(string unitId, string assetKind)
    {
        string safeId = SafePathGuard.ValidateId(unitId, nameof(unitId));
        string kind = SafePathGuard.NormalizeAssetKind(assetKind);
        return kind == "unitforge"
            ? Path.Combine(_paths.OverridesDir, $"{safeId}.pfo.json")
            : Path.Combine(_paths.DataArtOverridesDir, $"{kind}_{safeId}.pfo.json");
    }
}
