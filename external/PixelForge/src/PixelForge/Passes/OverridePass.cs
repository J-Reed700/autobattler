using PixelForge.Imaging;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Passes;

/// <summary>
/// Deterministically applies non-destructive <see cref="PixelOverrideSet"/> layers at the semantic
/// <see cref="ToneMap"/> stages (pre-outline and post-outline) and final <see cref="PixelCanvas"/> RGBA stage.
/// </summary>
public static class OverridePass
{
    /// <summary>Applies all visible semantic override layers matching <paramref name="stage"/> to <paramref name="tones"/>.</summary>
    public static void ApplySemantic(
        ToneMap tones,
        ScenePalette palette,
        PixelOverrideSet? overrides,
        OverrideStage stage,
        (int Dx, int Dy) anchorOffset = default)
    {
        ArgumentNullException.ThrowIfNull(tones);
        ArgumentNullException.ThrowIfNull(palette);
        if (overrides is null || overrides.SemanticLayers.IsDefaultOrEmpty)
        {
            return;
        }

        foreach (SemanticOverrideLayer layer in overrides.SemanticLayers)
        {
            if (!layer.Visible || layer.Stage != stage || layer.Ops.IsDefaultOrEmpty)
            {
                continue;
            }

            foreach (SemanticOverrideOp op in layer.Ops)
            {
                ApplySemanticOp(tones, palette, op, anchorOffset);
            }
        }
    }

    /// <summary>Composites all visible RGBA override layers in order onto <paramref name="sprite"/>.</summary>
    public static void ApplyRgba(
        PixelCanvas sprite,
        PixelOverrideSet? overrides,
        (int Dx, int Dy) anchorOffset = default)
    {
        ArgumentNullException.ThrowIfNull(sprite);
        if (overrides is null || overrides.RgbaLayers.IsDefaultOrEmpty)
        {
            return;
        }

        foreach (RgbaOverrideLayer layer in overrides.RgbaLayers)
        {
            ApplyRgbaLayer(sprite, layer, anchorOffset);
        }
    }

    private static void ApplyRgbaLayer(PixelCanvas sprite, RgbaOverrideLayer layer, (int Dx, int Dy) anchorOffset)
    {
        if (!layer.Visible || layer.Pixels.IsDefaultOrEmpty)
        {
            return;
        }

        if (!float.IsFinite(layer.Opacity) || layer.Opacity is < 0f or > 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(layer), layer.Opacity, $"Override layer '{layer.Id}' opacity must be in [0, 1].");
        }

        if (layer.Opacity == 0f)
        {
            return;
        }

        foreach (RgbaOverridePixel pixel in layer.Pixels)
        {
            int x = pixel.X + anchorOffset.Dx;
            int y = pixel.Y + anchorOffset.Dy;
            byte effectiveAlpha = ToByte((pixel.Color.A / 255f) * layer.Opacity);
            if (effectiveAlpha > 0 && sprite.Contains(x, y))
            {
                sprite[x, y] = Composite(pixel.Color with { A = effectiveAlpha }, sprite[x, y], layer.BlendMode);
            }
        }
    }

    private static void ApplySemanticOp(
        ToneMap tones,
        ScenePalette palette,
        SemanticOverrideOp op,
        (int Dx, int Dy) anchorOffset)
    {
        int x = op.X + anchorOffset.Dx;
        int y = op.Y + anchorOffset.Dy;
        if (!tones.Contains(x, y))
        {
            return;
        }

        switch (op.Op)
        {
            case SemanticOpKind.Erase: tones[x, y] = ToneTexel.Empty; break;
            case SemanticOpKind.Set: ApplySetOp(tones, palette, op, x, y); break;
            case SemanticOpKind.Delta: ApplyDeltaOp(tones, palette, op, x, y); break;
            default: throw new ArgumentOutOfRangeException(nameof(op), op.Op, "Unsupported semantic override operation.");
        }
    }

    private static void ApplySetOp(ToneMap tones, ScenePalette palette, SemanticOverrideOp op, int x, int y)
    {
        if (op.Kind == ToneKind.Empty || op.Material == MaterialSlot.None)
        {
            tones[x, y] = ToneTexel.Empty;
            return;
        }

        if (palette.TryGet(op.Material, out SurfaceStyle? style))
        {
            tones[x, y] = new ToneTexel(op.Kind, op.Material, Math.Clamp(op.Tone, 0, style.Ramp.Count - 1));
        }
    }

    private static void ApplyDeltaOp(ToneMap tones, ScenePalette palette, SemanticOverrideOp op, int x, int y)
    {
        ToneTexel current = tones[x, y];
        if (current.Kind != ToneKind.Empty
            && current.Material != MaterialSlot.None
            && palette.TryGet(current.Material, out SurfaceStyle? currentStyle))
        {
            tones[x, y] = current with { Tone = Math.Clamp(current.Tone + op.ToneDelta, 0, currentStyle.Ramp.Count - 1) };
        }
    }

    private static Rgba32 Composite(Rgba32 src, Rgba32 dst, RgbaBlendMode mode)
    {
        if (mode == RgbaBlendMode.Normal && src.IsOpaque)
        {
            return src;
        }

        float sa = src.A / 255f;
        float da = dst.A / 255f;
        float outA = sa + (da * (1f - sa));
        if (outA <= 0f)
        {
            return Rgba32.Transparent;
        }

        float sr = src.R / 255f;
        float sg = src.G / 255f;
        float sb = src.B / 255f;
        float dr = dst.R / 255f;
        float dg = dst.G / 255f;
        float db = dst.B / 255f;

        (float br, float bg, float bb) = mode switch
        {
            RgbaBlendMode.Normal => (sr, sg, sb),
            RgbaBlendMode.Multiply => (sr * dr, sg * dg, sb * db),
            RgbaBlendMode.Add => (MathF.Min(1f, sr + dr), MathF.Min(1f, sg + dg), MathF.Min(1f, sb + db)),
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unsupported RGBA blend mode."),
        };

        float invOut = 1f / outA;
        float outR = ((sa * (1f - da) * sr) + (da * (1f - sa) * dr) + (sa * da * br)) * invOut;
        float outG = ((sa * (1f - da) * sg) + (da * (1f - sa) * dg) + (sa * da * bg)) * invOut;
        float outB = ((sa * (1f - da) * sb) + (da * (1f - sa) * db) + (sa * da * bb)) * invOut;

        return new Rgba32(ToByte(outR), ToByte(outG), ToByte(outB), ToByte(outA));
    }

    private static byte ToByte(float unit) =>
        (byte)Math.Clamp((int)MathF.Round(unit * 255f), 0, 255);
}
