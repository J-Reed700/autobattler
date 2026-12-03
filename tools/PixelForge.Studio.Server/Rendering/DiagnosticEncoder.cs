using System.Collections.Immutable;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Encodes PixelForge <c>ToneMap</c>, <c>GBuffer</c>, <c>ScenePalette</c>, and <c>FaceLanding</c> objects
/// into compact RGBA8 channel buffers and Studio JSON metadata.
/// </summary>
public sealed class DiagnosticEncoder
{
    private static readonly ImmutableArray<(byte R, byte G, byte B)> GroupColors =
    [
        (120, 128, 140), (235, 92, 92), (92, 200, 130), (92, 160, 240),
        (240, 195, 78), (196, 110, 235), (84, 215, 215), (245, 140, 72),
        (165, 224, 88), (236, 118, 185), (140, 135, 245), (220, 220, 175),
    ];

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

    /// <summary>Encodes a <c>ToneMap</c> into a false-color RGBA8 channel and a raw 3-byte-per-pixel grid.</summary>
    public (byte[] ToneRgba, byte[] ToneGrid) EncodeToneMap(HarnessPipelineContext ctx, object toneMap)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(toneMap);
        int width = (int)ctx.ToneMapType.GetProperty("Width")!.GetValue(toneMap)!;
        int height = (int)ctx.ToneMapType.GetProperty("Height")!.GetValue(toneMap)!;
        PropertyInfo indexer = ctx.ToneMapType.GetProperty("Item")!;
        PropertyInfo kindProp = ctx.ToneTexelType.GetProperty("Kind")!;
        PropertyInfo matProp = ctx.ToneTexelType.GetProperty("Material")!;
        PropertyInfo toneProp = ctx.ToneTexelType.GetProperty("Tone")!;

