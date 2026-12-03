using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace AstralBreach.Art.Units.Profile;

/// <summary>Builds the per-material lighting styles for a faction's units and props.</summary>
public static class UnitPaletteFactory
{
    private static readonly Rgb Ink = Rgb.FromHex("#0c0a14");

    /// <summary>The faction's materials plus one person's skin and hair, for a portrait of a living figure.</summary>
    public static ScenePalette Create(FactionLook look, HumanLook human, float hueShiftDegrees = 0f)
    {
        ArgumentNullException.ThrowIfNull(look);
        ArgumentNullException.ThrowIfNull(human);
        Dictionary<MaterialSlot, SurfaceStyle> styles = FactionStyles(look, hueShiftDegrees);
        styles[MaterialSlot.Skin] = new SurfaceStyle(PaletteRamp.Create(human.Skin, RampStyle.Material), 0.18f, 10f, false);
        styles[MaterialSlot.Hair] = SurfaceStyle.Satin(human.Hair);
        return new ScenePalette(styles, Ink.Lerp(look.Backdrop, 0.3f));
    }

    /// <summary>The faction's materials alone, for props and scenery with no one in them.</summary>
    public static ScenePalette Create(FactionLook look, float hueShiftDegrees = 0f)
    {
        ArgumentNullException.ThrowIfNull(look);
        return new ScenePalette(FactionStyles(look, hueShiftDegrees), Ink.Lerp(look.Backdrop, 0.3f));
    }

    private static Dictionary<MaterialSlot, SurfaceStyle> FactionStyles(FactionLook look, float hueShift)
    {
        Rgb armor = RotateHue(look.Body.Armor, hueShift);
        Rgb plate = RotateHue(look.Body.Plate, hueShift * 0.5f);
        Rgb cloth = RotateHue(look.Body.Cloth, -hueShift * 0.8f);
        return new Dictionary<MaterialSlot, SurfaceStyle>
        {
            [MaterialSlot.Armor] = SurfaceStyle.Satin(armor),
            [MaterialSlot.Plate] = SurfaceStyle.Metal(plate),
            [MaterialSlot.Trim] = SurfaceStyle.Metal(look.Body.Trim),
            [MaterialSlot.Cloth] = SurfaceStyle.Matte(cloth),
            [MaterialSlot.Gunmetal] = SurfaceStyle.Metal(look.Body.Gunmetal),
            [MaterialSlot.Bone] = SurfaceStyle.Matte(look.Body.Organic),
            [MaterialSlot.Hide] = SurfaceStyle.Satin(cloth.Lerp(armor, 0.4f)),
            [MaterialSlot.Energy] = SurfaceStyle.Glow(look.Energy),
            [MaterialSlot.Crystal] = new SurfaceStyle(PaletteRamp.Create(look.Energy.Lerp(plate, 0.25f), RampStyle.Emissive), 1f, 24f, false),
            [MaterialSlot.Plinth] = SurfaceStyle.Matte(look.Backdrop.Lerp(look.Body.Gunmetal, 0.55f)),
            [MaterialSlot.PlinthTrim] = SurfaceStyle.Metal(look.Body.Trim.Lerp(look.Body.Gunmetal, 0.45f)),
            [MaterialSlot.Lava] = SurfaceStyle.Glow(Rgb.FromHex("#ff7a1a")),
            [MaterialSlot.Gold] = SurfaceStyle.Metal(Rgb.FromHex("#e0b040")),
            [MaterialSlot.Stone] = SurfaceStyle.Matte(look.Backdrop.Lerp(plate, 0.5f)),
            [MaterialSlot.Wood] = SurfaceStyle.Matte(Rgb.FromHex("#7a4c2e")),
            [MaterialSlot.Abyss] = new SurfaceStyle(PaletteRamp.Create(Ink, RampStyle.Abyss), 0f, 1f, false),
        };
    }

    private static Rgb RotateHue(Rgb color, float degrees)
    {
        if (MathF.Abs(degrees) < 0.5f)
        {
            return color;
        }

        Oklch lch = Oklch.FromRgb(color);
        return (lch with { H = (lch.H + degrees + 360f) % 360f }).ToRgb();
    }
}
