using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Invokes <c>UnitForgeApi.RenderStudioFrame</c> directly inside the loaded <c>Harness.dll</c> context.</summary>
public sealed class UnitForgeApiExecutor
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly DiagnosticEncoder _encoder;
    private readonly LintAnalyzer _lintAnalyzer;

    /// <summary>Initializes the <c>UnitForgeApi</c> executor.</summary>
    public UnitForgeApiExecutor(DiagnosticEncoder encoder, LintAnalyzer lintAnalyzer)
    {
        ArgumentNullException.ThrowIfNull(encoder);
        ArgumentNullException.ThrowIfNull(lintAnalyzer);
        _encoder = encoder;
        _lintAnalyzer = lintAnalyzer;
    }

    /// <summary>
    /// Attempts to render via <c>UnitForgeApi.RenderStudioFrame</c>; returns <c>null</c> if
    /// <c>UnitForgeApi</c> is absent from <c>Harness.dll</c>.
    /// </summary>
    public HarnessRenderResult? TryRenderFrame(
        HarnessPipelineContext ctx,
        string unitId,
        string spec,
        string tier,
        int size,
        PfoTierData? tierOverride)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        if (ctx.UnitForgeApiType is null)
        {
            return null;
        }

        MethodInfo? renderMethod = ctx.UnitForgeApiType.GetMethod("RenderStudioFrame");
        Type? tierEnumType = ctx.HarnessAssembly.GetType("Tier", throwOnError: false);
        if (renderMethod is null || tierEnumType is null)
        {
            return null;
        }

        object tierEnum = ParseTierEnum(tierEnumType, tier);
        object overrideSet = BuildOverrideSet(ctx, tierOverride);
        object frame = renderMethod.Invoke(null, [unitId, spec, tierEnum, size, overrideSet])!;

        byte[] finalSprite = _encoder.ExtractCanvasRgba(ctx, GetProp(frame, "Sprite"));
        byte[] baseSprite = HasAnyOverrides(tierOverride)
            ? _encoder.ExtractCanvasRgba(ctx, GetProp(renderMethod.Invoke(null, [unitId, spec, tierEnum, size, EmptyOverrideSet(ctx)])!, "Sprite"))
            : (byte[])finalSprite.Clone();

        return PackFrameResult(ctx, frame, finalSprite, baseSprite);
    }

    private HarnessRenderResult PackFrameResult(
        HarnessPipelineContext ctx,
        object frame,
        byte[] finalSprite,
        byte[] baseSprite)
    {
        object tones = GetProp(frame, "Tones");
        object buffer = GetProp(frame, "Buffer");
        object palette = GetProp(frame, "Palette");
        object camera = GetProp(frame, "Camera");
        object spriteObj = GetProp(frame, "Sprite");
        int width = (int)ctx.PixelCanvasType.GetProperty("Width")!.GetValue(spriteObj)!;
        int height = (int)ctx.PixelCanvasType.GetProperty("Height")!.GetValue(spriteObj)!;

        byte[] composite = _encoder.ExtractCanvasRgba(ctx, GetProp(frame, "Composite"));
        (byte[] toneRgba, byte[] toneGrid) = _encoder.EncodeToneMap(ctx, tones);
        GBufferChannels gbuf = _encoder.EncodeGBuffer(ctx, buffer);
        FaceCheckDto faceCheck = ReadFaces((IEnumerable)GetProp(frame, "Faces"));
        PfoAnchorData anchor = ReadAnchor(ctx, GetProp(frame, "Anchor"), camera);
        IReadOnlyList<LintFlagDto> lintFlags = _lintAnalyzer.Analyze(finalSprite, width, height, faceCheck.Boxes);

        return new HarnessRenderResult
        {
            Width = width,
            Height = height,
            ToneGrid = toneGrid,
            PixelWorldSize = anchor.PixelWorldSize,
            Palette = _encoder.ExtractPalette(ctx, palette),
            Anchor = anchor,
            FaceCheck = faceCheck,
            LintFlags = lintFlags,
            Channels = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase)
            {
                ["final"] = finalSprite,
                ["base"] = baseSprite,
                ["composite"] = composite,
                ["cutout"] = _encoder.BuildCutout(finalSprite),
                ["tonemap"] = toneRgba,
                ["material"] = gbuf.Material,
                ["group"] = gbuf.Group,
                ["normal"] = gbuf.Normal,
                ["depth"] = gbuf.Depth,
                ["occlusion"] = gbuf.Occlusion,
                ["shadow"] = gbuf.Shadow,
            },
        };
    }

    private static object BuildOverrideSet(HarnessPipelineContext ctx, PfoTierData? tierOverride)
    {
        if (tierOverride is null)
        {
            return EmptyOverrideSet(ctx);
        }

        Type? loaderType = ctx.HarnessAssembly.GetType("OverrideLoader", throwOnError: false);
        MethodInfo? parseMethod = loaderType?.GetMethod("ParseTierElement");
        if (parseMethod is null)
        {
            return EmptyOverrideSet(ctx);
        }

        JsonElement element = JsonSerializer.SerializeToElement(tierOverride, JsonOptions);
        return parseMethod.Invoke(null, [element])!;
    }

    private static object EmptyOverrideSet(HarnessPipelineContext ctx)
    {
        Type setType = ctx.PixelForgeAssembly.GetType("PixelForge.Passes.PixelOverrideSet", throwOnError: true)!;
        return setType.GetProperty("Empty", BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;
    }

    private static FaceCheckDto ReadFaces(IEnumerable landings)
    {
        List<FaceBoxDto> boxes = [];
        int landedTotal = 0;
        int inksTotal = 0;
        int droppedTotal = 0;
        List<string> rawParts = [];

        foreach (object landing in landings)
        {
            Type t = landing.GetType();
            int x = (int)t.GetProperty("X")!.GetValue(landing)!;
            int y = (int)t.GetProperty("Y")!.GetValue(landing)!;
            int w = (int)t.GetProperty("Width")!.GetValue(landing)!;
            int h = (int)t.GetProperty("Height")!.GetValue(landing)!;
            int landed = (int)t.GetProperty("Landed")!.GetValue(landing)!;
            int inks = (int)t.GetProperty("Inks")!.GetValue(landing)!;
            List<int[]> dropped = ReadDropped((IEnumerable)t.GetProperty("Dropped")!.GetValue(landing)!);

            boxes.Add(new FaceBoxDto { X = x, Y = y, W = w, H = h, Landed = landed, Inks = inks, Dropped = dropped });
            landedTotal += landed;
            inksTotal += inks;
            droppedTotal += dropped.Count;
            rawParts.Add($"{landed}/{inks}@{x},{y},{w}x{h}");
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

    private static List<int[]> ReadDropped(IEnumerable droppedRaw)
    {
        List<int[]> dropped = [];
        foreach (object pt in droppedRaw)
        {
            Type ptType = pt.GetType();
            int px = (int)ptType.GetField("Item1")!.GetValue(pt)!;
            int py = (int)ptType.GetField("Item2")!.GetValue(pt)!;
            dropped.Add([px, py]);
        }

        return dropped;
    }

    private static PfoAnchorData ReadAnchor(HarnessPipelineContext ctx, object anchorInfo, object camera)
    {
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
        var target = (System.Numerics.Vector3)ctx.OrthoCameraType.GetProperty("Target")!.GetValue(camera)!;

        return new PfoAnchorData
        {
            Mode = "face_or_silhouette_bottom",
            PixelWorldSize = pws,
            FaceCenterPx = faceCenter ?? [bbox[0] + (bbox[2] / 2), bbox[1] + bbox[3]],
            SilhouetteBboxPx = bbox,
            CameraTarget = [target.X, target.Y, target.Z],
        };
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

    private static object ParseTierEnum(Type tierEnumType, string tier)
    {
        string enumName = tier.ToLowerInvariant() switch
        {
            "elite" => "Elite",
            "champion" => "Champion",
            _ => "Standard",
        };
        return Enum.Parse(tierEnumType, enumName, ignoreCase: true);
    }

    private static bool HasAnyOverrides(PfoTierData? tierOverride) =>
        tierOverride is not null &&
        (tierOverride.SemanticLayers.Any(l => l.Visible && l.Ops.Count > 0) ||
         tierOverride.RgbaLayers.Any(l => l.Visible && l.Opacity > 0f && l.Pixels.Count > 0));

    private static object GetProp(object instance, string name) =>
        instance.GetType().GetProperty(name)!.GetValue(instance)!;
}
