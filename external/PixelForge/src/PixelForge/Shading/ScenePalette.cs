using System.Collections.Frozen;
using PixelForge.Palette;
using PixelForge.Sdf;

namespace PixelForge.Shading;

/// <summary>Every material a scene uses, plus the ink that outlines are pulled toward.</summary>
public sealed class ScenePalette
{
    private readonly FrozenDictionary<MaterialSlot, SurfaceStyle> _styles;

    public ScenePalette(IReadOnlyDictionary<MaterialSlot, SurfaceStyle> styles, Rgb ink)
    {
        ArgumentNullException.ThrowIfNull(styles);
        _styles = styles.ToFrozenDictionary();
        Ink = ink;
    }

    public Rgb Ink { get; }

    public SurfaceStyle this[MaterialSlot slot] =>
        _styles.TryGetValue(slot, out SurfaceStyle? style)
            ? style
            : throw new KeyNotFoundException($"The scene palette has no style for material '{slot}'.");

    public bool TryGet(MaterialSlot slot, out SurfaceStyle style) =>
        _styles.TryGetValue(slot, out style!);

    /// <summary>Returns a new palette with the supplied material styles replacing any existing entries.</summary>
    public ScenePalette With(IReadOnlyDictionary<MaterialSlot, SurfaceStyle> overrides)
    {
        ArgumentNullException.ThrowIfNull(overrides);
        var merged = new Dictionary<MaterialSlot, SurfaceStyle>(_styles);
        foreach ((MaterialSlot slot, SurfaceStyle style) in overrides)
        {
            merged[slot] = style;
        }

        return new ScenePalette(merged, Ink);
    }
}
