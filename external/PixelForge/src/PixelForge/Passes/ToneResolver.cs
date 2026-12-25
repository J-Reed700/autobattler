using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Passes;

/// <summary>The last step: palette tones become sRGB pixels. Empty pixels stay transparent.</summary>
public sealed class ToneResolver
{
    private static readonly Rgb White = new(1f, 1f, 1f);

    private readonly ScenePalette _palette;
    private readonly LightRig _light;
    private readonly Oklch _inkLch;
    private readonly Dictionary<MaterialSlot, ResolvedLineColors> _lineCache = [];

    public ToneResolver(ScenePalette palette, LightRig light)
    {
        _palette = palette ?? throw new ArgumentNullException(nameof(palette));
        _light = light ?? throw new ArgumentNullException(nameof(light));
        _inkLch = Oklch.FromRgb(palette.Ink);
    }

    public PixelCanvas Resolve(ToneMap tones)
    {
        ArgumentNullException.ThrowIfNull(tones);
        var canvas = new PixelCanvas(tones.Width, tones.Height);
        for (int y = 0; y < tones.Height; y++)
        {
            for (int x = 0; x < tones.Width; x++)
            {
                ToneTexel texel = tones[x, y];
                canvas[x, y] = texel.Kind == ToneKind.Empty ? Rgba32.Transparent : ColorOf(texel).ToRgba32();
            }
        }

        return canvas;
    }

    public Rgb ColorOf(ToneTexel texel)
    {
        PaletteRamp ramp = _palette[texel.Material].Ramp;
        return texel.Kind switch
        {
            ToneKind.Glint => ramp.Brightest.Lerp(White, 0.55f),
            ToneKind.Rim => ramp[ramp.Count - 2].Lerp(_light.RimColor, 0.5f),
            ToneKind.InnerLine => GetLineColors(texel.Material, ramp).InnerFor(texel.Tone),
            ToneKind.Outline => GetLineColors(texel.Material, ramp).OutlineFor(texel.Tone),
            ToneKind.Surface or ToneKind.Glow => ramp[texel.Tone],
            ToneKind.Empty => throw new InvalidOperationException("Cannot resolve color for an empty texel."),
            _ => throw new ArgumentOutOfRangeException(nameof(texel), texel.Kind, "Unsupported tone kind."),
        };
    }

    private ResolvedLineColors GetLineColors(MaterialSlot material, PaletteRamp ramp)
    {
        if (_lineCache.TryGetValue(material, out ResolvedLineColors cached))
        {
            return cached;
        }

        int last = ramp.Count - 1;
        var resolved = new ResolvedLineColors(
            Outline0: DarkenOklch(ramp[0], 0.58f, 0.25f, 0.85f),
            Outline1: DarkenOklch(ramp[Math.Min(1, last)], 0.36f, 0.18f, 0.90f),
            Outline2: DarkenOklch(ramp[Math.Min(2, last)], 0.22f, 0.12f, 0.92f),
            Inner0: DarkenOklch(ramp.Darkest, 0.42f, 0.20f, 0.85f),
            Inner1: DarkenOklch(ramp[Math.Min(1, last)], 0.26f, 0.14f, 0.90f));
        _lineCache[material] = resolved;
        return resolved;
    }

    private Rgb DarkenOklch(Rgb baseColor, float lPull, float huePull, float chromaKeep)
    {
        Oklch lch = Oklch.FromRgb(baseColor);
        float lightness = float.Lerp(lch.L, _inkLch.L, lPull);
        float deltaHue = Oklch.ShortestHueDelta(lch.H, _inkLch.H);
        float hue = (lch.H + (deltaHue * huePull) + 360f) % 360f;
        float chroma = lch.C * chromaKeep;
        return new Oklch(lightness, chroma, hue).ToRgb();
    }

    private readonly record struct ResolvedLineColors(Rgb Outline0, Rgb Outline1, Rgb Outline2, Rgb Inner0, Rgb Inner1)
    {
        public Rgb OutlineFor(int tone) => tone switch
        {
            <= 0 => Outline0,
            1 => Outline1,
            _ => Outline2,
        };

        public Rgb InnerFor(int tone) => tone <= 0 ? Inner0 : Inner1;
    }
}
