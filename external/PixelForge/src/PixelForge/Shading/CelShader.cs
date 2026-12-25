using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Sdf;

namespace PixelForge.Shading;

/// <summary>
/// Turns lighting into discrete ramp indices the way a pixel artist shades a figure: crevices sit in the darkest
/// tone, diffuse light steps through four bands, emissive surfaces hold four internal bands, high-specular metals form
/// coherent cluster glints (never 1px speckles), and optional internal depth-jump edges catch foreground rim lines.
/// </summary>
public sealed class CelShader
{
    private const float CreviceOcclusion = 0.45f;
    private const float ShadowEdge = 0.4f;
    private const float HighlightEdge = 0.8f;
    private const int DiffuseBands = 4;
    private const float RimFacing = 0.35f;

    /// <summary>How far the rim light's screen direction must lean along an axis before that axis's neighbour counts.</summary>
    private const float RimAxisLean = 0.5f;

    private readonly ScenePalette _palette;
    private readonly LightRig _light;
    private readonly Vector3 _toViewer;
    private readonly Vector3 _halfVector;
    private readonly (int X, int Y) _rimStep;
    private readonly float _internalRimDepthJump;

    public CelShader(ScenePalette palette, LightRig light, Vector3 viewForward)
        : this(palette, light, viewForward, 0f)
    {
    }

    public CelShader(ScenePalette palette, LightRig light, Vector3 viewForward, float internalRimDepthJump)
    {
        _palette = palette ?? throw new ArgumentNullException(nameof(palette));
        _light = light ?? throw new ArgumentNullException(nameof(light));
        _toViewer = -Vector3.Normalize(viewForward);
        Vector3 half = _light.ToKey + _toViewer;
        _halfVector = half.LengthSquared() > 1e-8f ? Vector3.Normalize(half) : _toViewer;
        _rimStep = ScreenStepToward(light.ToRim, Vector3.Normalize(viewForward));
        _internalRimDepthJump = internalRimDepthJump;
    }

    public ToneMap Shade(GBuffer buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        var tones = new ToneMap(buffer.Width, buffer.Height);
        for (int y = 0; y < buffer.Height; y++)
        {
            for (int x = 0; x < buffer.Width; x++)
            {
                GBufferTexel texel = buffer[x, y];
                tones[x, y] = texel.Hit ? ShadeTexel(texel, OnRimEdge(buffer, x, y, texel)) : ToneTexel.Empty;
            }
        }

        FilterIsolatedGlints(tones);
        SmoothIsolatedEmissiveTones(tones);
        return tones;
    }

    private ToneTexel ShadeTexel(GBufferTexel texel, bool onRimEdge)
    {
        SurfaceStyle style = _palette[texel.Material];
        int steps = style.Ramp.Count;
        if (style.Emissive)
        {
            return ShadeEmissive(texel.Material, texel.Normal, steps);
        }

        if (onRimEdge && Vector3.Dot(texel.Normal, _light.ToRim) > RimFacing)
        {
            return new ToneTexel(ToneKind.Rim, texel.Material, steps - 1);
        }

        if (style.Specular >= 0.85f && texel.Shadow > 0.5f && texel.Occlusion >= 0.6f)
        {
            float spec = MathF.Pow(MathF.Max(0f, Vector3.Dot(texel.Normal, _halfVector)), 8f);
            if (spec > 0.78f)
            {
                return new ToneTexel(ToneKind.Glint, texel.Material, steps - 1);
            }
        }

        int band = DiffuseBand(texel);
        int tone = 1 + (int)MathF.Round(band * (steps - 3) / (float)(DiffuseBands - 1)) + texel.ToneBias;
        return new ToneTexel(ToneKind.Surface, texel.Material, Math.Clamp(tone, 1, Math.Max(1, steps - 2)));
    }

    private ToneTexel ShadeEmissive(Sdf.MaterialSlot material, Vector3 normal, int steps)
    {
        float facing = Math.Clamp(Vector3.Dot(normal, _toViewer), 0f, 1f);
        int offset = facing > 0.85f ? 1 : facing > 0.38f ? 2 : 3;
        return new ToneTexel(ToneKind.Surface, material, Math.Max(0, steps - offset));
    }

    private void SmoothIsolatedEmissiveTones(ToneMap tones)
    {
        ToneMap source = tones.Clone();
        for (int y = 0; y < tones.Height; y++)
        {
            for (int x = 0; x < tones.Width; x++)
            {
                ToneTexel self = source[x, y];
                if (self.Kind != ToneKind.Surface || !_palette[self.Material].Emissive)
                {
                    continue;
                }

                if (HasMatchingEmissiveNeighbour(source, x, y, self))
                {
                    continue;
                }

                if (BestEmissiveNeighbourTone(source, x, y, self) is int replacementTone)
                {
                    tones[x, y] = self with { Tone = replacementTone };
                }
            }
        }
    }

    private static bool HasMatchingEmissiveNeighbour(ToneMap source, int x, int y, ToneTexel self)
    {
        foreach ((int dx, int dy) in Neighbours.Eight)
        {
            if (source.At(x + dx, y + dy) == self)
            {
                return true;
            }
        }

        return false;
    }

