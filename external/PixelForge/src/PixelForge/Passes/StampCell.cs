namespace PixelForge.Passes;

/// <summary>Pixel role inside a <see cref="PixelStamp"/>, mapped onto the active <see cref="PixelForge.Shading.ScenePalette"/>.</summary>
public enum StampCell
{
    Transparent = 0,
    Ink,
    Highlight,
    Accent,
    Emissive,
    Shadow,
    Midtone,
}
