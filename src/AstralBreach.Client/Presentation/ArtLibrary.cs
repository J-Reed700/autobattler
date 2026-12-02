using AstralBreach.Art.Backdrops;
using AstralBreach.Art.Props.Banners;
using AstralBreach.Art.Props.Emblems;
using AstralBreach.Art.Units;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;
using PixelForge.Scenery;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The game's generated art: PixelForge unit portraits, map emblems, card banners and backdrops, each rendered the
/// first time it is asked for and kept for the rest of the library's life. No raster art is loaded from disk. The
/// game's composition root builds one and hands it to what draws art; it is safe to ask from any thread.
/// </summary>
public sealed class ArtLibrary
{
    /// <summary>PixelForge portraits are 80 px; two-times nearest-neighbour keeps them crisp at card and token sizes.</summary>
    private const int PortraitUpscale = 2;

    /// <summary>Map emblems are 64 px; three-times gives the 192 px medallion texture the star chart expects.</summary>
    private const int EmblemUpscale = 3;

    /// <summary>Card banners are 160×80; two-times gives a 320×160 banner (and 640×100 strips).</summary>
    private const int BannerUpscale = 2;

    /// <summary>Texture metadata: the wide strip render of a portrait or diorama, for banners much wider than 2:1.</summary>
    private const string StripMeta = "pixelforge_strip";

    private readonly object _cacheLock = new();
    private readonly Dictionary<string, Texture2D> _textures = new(StringComparer.Ordinal);
    private readonly Dictionary<string, BackdropTextures> _backdrops = new(StringComparer.Ordinal);

    /// <summary>Returns the cached PixelForge portrait for a domain <see cref="UnitDefId"/>.</summary>
    public Texture2D GetUnitPortrait(UnitDefId unitDefId) => GetUnitPortrait(unitDefId.Value);

    /// <summary>
    /// Returns the cached PixelForge portrait for a raw unit definition id: the unit's 3D recipe raymarched and
    /// shaded as 2.5D pixel art on its faction backdrop. A blank id throws.
    /// </summary>
    public Texture2D GetUnitPortrait(string unitDefId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitDefId);
        return GetOrGenerateTexture($"pixelforge:unit:{unitDefId.Trim()}", () => Portrait(unitDefId.Trim()));
    }

    /// <summary>
    /// Returns the cached PixelForge vista for a backdrop key as its three parallax layers. The layers stay at
    /// native resolution; <see cref="ProceduralBackdropLibrary"/> draws them with nearest filtering.
    /// </summary>
    public BackdropTextures GetBackdrop(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        lock (_cacheLock)
        {
            if (_backdrops.TryGetValue(key, out BackdropTextures? cached))
            {
                return cached;
            }
        }

        PixelBackdrop backdrop = BackdropRenderer.Render(key);
        var textures = new BackdropTextures(PixelArtTexture.From(backdrop.Sky, 1), PixelArtTexture.From(backdrop.Far, 1), PixelArtTexture.From(backdrop.Near, 1));
        lock (_cacheLock)
        {
            _backdrops[key] = textures;
        }

        return textures;
    }

    /// <summary>Returns the cached PixelForge medallion for a map node icon key: the node's 3D emblem on a coin face. A blank key throws.</summary>
    public Texture2D GetMapIcon(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return GetOrGenerateTexture($"pixelforge:map:{name.Trim()}", () => PixelArtTexture.From(MapEmblemRenderer.Render(name.Trim()), EmblemUpscale));
    }

    /// <summary>Returns the cached PixelForge diorama banner for a card or relic art key. A blank key throws.</summary>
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

    private static Texture2D Portrait(string unitDefId)
    {
        ImageTexture texture = PixelArtTexture.From(UnitPortraitRenderer.RenderPortrait(unitDefId), PortraitUpscale);
        texture.SetMeta(StripMeta, PixelArtTexture.From(UnitPortraitRenderer.RenderStrip(unitDefId), BannerUpscale));
        return texture;
    }

    private static Texture2D CardArt(string key)
    {
        ImageTexture texture = PixelArtTexture.From(CardArtRenderer.Render(key), BannerUpscale);
        texture.SetMeta(StripMeta, PixelArtTexture.From(CardArtRenderer.Render(key, CardArtFormat.Strip), BannerUpscale));
        return texture;
    }

    private Texture2D GetOrGenerateTexture(string key, Func<Texture2D> factory)
    {
        lock (_cacheLock)
        {
            if (_textures.TryGetValue(key, out Texture2D? cached))
            {
                return cached;
            }
        }

        Texture2D created = factory();
        lock (_cacheLock)
        {
            if (_textures.TryGetValue(key, out Texture2D? existing))
            {
                return existing;
            }

            _textures[key] = created;
            return created;
        }
    }
}
