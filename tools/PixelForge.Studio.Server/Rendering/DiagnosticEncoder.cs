using System.Collections;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Converts compiled <c>UnitForgeApi</c> diagnostic structures and <c>PixelCanvas</c> buffers into
/// Studio DTOs without per-pixel reflection.
/// </summary>
public sealed class DiagnosticEncoder
{
    /// <summary>Extracts tightly-packed RGBA8 bytes from a <c>PixelCanvas</c> instance.</summary>
    public byte[] ExtractCanvasRgba(HarnessPipelineContext ctx, object pixelCanvas)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(pixelCanvas);
        MethodInfo toBytes = ctx.PixelCanvasType.GetMethod("ToRgbaBytes")!;
        return (byte[])toBytes.Invoke(pixelCanvas, null)!;
    }

    /// <summary>Builds a magenta-keyed cutout RGBA8 buffer matching <c>Cutout.Keyed</c>.</summary>
    public byte[] BuildCutout(byte[] spriteRgba)
    {
        ArgumentNullException.ThrowIfNull(spriteRgba);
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

    /// <summary>Converts compiled <c>StudioPaletteRamp[]</c> objects into <see cref="PaletteRampDto"/> records.</summary>
    public IReadOnlyList<PaletteRampDto> ReadPaletteRamps(IEnumerable ramps)
    {
        ArgumentNullException.ThrowIfNull(ramps);
        List<PaletteRampDto> result = [];
        foreach (object ramp in ramps)
        {
            Type t = ramp.GetType();
            result.Add(new PaletteRampDto
            {
                Material = (string)t.GetProperty("Material")!.GetValue(ramp)!,
                MaterialIndex = (int)t.GetProperty("MaterialIndex")!.GetValue(ramp)!,
                Emissive = (bool)t.GetProperty("Emissive")!.GetValue(ramp)!,
                Specular = (float)t.GetProperty("Specular")!.GetValue(ramp)!,
                Colors = (string[])t.GetProperty("Colors")!.GetValue(ramp)!,
            });
        }

        return result;
    }

    /// <summary>Converts compiled <c>StudioFaceBox[]</c> objects into a <see cref="FaceCheckDto"/>.</summary>
    public FaceCheckDto ReadFaceCheck(IEnumerable faceBoxes)
    {
        ArgumentNullException.ThrowIfNull(faceBoxes);
        List<FaceBoxDto> boxes = [];
        int landedTotal = 0;
        int inksTotal = 0;
        int droppedTotal = 0;
        List<string> rawParts = [];

        foreach (object box in faceBoxes)
        {
            Type t = box.GetType();
            int x = (int)t.GetProperty("X")!.GetValue(box)!;
            int y = (int)t.GetProperty("Y")!.GetValue(box)!;
            int w = (int)t.GetProperty("W")!.GetValue(box)!;
            int h = (int)t.GetProperty("H")!.GetValue(box)!;
            int landed = (int)t.GetProperty("Landed")!.GetValue(box)!;
            int inks = (int)t.GetProperty("Inks")!.GetValue(box)!;
            int[][] dropped = (int[][])t.GetProperty("Dropped")!.GetValue(box)!;

            boxes.Add(new FaceBoxDto { X = x, Y = y, W = w, H = h, Landed = landed, Inks = inks, Dropped = dropped });
            landedTotal += landed;
            inksTotal += inks;
            droppedTotal += dropped.Length;
            rawParts.Add(string.Create(CultureInfo.InvariantCulture, $"{landed}/{inks}@{x},{y},{w}x{h}"));
        }

        return new FaceCheckDto
        {
            Raw = rawParts.Count == 0 ? "-" : string.Join(' ', rawParts),
            Landed = landedTotal,
            Inks = inksTotal,
            DroppedCount = droppedTotal,
            TierMismatch = false,
            Boxes = boxes,
        };
    }

    /// <summary>Reads <c>StudioAnchorInfo</c> returned by <c>UnitForgeApi.RenderStudioFrame</c>.</summary>
    public PfoAnchorData ReadAnchor(object anchorInfo)
    {
        ArgumentNullException.ThrowIfNull(anchorInfo);
        Type t = anchorInfo.GetType();
        object bboxObj = t.GetProperty("SilhouetteBbox")!.GetValue(anchorInfo)!;
        Type bt = bboxObj.GetType();
        int[] bbox =
        [
            (int)bt.GetProperty("X")!.GetValue(bboxObj)!,
            (int)bt.GetProperty("Y")!.GetValue(bboxObj)!,
            (int)bt.GetProperty("Width")!.GetValue(bboxObj)!,
            (int)bt.GetProperty("Height")!.GetValue(bboxObj)!,
        ];

        object? faceObj = t.GetProperty("FaceCenterPx")!.GetValue(anchorInfo);
        int[]? faceCenter = ReadNullablePair(faceObj);
        float pws = (float)t.GetProperty("PixelWorldSize")!.GetValue(anchorInfo)!;
        var target = (Vector3)t.GetProperty("CameraTarget")!.GetValue(anchorInfo)!;

        return new PfoAnchorData
        {
            Mode = "face_or_silhouette_bottom",
            PixelWorldSize = pws,
            FaceCenterPx = faceCenter ?? [bbox[0] + (bbox[2] / 2), bbox[1] + bbox[3]],
            SilhouetteBboxPx = bbox,
            CameraTarget = [target.X, target.Y, target.Z],
        };
    }

    /// <summary>Compares the current render anchor against saved override anchor metadata.</summary>
    public DriftInfoDto ComputeDrift(PfoAnchorData current, PfoAnchorData? saved)
    {
        ArgumentNullException.ThrowIfNull(current);
        if (saved is null || saved.PixelWorldSize <= 0f)
        {
            return new DriftInfoDto();
        }

        int dx = 0;
        int dy = 0;
        if (current.FaceCenterPx is { Length: 2 } curFace && saved.FaceCenterPx is { Length: 2 } oldFace)
        {
            dx = curFace[0] - oldFace[0];
            dy = curFace[1] - oldFace[1];
        }

        float scaleDeltaPct = ((current.PixelWorldSize - saved.PixelWorldSize) / saved.PixelWorldSize) * 100f;
        bool hasDrift = MathF.Abs(scaleDeltaPct) >= 1f || Math.Abs(dx) > 6 || Math.Abs(dy) > 6;
        return new DriftInfoDto { HasDrift = hasDrift, Dx = dx, Dy = dy, ScaleDeltaPct = scaleDeltaPct };
    }

    private static int[]? ReadNullablePair(object? pair)
    {
        if (pair is null)
        {
            return null;
        }

        Type pt = pair.GetType();
        int x = (int)pt.GetField("Item1")!.GetValue(pair)!;
        int y = (int)pt.GetField("Item2")!.GetValue(pair)!;
        return [x, y];
    }
}
