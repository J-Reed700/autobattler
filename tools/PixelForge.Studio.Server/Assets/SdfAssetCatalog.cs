using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;

namespace PixelForge.Studio.Server.Assets;

/// <summary>Discovers <c>AstralBreach.Art</c> SDF assets (emblems, cards, backdrops) and metadata.</summary>
public sealed class SdfAssetCatalog
{
    private static readonly ImmutableArray<string> DefaultUnitLayers = ["standard", "elite", "champion"];
    private static readonly ImmutableArray<string> DefaultSdfLayers = ["default"];
    private static readonly ImmutableArray<string> BackdropLayers = ["composite", "sky", "far", "near"];

    private readonly HarnessAssemblyHost _harness;
    private readonly OverrideStore _overrideStore;

    /// <summary>Initializes the SDF asset catalog.</summary>
    public SdfAssetCatalog(HarnessAssemblyHost harness, OverrideStore overrideStore)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(overrideStore);
        _harness = harness;
        _overrideStore = overrideStore;
    }

    /// <summary>Lists all registered Map Emblems, Card Banners, and Parallax Backdrops.</summary>
    public IReadOnlyList<AssetSummary> ListSdfAssets()
    {
        if (!_harness.IsLoaded && !_harness.TryPreload())
        {
            return [];
        }

        return _harness.RunAsync(ReadFromContext).GetAwaiter().GetResult();
    }

    private IReadOnlyList<AssetSummary> ReadFromContext(HarnessPipelineContext ctx)
    {
        List<AssetSummary> items = [];
        AddKeys(items, ReadKnownKeys(ctx.MapEmblemRendererType), "emblem", "Map Emblem", 64, 64, DefaultSdfLayers);
        AddKeys(items, ReadKnownKeys(ctx.CardArtRendererType), "card", "Card Banner", 160, 80, DefaultSdfLayers);
        AddKeys(items, ReadKnownKeys(ctx.BackdropRendererType), "backdrop", "Backdrop", 320, 180, BackdropLayers);
        return items;
    }

    private void AddKeys(
        List<AssetSummary> items,
        IEnumerable<string> keys,
        string assetKind,
        string factionLabel,
        int width,
        int height,
        ImmutableArray<string> layers)
    {
        foreach (string key in keys)
        {
            items.Add(new AssetSummary
            {
                AssetKind = assetKind,
                UnitId = key,
                Name = FormatDisplayName(key),
                Spec = $"sdf:{assetKind}:{key}",
                Faction = factionLabel,
                UnitClass = assetKind,
                Tags = [factionLabel],
                HasOverride = _overrideStore.FindOverrideRepoPath(key, assetKind) is not null,
                Width = width,
                Height = height,
                Layers = layers.IsDefaultOrEmpty ? DefaultUnitLayers : layers,
            });
        }
    }

    private static IEnumerable<string> ReadKnownKeys(Type rendererType)
    {
        PropertyInfo? prop = rendererType.GetProperty("KnownKeys", BindingFlags.Public | BindingFlags.Static);
        if (prop?.GetValue(null) is IEnumerable<string> keys)
        {
            return keys;
        }

        return [];
    }

    private static string FormatDisplayName(string key)
    {
        string trimmed = key
            .Replace("map_icon_", string.Empty, StringComparison.Ordinal)
            .Replace("card_art_", string.Empty, StringComparison.Ordinal)
            .Replace("bg_", string.Empty, StringComparison.Ordinal);
        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(trimmed.Replace('_', ' '));
    }
}
