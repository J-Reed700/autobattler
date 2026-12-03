using System.Collections.Frozen;
using System.Globalization;
using System.Text.Json;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Assets;

/// <summary>Lists UnitForge units from <c>units.txt</c> enriched with <c>data/units.json</c> and override status.</summary>
public sealed class AssetCatalogService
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

    /// <summary>Initializes the catalog service.</summary>
    public AssetCatalogService(StudioPaths paths, SdfAssetCatalog sdfCatalog)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(sdfCatalog);
        _paths = paths;
        _sdfCatalog = sdfCatalog;
    }

    /// <summary>Reads all UnitForge and SDF assets with metadata and override flags.</summary>
    public IReadOnlyList<AssetSummary> ListAssets()
    {
        Dictionary<string, UnitMetadata> metadata = LoadUnitMetadata();
        List<AssetSummary> assets = [];
        if (File.Exists(_paths.UnitsTxtPath))
        {
            foreach (string rawLine in File.ReadLines(_paths.UnitsTxtPath))
            {
                string line = rawLine.Trim();
                if (!line.StartsWith("u:", StringComparison.Ordinal))
                {
                    continue;
                }

                string[] parts = line.Split(':');
                if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
                {
                    continue;
                }

                string unitId = parts[1].Trim();
                assets.Add(BuildSummary(unitId, line, metadata));
            }
        }

        assets.AddRange(_sdfCatalog.ListSdfAssets());
        return assets;
    }

    /// <summary>Finds the default spec string for <paramref name="unitId"/>, or synthesizes a fallback.</summary>
    public string ResolveSpec(string unitId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitId);
        if (File.Exists(_paths.UnitsTxtPath))
        {
            string prefix = $"u:{unitId}:";
            foreach (string rawLine in File.ReadLines(_paths.UnitsTxtPath))
            {
                string line = rawLine.Trim();
                if (line.StartsWith(prefix, StringComparison.Ordinal))
                {
                    return line;
                }
            }
        }

        return $"u:{unitId}:Sword_Idle:0.3";
    }

    private AssetSummary BuildSummary(string unitId, string spec, Dictionary<string, UnitMetadata> metadata)
    {
        bool hasMeta = metadata.TryGetValue(unitId, out UnitMetadata? meta);
        string overridePath = Path.Combine(_paths.OverridesDir, $"{unitId}.pfo.json");
        string faction = hasMeta && meta!.Traits.Count > 0
            ? meta.Traits[0]
            : InferFaction(unitId);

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

    private Dictionary<string, UnitMetadata> LoadUnitMetadata()
    {
        Dictionary<string, UnitMetadata> result = new(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(_paths.DataUnitsJsonPath))
        {
            return result;
        }

        using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(_paths.DataUnitsJsonPath));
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

    private static string FormatDisplayName(string unitId)
    {
        TextInfo textInfo = CultureInfo.InvariantCulture.TextInfo;
        return textInfo.ToTitleCase(unitId.Replace('_', ' '));
    }

    private sealed record UnitMetadata(string Name, string UnitClass, IReadOnlyList<string> Traits);
}
