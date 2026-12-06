using System.Collections.Frozen;
using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace AstralBreach.Art.Props.Emblems;

/// <summary>Map icon key in, pixel-art medallion out: the node's 3D emblem framed for circular and octagonal Star Chart medallions.</summary>
public static class MapEmblemRenderer
{
    public const int NativeSize = 128;
    private static readonly FrameMargins StandardMargins = FrameMargins.Uniform(16);
    private static readonly FrameMargins DiagonalMargins = FrameMargins.Uniform(17);
    private static readonly FrameMargins OctagonMargins = FrameMargins.Uniform(19);
    private static readonly CameraAngle FrontAngle = new(0f, 12f);
    private static readonly CameraAngle VaultAngle = new(26.565f, 18f);

    private static readonly FrozenDictionary<string, (MapEmblemKind Kind, UnitFaction Look)> Keys =
        new Dictionary<string, (MapEmblemKind, UnitFaction)>(StringComparer.Ordinal)
        {
            ["map_icon_skirmish"] = (MapEmblemKind.Skirmish, UnitFaction.Aegis),
            ["map_icon_elite"] = (MapEmblemKind.Elite, UnitFaction.Void),
            ["map_icon_forge"] = (MapEmblemKind.Forge, UnitFaction.Forge),
            ["map_icon_market"] = (MapEmblemKind.Market, UnitFaction.Chrono),
            ["map_icon_shrine"] = (MapEmblemKind.Shrine, UnitFaction.Eclipse),
            ["map_icon_vault"] = (MapEmblemKind.Vault, UnitFaction.Kinetic),
            ["map_icon_armory"] = (MapEmblemKind.Armory, UnitFaction.Neutral),
        }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>Every key this renderer draws; unknown keys fall back to the elite emblem.</summary>
    public static IEnumerable<string> KnownKeys => Keys.Keys;

    public static PixelCanvas Render(string iconKey, int size = NativeSize)
    {
        (MapEmblemKind kind, UnitFaction faction) = Keys.GetValueOrDefault(iconKey, (MapEmblemKind.Elite, UnitFaction.Void));
        FactionLook look = FactionLook.For(faction);
        var model = MapEmblemModels.Build(kind);
        CameraAngle angle = kind == MapEmblemKind.Vault ? VaultAngle : FrontAngle;
        FrameMargins margins = MarginsFor(kind, size);
        OrthoCamera camera = CameraFraming.Fit(model, angle, size, size, margins);
        Rgb rimColor = kind == MapEmblemKind.Shrine
            ? look.Body.Trim.Lerp(look.Body.Plate, 0.45f)
            : look.Body.Plate.Lerp(look.Energy, 0.30f);
        ScenePalette palette = PaletteFor(kind, look);
        PixelCanvas sprite = SpriteRenderer.Render(model, camera, palette, LightRig.Portrait(rimColor));
        bool grounded = kind is MapEmblemKind.Forge or MapEmblemKind.Market or MapEmblemKind.Shrine or MapEmblemKind.Vault;
        return PortraitComposer.Compose(sprite, look.Backdrop, look.Energy, PortraitBackdropStyle.Vignette, groundShadow: grounded);
    }

    private static ScenePalette PaletteFor(MapEmblemKind kind, FactionLook look)
    {
        ScenePalette basePalette = UnitPaletteFactory.Create(look);
        if (kind != MapEmblemKind.Vault)
        {
            return basePalette;
        }

        // Override treasure slots so the Vault hoard sparkles with silver, icy diamond, crimson ruby, and lustrous pearl.
        var styles = new Dictionary<MaterialSlot, SurfaceStyle>();
        foreach (MaterialSlot slot in Enum.GetValues<MaterialSlot>())
        {
            if (basePalette.TryGet(slot, out SurfaceStyle style))
            {
                styles[slot] = style;
            }
        }

        styles[MaterialSlot.Plate] = SurfaceStyle.Metal(Rgb.FromHex("#dce6f2"));
        styles[MaterialSlot.Crystal] = SurfaceStyle.Metal(Rgb.FromHex("#bfefff"));
        styles[MaterialSlot.Lava] = SurfaceStyle.Metal(Rgb.FromHex("#dc1a3e"));
        styles[MaterialSlot.Bone] = new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#f4f0e4"), RampStyle.Material), 0.92f, 28f, false);
        styles[MaterialSlot.Armor] = SurfaceStyle.Matte(Rgb.FromHex("#5c441e"));
        styles[MaterialSlot.Gunmetal] = SurfaceStyle.Matte(Rgb.FromHex("#444c58"));
        return new ScenePalette(styles, basePalette.Ink);
    }

    private static FrameMargins MarginsFor(MapEmblemKind kind, int size)
    {
        FrameMargins baseMargins = kind switch
        {
            MapEmblemKind.Elite => OctagonMargins,
            MapEmblemKind.Skirmish or MapEmblemKind.Market => DiagonalMargins,
            _ => StandardMargins,
        };
        if (size == NativeSize)
        {
            return baseMargins;
        }

        int scaled = Math.Max(2, (int)MathF.Round(baseMargins.Left * (size / (float)NativeSize)));
        return FrameMargins.Uniform(scaled);
    }
}
