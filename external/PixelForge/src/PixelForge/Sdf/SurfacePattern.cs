using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// A procedural surface pattern evaluated in a part's local space so large plates, robes and carapaces
/// carry readable seams, rivets, scales, stripes or glowing runes without adding dozens of micro-shapes.
/// </summary>
public sealed record SurfacePattern(
    PatternKind Kind,
    float Scale = 1f,
    MaterialSlot Secondary = MaterialSlot.None,
    float BandMin = 0f,
    float BandMax = 0f)
{
    public static SurfacePattern None { get; } = new(PatternKind.None);

    public static SurfacePattern PanelLines(float scale = 1f) => new(PatternKind.PanelLines, scale);

    public static SurfacePattern Rivets(float scale = 1f) => new(PatternKind.Rivets, scale);

    public static SurfacePattern Scales(float scale = 1f) => new(PatternKind.Scales, scale);

    public static SurfacePattern Stripes(float scale = 1f, MaterialSlot secondary = MaterialSlot.None) =>
        new(PatternKind.Stripes, scale, secondary);

    public static SurfacePattern TrimBand(float minY, float maxY, MaterialSlot secondary = MaterialSlot.Trim) =>
        new(PatternKind.TrimBand, 1f, secondary, minY, maxY);

    public static SurfacePattern RuneGlow(float scale = 1f, MaterialSlot glow = MaterialSlot.Energy) =>
        new(PatternKind.RuneGlow, scale, glow);

    /// <summary>Returns the overridden material slot and signed ramp-step bias at <paramref name="localPos"/>.</summary>
    public (MaterialSlot Material, int ToneBias) Evaluate(Vector3 localPos, MaterialSlot baseMaterial) => Kind switch
    {
        PatternKind.PanelLines => EvaluatePanelLines(localPos, baseMaterial),
        PatternKind.Rivets => EvaluateRivets(localPos, baseMaterial),
        PatternKind.Scales => EvaluateScales(localPos, baseMaterial),
        PatternKind.Stripes => EvaluateStripes(localPos, baseMaterial),
        PatternKind.TrimBand => EvaluateTrimBand(localPos, baseMaterial),
        PatternKind.RuneGlow => EvaluateRuneGlow(localPos, baseMaterial),
        PatternKind.None => (baseMaterial, 0),
        _ => throw new InvalidOperationException($"Unsupported pattern kind '{Kind}'."),
    };

    private (MaterialSlot, int) EvaluatePanelLines(Vector3 p, MaterialSlot baseMaterial)
    {
        float period = 0.16f / MathF.Max(Scale, 0.1f);
        float gx = WrapDist(p.X, period);
        float gy = WrapDist(p.Y, period);
        bool onSeam = gy < period * 0.12f || gx < period * 0.10f;
        return (baseMaterial, onSeam ? -1 : 0);
    }

    private (MaterialSlot, int) EvaluateRivets(Vector3 p, MaterialSlot baseMaterial)
    {
        float period = 0.11f / MathF.Max(Scale, 0.1f);
        float dx = WrapDist(p.X, period);
        float dy = WrapDist(p.Y, period);
        bool onDot = (dx * dx) + (dy * dy) < period * period * 0.045f;
        return (baseMaterial, onDot ? 1 : 0);
    }

    private (MaterialSlot, int) EvaluateScales(Vector3 p, MaterialSlot baseMaterial)
    {
        float period = 0.12f / MathF.Max(Scale, 0.1f);
        float row = MathF.Floor(p.Y / period);
        float shift = (MathF.Abs(row) % 2f) * period * 0.5f;
        float u = WrapDist(p.X + shift, period) / (period * 0.5f);
        float v = WrapDist(p.Y, period) / (period * 0.5f);
        bool rim = (u + v) > 1.25f;
        return (baseMaterial, rim ? -1 : 0);
    }

    private (MaterialSlot, int) EvaluateStripes(Vector3 p, MaterialSlot baseMaterial)
    {
        float period = 0.14f / MathF.Max(Scale, 0.1f);
        float phase = WrapSigned((p.Y + (p.X * 0.5f)) / period);
        bool band = phase > 0.35f;
        if (band && Secondary != MaterialSlot.None)
        {
            return (Secondary, 0);
        }

        return (baseMaterial, band ? -1 : 0);
    }

    private (MaterialSlot, int) EvaluateTrimBand(Vector3 p, MaterialSlot baseMaterial)
    {
        if (p.Y >= BandMin && p.Y <= BandMax)
        {
            MaterialSlot slot = Secondary != MaterialSlot.None ? Secondary : MaterialSlot.Trim;
            return (slot, 0);
        }

        return (baseMaterial, 0);
    }

    private (MaterialSlot, int) EvaluateRuneGlow(Vector3 p, MaterialSlot baseMaterial)
    {
        float period = 0.22f / MathF.Max(Scale, 0.1f);
        float gy = WrapDist(p.Y, period);
        bool centerSigil = MathF.Abs(p.X) < 0.020f && gy < period * 0.26f;
        if (!centerSigil)
        {
            return (baseMaterial, 0);
        }

        MaterialSlot slot = Secondary != MaterialSlot.None ? Secondary : MaterialSlot.Energy;
        return (slot, 0);
    }

    private static float WrapDist(float coord, float period)
    {
        float frac = (coord / period) - MathF.Floor((coord / period) + 0.5f);
        return MathF.Abs(frac) * period;
    }

    private static float WrapSigned(float coord) => (coord - MathF.Floor(coord)) * 2f - 1f;
}