        byte[] rgba = new byte[width * height * 4];
        byte[] grid = new byte[width * height * 3];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                object texel = indexer.GetValue(toneMap, [x, y])!;
                int kind = Convert.ToInt32(kindProp.GetValue(texel)!, CultureInfo.InvariantCulture);
                int mat = Convert.ToInt32(matProp.GetValue(texel)!, CultureInfo.InvariantCulture);
                int tone = (int)toneProp.GetValue(texel)!;
                WriteTonePixel(rgba, grid, (y * width) + x, kind, mat, tone);
            }
        }

        return (rgba, grid);
    }

    /// <summary>Encodes <c>material</c>, <c>group</c>, <c>normal</c>, <c>depth</c>, <c>occlusion</c>, and <c>shadow</c> RGBA8 channels from a <c>GBuffer</c>.</summary>
    public GBufferChannels EncodeGBuffer(HarnessPipelineContext ctx, object gBuffer)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(gBuffer);
        int width = (int)ctx.GBufferType.GetProperty("Width")!.GetValue(gBuffer)!;
        int height = (int)ctx.GBufferType.GetProperty("Height")!.GetValue(gBuffer)!;
        Type texelType = ctx.PixelForgeAssembly.GetType("PixelForge.Rendering.GBufferTexel", throwOnError: true)!;
        GBufferAccessors acc = new(ctx.GBufferType, texelType);

        (float minD, float maxD) = MeasureDepthRange(gBuffer, width, height, acc);
        GBufferChannels channels = new(width * height, minD, maxD);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                WriteGBufferPixel(gBuffer, acc, channels, x, y, width);
            }
        }

        return channels;
    }

    /// <summary>Extracts all populated <c>MaterialSlot</c> OKLCH color ramps from a <c>ScenePalette</c>.</summary>
    public IReadOnlyList<PaletteRampDto> ExtractPalette(HarnessPipelineContext ctx, object scenePalette)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(scenePalette);
        MethodInfo tryGet = scenePalette.GetType().GetMethod("TryGet")!;
        StyleAccessors styleAcc = new(ctx);
        List<PaletteRampDto> ramps = [];
        foreach (object slot in Enum.GetValues(ctx.MaterialSlotType))
        {
            int idx = Convert.ToInt32(slot, CultureInfo.InvariantCulture);
            if (idx == 0)
            {
                continue;
            }

            object?[] args = [slot, null];
            if (!(bool)tryGet.Invoke(scenePalette, args)! || args[1] is null)
            {
                continue;
            }

            ramps.Add(ReadRampDto(slot.ToString() ?? string.Empty, idx, args[1]!, styleAcc));
        }

        return ramps;
    }

    /// <summary>Computes silhouette bounding box and face-centered anchor metadata.</summary>
    public PfoAnchorData ComputeAnchor(
        HarnessPipelineContext ctx,
        byte[] spriteRgba,
        int width,
        int height,
        object camera,
        IReadOnlyList<FaceBoxDto> faceBoxes)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(spriteRgba);
        ArgumentNullException.ThrowIfNull(camera);
        int[] bbox = ComputeSilhouetteBbox(spriteRgba, width, height);
        int[] faceCenter = faceBoxes.Count > 0
            ? [faceBoxes[0].X + (faceBoxes[0].W / 2), faceBoxes[0].Y + (faceBoxes[0].H / 2)]
            : [bbox[0] + (bbox[2] / 2), bbox[1] + bbox[3]];
        float pws = (float)ctx.OrthoCameraType.GetProperty("PixelWorldSize")!.GetValue(camera)!;
        Vector3 target = (Vector3)ctx.OrthoCameraType.GetProperty("Target")!.GetValue(camera)!;

        return new PfoAnchorData
        {
            Mode = "face_or_silhouette_bottom",
            PixelWorldSize = pws,
            FaceCenterPx = faceCenter,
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

    private static void WriteTonePixel(byte[] rgba, byte[] grid, int pixelIdx, int kind, int mat, int tone)
    {
        grid[pixelIdx * 3] = (byte)Math.Clamp(kind, 0, 255);
        grid[(pixelIdx * 3) + 1] = (byte)Math.Clamp(mat, 0, 255);
        grid[(pixelIdx * 3) + 2] = (byte)Math.Clamp(tone, 0, 255);

        int o = pixelIdx * 4;
        (byte r, byte g, byte b, byte a) = kind switch
        {
            0 => ((byte)16, (byte)18, (byte)24, (byte)255),
            2 => ((byte)255, (byte)255, (byte)255, (byte)255),
            3 => ((byte)255, (byte)214, (byte)70, (byte)255),
            4 => ((byte)230, (byte)75, (byte)110, (byte)255),
            5 => ((byte)95, (byte)155, (byte)255, (byte)255),
            6 => ((byte)80, (byte)240, (byte)240, (byte)255),
            _ => SurfaceToneColor(tone),
        };
        rgba[o] = r;
        rgba[o + 1] = g;
        rgba[o + 2] = b;
        rgba[o + 3] = a;
    }

    private static (byte R, byte G, byte B, byte A) SurfaceToneColor(int tone)
    {
        byte v = (byte)Math.Clamp(56 + (tone * 38), 40, 230);
        return ((byte)(v * 0.7f), v, (byte)Math.Min(255, v + 20), 255);
    }

    private static (float MinD, float MaxD) MeasureDepthRange(object gBuffer, int width, int height, GBufferAccessors acc)
    {
        float minD = float.MaxValue;
        float maxD = float.MinValue;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                object texel = acc.Indexer.GetValue(gBuffer, [x, y])!;
                if (!(bool)acc.Hit.GetValue(texel)!)
                {
                    continue;
                }

                float d = (float)acc.Depth.GetValue(texel)!;
                minD = MathF.Min(minD, d);
                maxD = MathF.Max(maxD, d);
            }
        }

        return minD <= maxD ? (minD, maxD) : (0f, 1f);
    }

    private static void WriteGBufferPixel(
        object gBuffer,
        GBufferAccessors acc,
        GBufferChannels channels,
        int x,
        int y,
        int width)
    {
        int o = ((y * width) + x) * 4;
        object texel = acc.Indexer.GetValue(gBuffer, [x, y])!;
        if (!(bool)acc.Hit.GetValue(texel)!)
        {
            SetBg(channels.Material, o, 20, 22, 30);
            SetBg(channels.Group, o, 20, 22, 30);
            SetBg(channels.Normal, o, 16, 18, 24);
            SetBg(channels.Depth, o, 12, 14, 20);
            SetBg(channels.Occlusion, o, 16, 18, 24);
            SetBg(channels.Shadow, o, 16, 18, 24);
            return;
        }

        int matIdx = Convert.ToInt32(acc.Material.GetValue(texel)!, CultureInfo.InvariantCulture);
        (byte mr, byte mg, byte mb) = GroupColors[Math.Abs(matIdx) % GroupColors.Length];
        SetBg(channels.Material, o, mr, mg, mb);

        int grpIdx = (int)acc.GroupId.GetValue(texel)!;
        (byte gr, byte gg, byte gb) = GroupColors[Math.Abs(grpIdx) % GroupColors.Length];
        SetBg(channels.Group, o, gr, gg, gb);

        Vector3 n = (Vector3)acc.Normal.GetValue(texel)!;
        SetBg(channels.Normal, o, ToUnitByte((n.X * 0.5f) + 0.5f), ToUnitByte((n.Y * 0.5f) + 0.5f), ToUnitByte((n.Z * 0.5f) + 0.5f));

        float d = (float)acc.Depth.GetValue(texel)!;
        float normD = channels.MaxDepth > channels.MinDepth ? 1f - ((d - channels.MinDepth) / (channels.MaxDepth - channels.MinDepth)) : 1f;
        byte dv = (byte)Math.Clamp((int)MathF.Round(40f + (normD * 210f)), 40, 250);
        SetBg(channels.Depth, o, dv, dv, dv);

        byte occV = ToUnitByte(0.1f + (0.9f * Math.Clamp((float)acc.Occlusion.GetValue(texel)!, 0f, 1f)));
        SetBg(channels.Occlusion, o, occV, occV, occV);

        byte shdV = ToUnitByte(0.1f + (0.9f * Math.Clamp((float)acc.Shadow.GetValue(texel)!, 0f, 1f)));
        SetBg(channels.Shadow, o, shdV, shdV, shdV);
    }

    private static void SetBg(byte[] dst, int offset, byte r, byte g, byte b)
    {
        dst[offset] = r;
        dst[offset + 1] = g;
        dst[offset + 2] = b;
        dst[offset + 3] = 255;
    }

    private static byte ToUnitByte(float v) => (byte)Math.Clamp((int)MathF.Round(v * 255f), 0, 255);

    private static PaletteRampDto ReadRampDto(string name, int idx, object style, StyleAccessors acc)
    {
        object ramp = acc.Ramp.GetValue(style)!;
        var steps = (System.Collections.IEnumerable)acc.Steps.GetValue(ramp)!;
        List<string> colors = [];
        foreach (object rgb in steps)
        {
            object rgba = acc.ToRgba.Invoke(rgb, [(byte)255])!;
            byte r = (byte)acc.RgbaR.GetValue(rgba)!;
            byte g = (byte)acc.RgbaG.GetValue(rgba)!;
            byte b = (byte)acc.RgbaB.GetValue(rgba)!;
            colors.Add($"#{r:x2}{g:x2}{b:x2}");
        }

        return new PaletteRampDto
        {
            Material = name,
            MaterialIndex = idx,
            Emissive = (bool)acc.Emissive.GetValue(style)!,
            Specular = (float)acc.Specular.GetValue(style)!,
            Colors = colors,
        };
    }

    private static int[] ComputeSilhouetteBbox(byte[] rgba, int width, int height)
    {
        int minX = width;
        int minY = height;
        int maxX = -1;
        int maxY = -1;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (rgba[((y * width) + x) * 4 + 3] == 0)
                {
                    continue;
                }

                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }
        }

        return maxX < minX ? [0, 0, 0, 0] : [minX, minY, maxX - minX + 1, maxY - minY + 1];
    }

    private sealed class StyleAccessors
    {
        public StyleAccessors(HarnessPipelineContext ctx)
        {
            Type styleType = ctx.PixelForgeAssembly.GetType("PixelForge.Shading.SurfaceStyle", throwOnError: true)!;
            Type rampType = ctx.PixelForgeAssembly.GetType("PixelForge.Palette.PaletteRamp", throwOnError: true)!;
            Type rgbaType = ctx.PixelForgeAssembly.GetType("PixelForge.Imaging.Rgba32", throwOnError: true)!;
            Ramp = styleType.GetProperty("Ramp")!;
            Emissive = styleType.GetProperty("Emissive")!;
            Specular = styleType.GetProperty("Specular")!;
            Steps = rampType.GetProperty("Steps")!;
            ToRgba = ctx.RgbType.GetMethod("ToRgba32")!;
            RgbaR = rgbaType.GetProperty("R")!;
            RgbaG = rgbaType.GetProperty("G")!;
            RgbaB = rgbaType.GetProperty("B")!;
        }

        public PropertyInfo Ramp { get; }
        public PropertyInfo Emissive { get; }
        public PropertyInfo Specular { get; }
        public PropertyInfo Steps { get; }
        public MethodInfo ToRgba { get; }
        public PropertyInfo RgbaR { get; }
        public PropertyInfo RgbaG { get; }
        public PropertyInfo RgbaB { get; }
    }

    private sealed class GBufferAccessors
    {
        public GBufferAccessors(Type gBufferType, Type texelType)
        {
            Indexer = gBufferType.GetProperty("Item")!;
            Hit = texelType.GetProperty("Hit")!;
            Depth = texelType.GetProperty("Depth")!;
            Normal = texelType.GetProperty("Normal")!;
            Material = texelType.GetProperty("Material")!;
            GroupId = texelType.GetProperty("GroupId")!;
            Occlusion = texelType.GetProperty("Occlusion")!;
            Shadow = texelType.GetProperty("Shadow")!;
        }

        public PropertyInfo Indexer { get; }
        public PropertyInfo Hit { get; }
        public PropertyInfo Depth { get; }
        public PropertyInfo Normal { get; }
        public PropertyInfo Material { get; }
        public PropertyInfo GroupId { get; }
        public PropertyInfo Occlusion { get; }
        public PropertyInfo Shadow { get; }
    }
}