    private static int? BestEmissiveNeighbourTone(ToneMap source, int x, int y, ToneTexel self)
    {
        Span<int> candidates = stackalloc int[8];
        int count = CollectEmissiveTones(source, x, y, self.Material, candidates);
        return count == 0 ? null : PickClosestModalTone(candidates[..count], self.Tone);
    }

    private static int CollectEmissiveTones(ToneMap source, int x, int y, MaterialSlot material, Span<int> candidates)
    {
        int count = 0;
        foreach ((int dx, int dy) in Neighbours.Eight)
        {
            ToneTexel n = source.At(x + dx, y + dy);
            if (n.Kind == ToneKind.Surface && n.Material == material)
            {
                candidates[count++] = n.Tone;
            }
        }

        return count;
    }

    private static int PickClosestModalTone(ReadOnlySpan<int> candidates, int selfTone)
    {
        int bestTone = candidates[0];
        int bestFreq = 0;
        int bestDist = int.MaxValue;
        for (int i = 0; i < candidates.Length; i++)
        {
            int tone = candidates[i];
            int freq = CountFrequency(candidates, tone);
            int dist = Math.Abs(tone - selfTone);
            if (freq > bestFreq || (freq == bestFreq && dist < bestDist))
            {
                bestFreq = freq;
                bestDist = dist;
                bestTone = tone;
            }
        }

        return bestTone;
    }

    private static int CountFrequency(ReadOnlySpan<int> items, int value)
    {
        int count = 0;
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == value)
            {
                count++;
            }
        }

        return count;
    }

    private void FilterIsolatedGlints(ToneMap tones)
    {
        ToneMap source = tones.Clone();
        for (int y = 0; y < tones.Height; y++)
        {
            for (int x = 0; x < tones.Width; x++)
            {
                ToneTexel self = source[x, y];
                if (self.Kind != ToneKind.Glint || HasMatchingGlintNeighbour(source, x, y, self.Material))
                {
                    continue;
                }

                int fallback = Math.Max(1, _palette[self.Material].Ramp.Count - 2);
                tones[x, y] = new ToneTexel(ToneKind.Surface, self.Material, fallback);
            }
        }
    }

    private static bool HasMatchingGlintNeighbour(ToneMap source, int x, int y, Sdf.MaterialSlot material)
    {
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                ToneTexel n = source.At(x + dx, y + dy);
                if (n.Kind == ToneKind.Glint && n.Material == material)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>0 for a crevice, 1 for the shadow side, 2 for the lit side, 3 for a face turned square to the key.</summary>
    private int DiffuseBand(GBufferTexel texel)
    {
        if (texel.Occlusion < CreviceOcclusion)
        {
            return 0;
        }

        float light = Brightness(texel);
        return light < ShadowEdge ? 1 : light < HighlightEdge ? 2 : 3;
    }

    private float Brightness(GBufferTexel texel)
    {
        float key = MathF.Max(Vector3.Dot(texel.Normal, _light.ToKey), 0f) * float.Lerp(0.25f, 1f, texel.Shadow);
        float sky = 0.5f + (0.5f * texel.Normal.Y);
        float lit = (key * (1f - _light.AmbientFill)) + (sky * _light.AmbientFill);
        return Math.Clamp(lit * float.Lerp(0.45f, 1f, texel.Occlusion), 0f, 1f);
    }

    /// <summary>Whether the pixel borders empty space or a deeper background surface on the rim light's side.</summary>
    private bool OnRimEdge(GBuffer buffer, int x, int y, GBufferTexel self)
    {
        (int sx, int sy) = _rimStep;
        if (sx != 0 && IsRimOpen(self, buffer.At(x + sx, y)))
        {
            return true;
        }

        if (sy != 0 && IsRimOpen(self, buffer.At(x, y + sy)))
        {
            return true;
        }

        return (sx != 0 || sy != 0) && IsRimOpen(self, buffer.At(x + sx, y + sy));
    }

    private bool IsRimOpen(GBufferTexel self, GBufferTexel other) =>
        !other.Hit || (_internalRimDepthJump > 0f && (other.Depth - self.Depth) > _internalRimDepthJump);

    /// <summary>The one-pixel screen step toward a light, from the camera's right and up axes (pixel rows run down).</summary>
    private static (int X, int Y) ScreenStepToward(Vector3 toLight, Vector3 forward)
    {
        Vector3 right = Vector3.Normalize(Vector3.Cross(forward, Vector3.UnitY));
        Vector3 up = Vector3.Cross(right, forward);
        var onScreen = new Vector2(Vector3.Dot(toLight, right), Vector3.Dot(toLight, up));
        if (onScreen.LengthSquared() < 1e-8f)
        {
            return (0, 0);
        }

        onScreen = Vector2.Normalize(onScreen);
        int sx = MathF.Abs(onScreen.X) >= RimAxisLean ? Math.Sign(onScreen.X) : 0;
        int sy = MathF.Abs(onScreen.Y) >= RimAxisLean ? -Math.Sign(onScreen.Y) : 0;
        return (sx, sy);
    }
}
