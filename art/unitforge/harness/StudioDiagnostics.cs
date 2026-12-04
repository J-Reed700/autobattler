using System.Collections.Immutable;
using System.Globalization;
using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace UnitForge.Harness;

/// <summary>Populated OKLCH ramp summary for one <see cref="MaterialSlot"/>.</summary>
public sealed record StudioPaletteRamp(string Material, int MaterialIndex, bool Emissive, float Specular, string[] Colors);

/// <summary>Audited face-stamp bounding box and dropped ink pixel coordinates.</summary>
public sealed record StudioFaceBox(int X, int Y, int W, int H, int Landed, int Inks, int[][] Dropped);

/// <summary>Encodes compiled PixelForge buffers into Studio RGBA8 and metadata arrays without reflection.</summary>
internal static class StudioDiagnostics
{
    private static readonly ImmutableArray<(byte R, byte G, byte B)> GroupColors =
    [
        (120, 128, 140), (235, 92, 92), (92, 200, 130), (92, 160, 240),
        (240, 195, 78), (196, 110, 235), (84, 215, 215), (245, 140, 72),
        (165, 224, 88), (236, 118, 185), (140, 135, 245), (220, 220, 175),
    ];

    public static byte[] BuildCutout(byte[] spriteRgba)
    {
        byte[] cutout = (byte[])spriteRgba.Clone();
        for (int i = 0; i < cutout.Length; i += 4)
        {
            if (cutout[i + 3] == 0)
            {
                cutout[i] = 255;
                cutout[i + 1] = 0;
                cutout[i + 2] = 255;
                cutout[i + 3] = 255;
            }
        }

        return cutout;
    }

