using AstralBreach.Art.Backdrops;
using AstralBreach.Art.Props.Banners;
using AstralBreach.Art.Props.Emblems;
using AstralBreach.Art.Units;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;
using PixelForge.Imaging;
using PixelForge.Scenery;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The game's art: PixelForge unit portraits, map emblems, card banners and backdrops, each made the first time it is
/// asked for and kept for the rest of the library's life. A unit's portrait is the one the unit forge baked for its
/// promotion stage when the build ships it, and is rendered otherwise; emblems, banners and backdrops are rendered,
/// with any overrides saved from the Studio painted on. The game's composition root builds one and hands it to what
/// draws art; it is safe to ask from any thread.
/// </summary>
public sealed class ArtLibrary
{
    /// <summary>
    /// Unit portraits are 128 px rendered (2× upscale to 256 px) and 256 px baked; crisp at card and token sizes.
    /// </summary>
    private const int PortraitUpscale = 2;

    /// <summary>Baked UnitForge portraits (256×256) and strips (320×160) already ship at target resolution.</summary>
    private const int BakedUpscale = 1;

    /// <summary>Map emblems are 64 px; three-times gives the 192 px medallion texture the star chart expects.</summary>
    private const int EmblemUpscale = 3;

    /// <summary>
    /// Card banners are 160×80 and rendered strips 320×50, so two-times gives a 320×160 banner and a 640×100 strip; a
    /// unit's baked strip is already 320×160.
    /// </summary>
    private const int BannerUpscale = 2;

    /// <summary>Backdrops are 320×180; three-times gives 960×540 integer-upscaled pixel art that drifts without shimmer.</summary>
    private const int BackdropUpscale = 3;

    /// <summary>Texture metadata: the wide strip of a portrait or diorama, which a wide banner shows in its place.</summary>
    private const string StripMeta = "pixelforge_strip";

    private readonly object _cacheLock = new();
    private readonly Dictionary<string, Texture2D> _textures = new(StringComparer.Ordinal);
    private readonly Dictionary<string, BackdropTextures> _backdrops = new(StringComparer.Ordinal);
    private readonly BakedUnitArt _bakedUnitArt;
    private readonly Func<string, Texture2D> _renderUnitPortrait;
    private readonly Action<Texture2D, Texture2D> _attachStrip;
    private readonly Func<string, BackdropTextures> _renderBackdrop;

    public ArtLibrary()
        : this(new BakedUnitArt())
    {
    }

    internal ArtLibrary(
        BakedUnitArt bakedUnitArt,
        Func<string, Texture2D>? renderUnitPortrait = null,
        Action<Texture2D, Texture2D>? attachStrip = null,
        Func<string, BackdropTextures>? renderBackdrop = null)
    {
        ArgumentNullException.ThrowIfNull(bakedUnitArt);
        _bakedUnitArt = bakedUnitArt;
        _renderUnitPortrait = renderUnitPortrait ?? RenderedPortrait;
        _attachStrip = attachStrip ?? ((portrait, strip) => portrait.SetMeta(StripMeta, strip));
        _renderBackdrop = renderBackdrop ?? RenderBackdropTextures;
    }

    /// <summary>Returns the cached portrait for a domain <see cref="UnitDefId"/> at its base stage.</summary>
    public Texture2D GetUnitPortrait(UnitDefId unitDefId) => GetUnitPortrait(unitDefId.Value, PromotionStage.Base);

    /// <summary>Returns the cached portrait for a domain <see cref="UnitDefId"/> at <paramref name="stage"/>.</summary>
    public Texture2D GetUnitPortrait(UnitDefId unitDefId, PromotionStage stage) => GetUnitPortrait(unitDefId.Value, stage);

    /// <summary>Returns the cached portrait for a raw unit definition id at its base stage. A blank id throws.</summary>
    public Texture2D GetUnitPortrait(string unitDefId) => GetUnitPortrait(unitDefId, PromotionStage.Base);

    /// <summary>
    /// Returns the cached portrait for a raw unit definition id at <paramref name="stage"/>: the portrait the unit
    /// forge baked for that stage when it baked the unit, matched regardless of case, else the unit's 3D recipe
    /// raymarched and shaded as 2.5D pixel art on its faction backdrop, the same at every stage. A blank id throws.
    /// </summary>
    public Texture2D GetUnitPortrait(string unitDefId, PromotionStage stage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitDefId);
        string id = unitDefId.Trim();
        int bakedTier = UnitForgeAssetPaths.TierNumber(stage);
        string? bakedId = _bakedUnitArt.BakedId(id);
        if (bakedId is null)
        {
            return GetOrGenerateTexture($"pixelforge:unit:{id}", () => _renderUnitPortrait(id));
        }

