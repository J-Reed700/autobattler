using System.Collections.Frozen;
using System.Globalization;
using System.Text.Json;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Assets;

/// <summary>Lists and caches UnitForge units from <c>units.txt</c> enriched with <c>data/units.json</c> and override status.</summary>
public sealed class AssetCatalogService : IDisposable
{
    private static readonly FrozenDictionary<string, string> PrefixFactions =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["forge_"] = "Forge",
            ["chrono_"] = "Chrono",
            ["aegis_"] = "Aegis",
            ["eclipse_"] = "Eclipse",
            ["kinetic_"] = "Kinetic",
            ["ossuary_"] = "Ossuary",
            ["void_"] = "Void",
            ["boss_"] = "Boss",
            ["enemy_"] = "Enemy",
            ["commander_"] = "Commander",
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    private readonly StudioPaths _paths;
    private readonly SdfAssetCatalog _sdfCatalog;
    private readonly SemaphoreSlim _cacheLock = new(1, 1);
    private CachedCatalog? _cached;

    /// <summary>Initializes the catalog service.</summary>
    public AssetCatalogService(
        StudioPaths paths,
        SdfAssetCatalog sdfCatalog,
        HarnessAssemblyHost harness,
        OverrideStore overrideStore)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(sdfCatalog);
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(overrideStore);
        _paths = paths;
        _sdfCatalog = sdfCatalog;
        harness.Reloaded += Invalidate;
        overrideStore.Saved += (_, _) => Invalidate();
    }

    /// <summary>Invalidates the cached unit and SDF asset catalog.</summary>
    public void Invalidate()
    {
        Volatile.Write(ref _cached, null);
        _sdfCatalog.Invalidate();
    }

    /// <inheritdoc />
    public void Dispose() => _cacheLock.Dispose();

    /// <summary>Reads all UnitForge and SDF assets asynchronously with caching.</summary>
    public async Task<IReadOnlyList<AssetSummary>> ListAssetsAsync(CancellationToken cancellationToken = default)
    {
        CachedCatalog cache = await GetOrBuildAsync(cancellationToken).ConfigureAwait(false);
        return cache.Assets;
    }

    /// <summary>Finds the default spec string for <paramref name="unitId"/>, or synthesizes a fallback.</summary>
    public async Task<string> ResolveSpecAsync(string unitId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitId);
        CachedCatalog cache = await GetOrBuildAsync(cancellationToken).ConfigureAwait(false);
        return cache.SpecsByUnitId.TryGetValue(unitId, out string? spec) ? spec : $"u:{unitId}:Sword_Idle:0.3";
    }

    private async Task<CachedCatalog> GetOrBuildAsync(CancellationToken cancellationToken)
    {
        CachedCatalog? snapshot = Volatile.Read(ref _cached);
        if (snapshot is not null)
        {
            return snapshot;
        }

        await _cacheLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            snapshot = Volatile.Read(ref _cached);
            if (snapshot is not null)
            {
                return snapshot;
            }

            CachedCatalog built = await BuildCatalogAsync(cancellationToken).ConfigureAwait(false);
            Volatile.Write(ref _cached, built);
            return built;
        }
        finally
        {
            _cacheLock.Release();
        }
    }

    private async Task<CachedCatalog> BuildCatalogAsync(CancellationToken cancellationToken)
    {
        Dictionary<string, UnitMetadata> metadata = await LoadUnitMetadataAsync(cancellationToken).ConfigureAwait(false);
        List<AssetSummary> assets = [];
        Dictionary<string, string> specs = new(StringComparer.OrdinalIgnoreCase);

        if (File.Exists(_paths.UnitsTxtPath))
        {
            string[] lines = await File.ReadAllLinesAsync(_paths.UnitsTxtPath, cancellationToken).ConfigureAwait(false);
            foreach (string rawLine in lines)
            {
                if (TryParseUnitLine(rawLine, out string unitId, out string spec))
                {
                    specs[unitId] = spec;
                    assets.Add(BuildSummary(unitId, spec, metadata));
                }
            }
        }

        IReadOnlyList<AssetSummary> sdfAssets = await _sdfCatalog.ListSdfAssetsAsync(cancellationToken).ConfigureAwait(false);
        assets.AddRange(sdfAssets);
        return new CachedCatalog(assets, specs);
    }

    private static bool TryParseUnitLine(string rawLine, out string unitId, out string spec)
    {
        unitId = string.Empty;
        spec = rawLine.Trim();
        if (!spec.StartsWith("u:", StringComparison.Ordinal))
        {
            return false;
        }

        string[] parts = spec.Split(':');
        if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
        {
            return false;
        }

        unitId = parts[1].Trim();
        return true;
    }

    private AssetSummary BuildSummary(string unitId, string spec, Dictionary<string, UnitMetadata> metadata)
    {
        bool hasMeta = metadata.TryGetValue(unitId, out UnitMetadata? meta);
        string overridePath = Path.Combine(_paths.OverridesDir, $"{unitId}.pfo.json");
        string faction = hasMeta && meta!.Traits.Count > 0 ? meta.Traits[0] : InferFaction(unitId);

        return new AssetSummary
        {
            AssetKind = "unitforge",
            UnitId = unitId,
            Name = hasMeta ? meta!.Name : FormatDisplayName(unitId),
            Spec = spec,
            Faction = faction,
            UnitClass = hasMeta ? meta!.UnitClass : string.Empty,
            Tags = hasMeta ? meta!.Traits : [],
            HasOverride = File.Exists(overridePath),
        };
    }

    private async Task<Dictionary<string, UnitMetadata>> LoadUnitMetadataAsync(CancellationToken cancellationToken)
    {
        Dictionary<string, UnitMetadata> result = new(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(_paths.DataUnitsJsonPath))
        {
            return result;
        }

        string json = await File.ReadAllTextAsync(_paths.DataUnitsJsonPath, cancellationToken).ConfigureAwait(false);
        using JsonDocument doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            return result;
        }

        foreach (JsonElement item in doc.RootElement.EnumerateArray())
        {
            AddUnitMetadata(item, result);
        }

        return result;
    }

    private static void AddUnitMetadata(JsonElement item, Dictionary<string, UnitMetadata> result)
    {
        if (!item.TryGetProperty("id", out JsonElement idElem) || idElem.GetString() is not { } id)
        {
            return;
        }

        string name = item.TryGetProperty("name", out JsonElement nElem) && nElem.GetString() is { } n
            ? n
            : FormatDisplayName(id);
        string unitClass = item.TryGetProperty("unitClass", out JsonElement cElem) && cElem.GetString() is { } uc
            ? uc
            : string.Empty;
        List<string> traits = [];
        if (item.TryGetProperty("traits", out JsonElement tElem) && tElem.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement t in tElem.EnumerateArray())
            {
                if (t.GetString() is { Length: > 0 } trait)
                {
                    traits.Add(trait);
                }
            }
        }

        result[id] = new UnitMetadata(name, unitClass, traits);
    }

    private static string InferFaction(string unitId)
    {
        foreach ((string prefix, string faction) in PrefixFactions)
        {
            if (unitId.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return faction;
            }
        }

        return "Showcase";
    }

    private static string FormatDisplayName(string unitId) =>
        CultureInfo.InvariantCulture.TextInfo.ToTitleCase(unitId.Replace('_', ' '));

    private sealed record UnitMetadata(string Name, string UnitClass, IReadOnlyList<string> Traits);

    private sealed record CachedCatalog(IReadOnlyList<AssetSummary> Assets, Dictionary<string, string> SpecsByUnitId);
}
