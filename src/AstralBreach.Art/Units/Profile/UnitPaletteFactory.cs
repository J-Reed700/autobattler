using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace AstralBreach.Art.Units.Profile;

/// <summary>Builds the per-material lighting styles for a faction's units and props.</summary>
public static class UnitPaletteFactory
{
    private static readonly Rgb Ink = Rgb.FromHex("#0c0a14");

    /// <summary>The faction's materials plus one person's skin and hair, for a portrait of a living figure.</summary>
    public static ScenePalette Create(FactionLook look, HumanLook human)
    {
        ArgumentNullException.ThrowIfNull(look);
        ArgumentNullException.ThrowIfNull(human);
        Dictionary<MaterialSlot, SurfaceStyle> styles = FactionStyles(look);
        styles[MaterialSlot.Skin] = new SurfaceStyle(PaletteRamp.Create(human.Skin, RampStyle.Material), 0.18f, 10f, false);
        styles[MaterialSlot.Hair] = SurfaceStyle.Satin(human.Hair);
        return new ScenePalette(styles, Ink.Lerp(look.Backdrop, 0.3f));
    }

    /// <summary>The faction's materials alone, for props and scenery with no one in them.</summary>
    public static ScenePalette Create(FactionLook look)
    {
        ArgumentNullException.ThrowIfNull(look);
        return new ScenePalette(FactionStyles(look), Ink.Lerp(look.Backdrop, 0.3f));
    }

    private static Dictionary<MaterialSlot, SurfaceStyle> FactionStyles(FactionLook look)
    {
        return new Dictionary<MaterialSlot, SurfaceStyle>
        {
            [MaterialSlot.Armor] = SurfaceStyle.Satin(look.Body.Armor),
            [MaterialSlot.Plate] = SurfaceStyle.Metal(look.Body.Plate),
            [MaterialSlot.Trim] = SurfaceStyle.Metal(look.Body.Trim),
            [MaterialSlot.Cloth] = SurfaceStyle.Matte(look.Body.Cloth),
            [MaterialSlot.Gunmetal] = SurfaceStyle.Metal(look.Body.Gunmetal),
            [MaterialSlot.Bone] = SurfaceStyle.Matte(look.Body.Organic),
            [MaterialSlot.Hide] = SurfaceStyle.Satin(look.Body.Cloth.Lerp(look.Body.Armor, 0.4f)),
            [MaterialSlot.Energy] = SurfaceStyle.Glow(look.Energy),
            [MaterialSlot.Crystal] = new SurfaceStyle(PaletteRamp.Create(look.Energy.Lerp(look.Body.Plate, 0.25f), RampStyle.Emissive), 1f, 24f, false),
            [MaterialSlot.Plinth] = SurfaceStyle.Matte(look.Backdrop.Lerp(look.Body.Gunmetal, 0.55f)),
            [MaterialSlot.PlinthTrim] = SurfaceStyle.Metal(look.Body.Trim.Lerp(look.Body.Gunmetal, 0.45f)),
            [MaterialSlot.Lava] = SurfaceStyle.Glow(Rgb.FromHex("#ff7a1a")),
            [MaterialSlot.Gold] = SurfaceStyle.Metal(Rgb.FromHex("#e0b040")),
            [MaterialSlot.Stone] = SurfaceStyle.Matte(look.Backdrop.Lerp(look.Body.Plate, 0.5f)),
            [MaterialSlot.Wood] = SurfaceStyle.Matte(Rgb.FromHex("#7a4c2e")),
            [MaterialSlot.Abyss] = new SurfaceStyle(PaletteRamp.Create(Ink, RampStyle.Abyss), 0f, 1f, false),
        };
    }
}