    public static (byte[] ToneRgba, byte[] ToneGrid) EncodeToneMap(ToneMap toneMap)
    {
        int w = toneMap.Width;
        int h = toneMap.Height;
        byte[] rgba = new byte[w * h * 4];
        byte[] grid = new byte[w * h * 3];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                ToneTexel texel = toneMap[x, y];
                int idx = (y * w) + x;
                int kind = (int)texel.Kind;
                grid[idx * 3] = (byte)Math.Clamp(kind, 0, 255);
                grid[(idx * 3) + 1] = (byte)Math.Clamp((int)texel.Material, 0, 255);
                grid[(idx * 3) + 2] = (byte)Math.Clamp(texel.Tone, 0, 255);

                int o = idx * 4;
                (byte r, byte g, byte b, byte a) = kind switch
                {
                    0 => ((byte)16, (byte)18, (byte)24, (byte)255),
                    2 => ((byte)255, (byte)255, (byte)255, (byte)255),
                    3 => ((byte)255, (byte)214, (byte)70, (byte)255),
                    4 => ((byte)230, (byte)75, (byte)110, (byte)255),
                    5 => ((byte)95, (byte)155, (byte)255, (byte)255),
                    6 => ((byte)80, (byte)240, (byte)240, (byte)255),
                    _ => SurfaceToneColor(texel.Tone),
                };
                rgba[o] = r;
                rgba[o + 1] = g;
                rgba[o + 2] = b;
                rgba[o + 3] = a;
            }
        }

        return (rgba, grid);
    }

    public static (byte[] Material, byte[] Group, byte[] Normal, byte[] Depth, byte[] Occlusion, byte[] Shadow) EncodeGBuffer(GBuffer gBuffer)
    {
        int w = gBuffer.Width;
        int h = gBuffer.Height;
        int n = w * h * 4;
        byte[] material = new byte[n];
        byte[] group = new byte[n];
        byte[] normal = new byte[n];
        byte[] depth = new byte[n];
        byte[] occlusion = new byte[n];
        byte[] shadow = new byte[n];

        (float minD, float maxD) = MeasureDepthRange(gBuffer, w, h);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int o = ((y * w) + x) * 4;
                GBufferTexel texel = gBuffer[x, y];
                if (!texel.Hit)
                {
                    SetRgb(material, o, 20, 22, 30);
                    SetRgb(group, o, 20, 22, 30);
                    SetRgb(normal, o, 16, 18, 24);
                    SetRgb(depth, o, 12, 14, 20);
                    SetRgb(occlusion, o, 16, 18, 24);
                    SetRgb(shadow, o, 16, 18, 24);
                    continue;
                }

                (byte mr, byte mg, byte mb) = GroupColors[Math.Abs((int)texel.Material) % GroupColors.Length];
                SetRgb(material, o, mr, mg, mb);

                (byte gr, byte gg, byte gb) = GroupColors[Math.Abs(texel.GroupId) % GroupColors.Length];
                SetRgb(group, o, gr, gg, gb);

                Vector3 nrm = texel.Normal;
                SetRgb(normal, o, ToUnitByte((nrm.X * 0.5f) + 0.5f), ToUnitByte((nrm.Y * 0.5f) + 0.5f), ToUnitByte((nrm.Z * 0.5f) + 0.5f));

                float normD = maxD > minD ? 1f - ((texel.Depth - minD) / (maxD - minD)) : 1f;
                byte dv = (byte)Math.Clamp((int)MathF.Round(40f + (normD * 210f)), 40, 250);
                SetRgb(depth, o, dv, dv, dv);

                byte occV = ToUnitByte(0.1f + (0.9f * Math.Clamp(texel.Occlusion, 0f, 1f)));
                SetRgb(occlusion, o, occV, occV, occV);

                byte shdV = ToUnitByte(0.1f + (0.9f * Math.Clamp(texel.Shadow, 0f, 1f)));
                SetRgb(shadow, o, shdV, shdV, shdV);
            }
        }

        return (material, group, normal, depth, occlusion, shadow);
    }

    public static StudioPaletteRamp[] ExtractPalette(ScenePalette palette)
    {
        List<StudioPaletteRamp> ramps = [];
        foreach (MaterialSlot slot in Enum.GetValues<MaterialSlot>())
        {
            if (slot == MaterialSlot.None || !palette.TryGet(slot, out SurfaceStyle style))
            {
                continue;
            }

            string[] colors = new string[style.Ramp.Steps.Length];
            for (int i = 0; i < style.Ramp.Steps.Length; i++)
            {
                Rgba32 c = style.Ramp.Steps[i].ToRgba32();
                colors[i] = string.Create(CultureInfo.InvariantCulture, $"#{c.R:x2}{c.G:x2}{c.B:x2}");
            }

            ramps.Add(new StudioPaletteRamp(slot.ToString(), (int)slot, style.Emissive, style.Specular, colors));
        }

        return [.. ramps];
    }

    public static StudioFaceBox[] BuildFaceBoxes(FaceLanding[] faces)
    {
        StudioFaceBox[] boxes = new StudioFaceBox[faces.Length];
        for (int i = 0; i < faces.Length; i++)
        {
            FaceLanding f = faces[i];
            int[][] dropped = [.. f.Dropped.Select(p => new[] { p.X, p.Y })];
            boxes[i] = new StudioFaceBox(f.X, f.Y, f.Width, f.Height, f.Landed, f.Inks, dropped);
        }

        return boxes;
    }

    private static (byte R, byte G, byte B, byte A) SurfaceToneColor(int tone)
    {
        byte v = (byte)Math.Clamp(56 + (tone * 38), 40, 230);
        return ((byte)(v * 0.7f), v, (byte)Math.Min(255, v + 20), 255);
    }

    private static (float MinD, float MaxD) MeasureDepthRange(GBuffer gBuffer, int w, int h)
    {
        float minD = float.MaxValue;
        float maxD = float.MinValue;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                GBufferTexel texel = gBuffer[x, y];
                if (!texel.Hit)
                {
                    continue;
                }

                minD = MathF.Min(minD, texel.Depth);
                maxD = MathF.Max(maxD, texel.Depth);
            }
        }

        return minD <= maxD ? (minD, maxD) : (0f, 1f);
    }

    private static void SetRgb(byte[] dst, int offset, byte r, byte g, byte b)
    {
        dst[offset] = r;
        dst[offset + 1] = g;
        dst[offset + 2] = b;
        dst[offset + 3] = 255;
    }

    private static byte ToUnitByte(float v) => (byte)Math.Clamp((int)MathF.Round(v * 255f), 0, 255);
}
