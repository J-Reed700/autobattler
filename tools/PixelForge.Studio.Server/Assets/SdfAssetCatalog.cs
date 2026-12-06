using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;

namespace PixelForge.Studio.Server.Assets;

/// <summary>Discovers and caches <c>AstralBreach.Art</c> SDF assets (emblems, cards, backdrops).</summary>
public sealed class SdfAssetCatalog : IDisposable
{
    private static readonly ImmutableArray<string> DefaultUnitLayers = ["standard", "elite", "champion"];
    private static readonly ImmutableArray<string> DefaultSdfLayers = ["default"];
    private static readonly ImmutableArray<string> BackdropLayers = ["composite", "sky", "far", "near"];

    private readonly HarnessAssemblyHost _harness;
    private readonly OverrideStore _overrideStore;
    private readonly SemaphoreSlim _cacheLock = new(1, 1);
    private IReadOnlyList<AssetSummary>? _cached;

    /// <summary>Initializes the SDF asset catalog.</summary>
    public SdfAssetCatalog(HarnessAssemblyHost harness, OverrideStore overrideStore)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(overrideStore);
        _harness = harness;
        _overrideStore = overrideStore;
        _harness.Reloaded += Invalidate;
        _overrideStore.Saved += (_, _) => Invalidate();
    }

    /// <summary>Invalidates the cached SDF asset catalog.</summary>
    public void Invalidate() => Volatile.Write(ref _cached, null);

    /// <inheritdoc />
    public void Dispose() => _cacheLock.Dispose();

    /// <summary>Lists all registered Map Emblems, Card Banners, and Parallax Backdrops asynchronously.</summary>
    public async Task<IReadOnlyList<AssetSummary>> ListSdfAssetsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AssetSummary>? snapshot = Volatile.Read(ref _cached);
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

            if (!_harness.IsLoaded && !_harness.TryPreload())
            {
                return [];
            }

            IReadOnlyList<AssetSummary> loaded = await _harness.RunAsync(ReadFromContext, cancellationToken).ConfigureAwait(false);
            Volatile.Write(ref _cached, loaded);
            return loaded;
        }
        finally
        {
            _cacheLock.Release();
        }
    }

    private IReadOnlyList<AssetSummary> ReadFromContext(HarnessPipelineContext ctx)
    {
        List<AssetSummary> items = [];
        int emblemSize = (int)ctx.MapEmblemRendererType.GetField("NativeSize")!.GetRawConstantValue()!;
        AddKeys(items, ReadKnownKeys(ctx.MapEmblemRendererType), "emblem", "Map Emblem", emblemSize, emblemSize, DefaultSdfLayers);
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
        return prop?.GetValue(null) is IEnumerable<string> keys ? keys : [];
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
