using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Tests;

/// <summary>A palette that styles every material slot, so any model renders without a game's palette.</summary>
internal static class TestPalette
{
    public static ScenePalette Create()
    {
        var styles = new Dictionary<MaterialSlot, SurfaceStyle>();
        foreach (MaterialSlot slot in Enum.GetValues<MaterialSlot>())
        {
            styles[slot] = slot switch
            {
                MaterialSlot.Energy or MaterialSlot.Lava => SurfaceStyle.Glow(Rgb.FromHex("#5ff2ff")),
                MaterialSlot.Abyss => new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#0c0a14"), RampStyle.Abyss), 0f, 1f, false),
                _ => SurfaceStyle.Satin(Rgb.FromHex("#7a8aa0")),
            };
        }

        return new ScenePalette(styles, Rgb.FromHex("#0c0a14"));
    }
}
