using System.Collections.Frozen;
using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Shading;

namespace AstralBreach.Art.Props.Banners;

/// <summary>Card art key in, pixel-art diorama out, as a 2:1 banner or a wide strip.</summary>
public static class CardArtRenderer
{
    private static readonly CameraAngle Angle = new(0f, 16f);

    private static readonly FrozenDictionary<string, (CardArtKind Kind, UnitFaction Look)> Keys =
        new Dictionary<string, (CardArtKind, UnitFaction)>(StringComparer.Ordinal)
        {
            ["card_art_order_strike"] = (CardArtKind.OrderStrike, UnitFaction.Kinetic),
            ["card_art_order_tactical"] = (CardArtKind.OrderTactical, UnitFaction.Aegis),
            ["card_art_order_shield"] = (CardArtKind.OrderShield, UnitFaction.Aegis),
            ["card_art_order_blight"] = (CardArtKind.OrderBlight, UnitFaction.Ossuary),
            ["card_art_order_chrono"] = (CardArtKind.OrderChrono, UnitFaction.Chrono),
            ["card_art_order_shift"] = (CardArtKind.OrderShift, UnitFaction.Kinetic),
            ["card_art_order_salvo"] = (CardArtKind.OrderSalvo, UnitFaction.Forge),
            ["card_art_augment_weapon"] = (CardArtKind.AugmentWeapon, UnitFaction.Forge),
            ["card_art_augment_armor"] = (CardArtKind.AugmentArmor, UnitFaction.Chrono),
            ["card_art_augment_aura"] = (CardArtKind.AugmentAura, UnitFaction.Eclipse),
            ["card_art_augment_flux"] = (CardArtKind.AugmentFlux, UnitFaction.Chrono),
            ["card_art_relic_cache"] = (CardArtKind.RelicCache, UnitFaction.Void),
            ["card_art_relic_chrono"] = (CardArtKind.RelicChrono, UnitFaction.Chrono),
            ["card_art_relic_reactor"] = (CardArtKind.RelicReactor, UnitFaction.Forge),
            ["card_art_relic_sigil"] = (CardArtKind.RelicSigil, UnitFaction.Void),
        }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>Every key this renderer draws; unknown keys throw <see cref="KeyNotFoundException"/>.</summary>
    public static IEnumerable<string> KnownKeys => Keys.Keys;

    public static bool IsKnown(string artKey) => Keys.ContainsKey(artKey);

    public static PixelCanvas Render(string artKey) => Render(artKey, CardArtFormat.Banner);

    public static PixelCanvas Render(string artKey, CardArtFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);
        if (!Keys.TryGetValue(artKey, out (CardArtKind Kind, UnitFaction Look) entry))
        {
            throw new KeyNotFoundException($"Unknown card art key '{artKey}'.");
        }

        (CardArtKind kind, UnitFaction faction) = entry;
        FactionLook look = FactionLook.For(faction);
        CardScene scene = CardArtModels.Build(kind);
        OrthoCamera camera = CameraFraming.Fit(scene.Subject, Angle, format.Width, format.Height, format.Margins);
        PixelCanvas sprite = SpriteRenderer.Render(scene.Full, camera, UnitPaletteFactory.Create(look), LightRig.Portrait(look.Energy));
        return BannerComposer.Compose(sprite, look.Backdrop, look.Energy);
    }
}