        return GetOrGenerateTexture($"unitforge:unit:{bakedId}:t{bakedTier}", () => BakedPortrait(bakedId, bakedTier));
    }

    /// <summary>
    /// Returns the cached PixelForge vista for a backdrop key as its three parallax layers, enlarged cleanly by a
    /// whole-number factor so <see cref="ProceduralBackdropLibrary"/> can drift them smoothly with linear filtering.
    /// </summary>
    public BackdropTextures GetBackdrop(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return GetOrAdd(_cacheLock, _backdrops, key, () => _renderBackdrop(key));
    }

    /// <summary>Returns the cached PixelForge medallion for a map node icon key: the node's 3D emblem on a coin face, with any Studio override. A blank key throws.</summary>
    public Texture2D GetMapIcon(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return GetOrGenerateTexture($"pixelforge:map:{name.Trim()}", () => MapEmblem(name.Trim()));
    }

    /// <summary>Returns the cached PixelForge diorama banner for a card or relic art key, with any Studio override. A blank key throws.</summary>
    public Texture2D GetCardArt(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return GetOrGenerateTexture($"pixelforge:card:{name.Trim()}", () => CardArt(name.Trim()));
    }

    /// <summary>
    /// Returns the art a card shows: its deployed unit's portrait, or else the diorama for its type, keyed on its
    /// name and description (see <see cref="CardArtResolver"/>).
    /// </summary>
    public Texture2D ResolveCardArtwork(
        CardType cardType,
        UnitDefId? deployUnitDefId,
        ArmamentSlot? augmentSlot,
        string? cardName,
        string? description)
    {
        if (deployUnitDefId.HasValue)
        {
            return GetUnitPortrait(deployUnitDefId.Value);
        }

        if (cardType == CardType.Unit)
        {
            throw new InvalidOperationException($"The unit card '{cardName}' deploys no unit, so it has no portrait.");
        }

        string text = $"{cardName} {description}";
        return cardType switch
        {
            CardType.Augment => GetCardArt(CardArtResolver.ResolveAugmentKey(augmentSlot, text)),
            CardType.Order => GetCardArt(CardArtResolver.ResolveOrderKey(cardName, description)),
            CardType.Banner => GetCardArt("card_art_relic_cache"),
            _ => throw new ArgumentOutOfRangeException(nameof(cardType), cardType, "No art is chosen for this card type."),
        };
    }

    /// <summary>The texture a wide banner should show: the art's strip render if it has one, else the texture itself.</summary>
    public static Texture2D WideVariant(Texture2D texture)
    {
        ArgumentNullException.ThrowIfNull(texture);
        return texture.HasMeta(StripMeta) ? texture.GetMeta(StripMeta).As<Texture2D>() : texture;
    }

    private Texture2D BakedPortrait(string bakedId, int bakedTier)
    {
        ImageTexture portrait = _bakedUnitArt.Portrait(bakedId, bakedTier, BakedUpscale);
        Texture2D strip = GetOrGenerateTexture($"unitforge:strip:{bakedId}", () => _bakedUnitArt.Strip(bakedId, BakedUpscale));
        _attachStrip(portrait, strip);
        return portrait;
    }

    private static BackdropTextures RenderBackdropTextures(string key)
    {
        PixelBackdrop backdrop = BackdropRenderer.Render(key);
        SdfOverrideApplier.ApplyIfPresent(backdrop.Sky, "backdrop", key, "sky");
        SdfOverrideApplier.ApplyIfPresent(backdrop.Far, "backdrop", key, "far");
        SdfOverrideApplier.ApplyIfPresent(backdrop.Near, "backdrop", key, "near");
        return new BackdropTextures(
            PixelArtTexture.From(backdrop.Sky, BackdropUpscale),
            PixelArtTexture.From(backdrop.Far, BackdropUpscale),
            PixelArtTexture.From(backdrop.Near, BackdropUpscale));
    }

    private static Texture2D RenderedPortrait(string unitDefId)
    {
        ImageTexture portrait = PixelArtTexture.Mipmapped(UnitPortraitRenderer.RenderPortrait(unitDefId), PortraitUpscale);
        portrait.SetMeta(StripMeta, PixelArtTexture.Mipmapped(UnitPortraitRenderer.RenderStrip(unitDefId), BannerUpscale));
        return portrait;
    }

    private static Texture2D MapEmblem(string key)
    {
        PixelCanvas emblem = MapEmblemRenderer.Render(key);
        SdfOverrideApplier.ApplyIfPresent(emblem, "emblem", key, "default");
        return PixelArtTexture.Mipmapped(emblem, EmblemUpscale);
    }

    private static Texture2D CardArt(string key)
    {
        PixelCanvas banner = CardArtRenderer.Render(key);
        SdfOverrideApplier.ApplyIfPresent(banner, "card", key, "default");
        PixelCanvas strip = CardArtRenderer.Render(key, CardArtFormat.Strip);
        SdfOverrideApplier.ApplyIfPresent(strip, "card", key, "strip");
        ImageTexture texture = PixelArtTexture.Mipmapped(banner, BannerUpscale);
        texture.SetMeta(StripMeta, PixelArtTexture.Mipmapped(strip, BannerUpscale));
        return texture;
    }

    private Texture2D GetOrGenerateTexture(string key, Func<Texture2D> factory) =>
        GetOrAdd(_cacheLock, _textures, key, factory);

    private static T GetOrAdd<T>(object cacheLock, Dictionary<string, T> cache, string key, Func<T> factory)
    {
        lock (cacheLock)
        {
            if (cache.TryGetValue(key, out T? cached))
            {
                return cached;
            }
        }

        T created = factory();
        lock (cacheLock)
        {
            if (cache.TryGetValue(key, out T? existing))
            {
                return existing;
            }

            cache[key] = created;
            return created;
        }
    }
}
