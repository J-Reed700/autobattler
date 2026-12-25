using System.Collections.Immutable;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Passes;

/// <summary>
/// Projects bone-anchored <see cref="PixelStamp"/> overlays onto the <see cref="ToneMap"/> with G-buffer depth
/// occlusion so sub-pixel details like expressive eyes, scars and faction sigils survive rasterization cleanly.
/// </summary>
public static class StampPass
{
    public static void Apply(
        GBuffer buffer,
        OrthoCamera camera,
        ToneMap tones,
        ScenePalette palette,
        ImmutableArray<PixelStamp> stamps)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentNullException.ThrowIfNull(camera);
        ArgumentNullException.ThrowIfNull(tones);
        ArgumentNullException.ThrowIfNull(palette);
        if (stamps.IsDefaultOrEmpty)
        {
            return;
        }

        for (int i = 0; i < stamps.Length; i++)
        {
            ApplySingle(buffer, camera, tones, palette, stamps[i]);
        }
    }

    private static void ApplySingle(
        GBuffer buffer,
        OrthoCamera camera,
        ToneMap tones,
        ScenePalette palette,
        PixelStamp stamp)
    {
        (float cx, float cy, float anchorDepth) = camera.Project(stamp.WorldAnchor);
        int originX = (int)MathF.Round(cx) - (stamp.Width / 2);
        int originY = (int)MathF.Round(cy) - (stamp.Height / 2);
        float refDepth = ResolveReferenceDepth(buffer, originX, originY, anchorDepth, stamp);
        for (int sy = 0; sy < stamp.Height; sy++)
        {
            int py = originY + sy;
            for (int sx = 0; sx < stamp.Width; sx++)
            {
                StampCell cell = stamp.Cells[(sy * stamp.Width) + sx];
                if (cell == StampCell.Transparent)
                {
                    continue;
                }

                int px = originX + sx;
                if (!buffer.Contains(px, py))
                {
                    continue;
                }

                GBufferTexel hit = buffer[px, py];
                if (!hit.Hit || refDepth > hit.Depth + stamp.DepthBias)
                {
                    continue;
                }

                tones[px, py] = ResolveCell(cell, hit.Material, stamp.Material, palette);
            }
        }
    }

    private static float ResolveReferenceDepth(
        GBuffer buffer,
        int originX,
        int originY,
        float anchorDepth,
        PixelStamp stamp)
    {
        if (!stamp.Symmetric)
        {
            return anchorDepth;
        }

        int midY = originY + (stamp.Height / 2);
        int midX = originX + (stamp.Width / 2);
        float minDepth = float.MaxValue;
        for (int dx = -1; dx <= 1; dx++)
        {
            int px = midX + dx;
            if (buffer.Contains(px, midY) && buffer[px, midY].Hit)
            {
                minDepth = MathF.Min(minDepth, buffer[px, midY].Depth);
            }
        }

        // Preserve foreground occlusion (e.g. shield raised strictly in front of the head) while letting cheek curve pass.
        return minDepth < float.MaxValue ? MathF.Max(anchorDepth, minDepth - 0.04f) : anchorDepth;
    }

    private static ToneTexel ResolveCell(
        StampCell cell,
        MaterialSlot surfaceMaterial,
        MaterialSlot stampMaterial,
        ScenePalette palette)
    {
        MaterialSlot inkMat = palette.TryGet(MaterialSlot.Abyss, out _) ? MaterialSlot.Abyss : surfaceMaterial;
        MaterialSlot accentMat = palette.TryGet(stampMaterial, out SurfaceStyle accentStyle) ? stampMaterial : surfaceMaterial;
        int accentSteps = palette.TryGet(accentMat, out accentStyle) ? accentStyle.Ramp.Count : 5;
        MaterialSlot glowMat = palette.TryGet(MaterialSlot.Energy, out SurfaceStyle glowStyle) ? MaterialSlot.Energy : accentMat;
        int glowSteps = palette.TryGet(glowMat, out glowStyle) ? glowStyle.Ramp.Count : accentSteps;
        return cell switch
        {
            StampCell.Ink => new ToneTexel(ToneKind.InnerLine, inkMat, 0),
            StampCell.Highlight => new ToneTexel(ToneKind.Glint, surfaceMaterial, StepsFor(surfaceMaterial, palette) - 1),
            StampCell.Emissive => new ToneTexel(ToneKind.Surface, glowMat, glowSteps - 1),
            StampCell.Accent => new ToneTexel(ToneKind.Surface, accentMat, Math.Max(1, accentSteps - 2)),
            StampCell.Shadow => new ToneTexel(ToneKind.Surface, surfaceMaterial, 1),
            StampCell.Midtone => new ToneTexel(ToneKind.Surface, accentMat, Math.Max(1, accentSteps / 2)),
            StampCell.Transparent => ToneTexel.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(cell), cell, "Unsupported stamp cell."),
        };
    }

    private static int StepsFor(MaterialSlot material, ScenePalette palette) =>
        palette.TryGet(material, out SurfaceStyle style) ? style.Ramp.Count : 5;
}
