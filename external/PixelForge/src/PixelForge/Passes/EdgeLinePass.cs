using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Shading;

namespace PixelForge.Passes;

/// <summary>
/// Interior linework from the G-buffer. Where a neighbour stands clear of this pixel's surface plane, the farther
/// pixel becomes a dark seam line (an arm in front of a torso, a pauldron over a chest). Measuring off the tangent
/// plane rather than raw depth keeps big floors that recede at grazing angles from turning into solid line.
/// Where the surface folds outward the nearer pixel gains one highlight step, and where it folds inward the
/// darker side gains a crease line.
/// </summary>
public sealed class EdgeLinePass(float depthJump, float creaseCosine)
{
    public static EdgeLinePass Standard(float pixelWorldSize) => new(depthJump: pixelWorldSize * 3.2f, creaseCosine: 0.22f);

    public void Apply(GBuffer buffer, ToneMap tones) => Apply(buffer, tones, palette: null);

    public void Apply(GBuffer buffer, ToneMap tones, ScenePalette? palette)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentNullException.ThrowIfNull(tones);
        ToneMap source = tones.Clone();
        for (int y = 0; y < buffer.Height; y++)
        {
            for (int x = 0; x < buffer.Width; x++)
            {
                if (source[x, y].Kind == ToneKind.Surface && buffer[x, y].Hit)
                {
                    tones[x, y] = Evaluate(buffer, source, palette, x, y);
                }
            }
        }
    }

    private ToneTexel Evaluate(GBuffer buffer, ToneMap source, ScenePalette? palette, int x, int y)
    {
        ToneTexel tone = source[x, y];
        if (palette is not null && palette[tone.Material].Emissive)
        {
            return tone;
        }

        GBufferTexel self = buffer[x, y];
        bool convex = false;
        foreach ((int dx, int dy) in Neighbours.Four)
        {
            GBufferTexel other = buffer.At(x + dx, y + dy);
            if (!other.Hit)
            {
                continue;
            }

            if (IsSeam(self, other) || IsConcaveCrease(self, other, tone.Tone, source.At(x + dx, y + dy).Tone, ref convex))
            {
                return tone with { Kind = ToneKind.InnerLine, Tone = 0 };
            }
        }

        if (!convex)
        {
            return tone;
        }

        int maxTone = palette is not null ? palette[tone.Material].Ramp.Count - 1 : int.MaxValue;
        return tone with { Tone = Math.Min(tone.Tone + 1, maxTone) };
    }

    private bool IsConcaveCrease(GBufferTexel self, GBufferTexel other, int selfTone, int otherTone, ref bool convex)
    {
        float standoff = Vector3.Dot(other.Position - self.Position, self.Normal);
        if (Vector3.Dot(self.Normal, other.Normal) >= creaseCosine || MathF.Abs(standoff) > depthJump)
        {
            return false;
        }

        // Symmetric in both normals, so the sign can't flip on pixels sitting exactly on the edge.
        bool foldsAway = Vector3.Dot(self.Normal - other.Normal, other.Position - self.Position) < 0f;
        convex |= foldsAway;
        return !foldsAway && selfTone <= otherTone;
    }

    private bool IsSeam(GBufferTexel self, GBufferTexel other)
    {
        float standoff = Vector3.Dot(other.Position - self.Position, self.Normal);
        if (self.Depth > other.Depth && standoff > depthJump)
        {
            return true;
        }

        return self.GroupId != 0
            && other.GroupId != 0
            && self.GroupId != other.GroupId
            && self.Depth > other.Depth + (depthJump * 0.12f);
    }
}
