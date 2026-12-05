using System.Collections;
using System.Reflection;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Invokes <c>UnitForgeApi.RenderStudioFrame</c> directly inside the loaded <c>Harness.dll</c> context.</summary>
public sealed class UnitForgeApiExecutor
{
    private readonly StudioPaths _paths;
    private readonly DiagnosticEncoder _encoder;
    private readonly LintAnalyzer _lintAnalyzer;

    /// <summary>Initializes the <c>UnitForgeApi</c> executor.</summary>
    public UnitForgeApiExecutor(StudioPaths paths, DiagnosticEncoder encoder, LintAnalyzer lintAnalyzer)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(encoder);
        ArgumentNullException.ThrowIfNull(lintAnalyzer);
        _paths = paths;
        _encoder = encoder;
        _lintAnalyzer = lintAnalyzer;
    }

    /// <summary>Renders one unit frame (and optional board preview) via <c>UnitForgeApi.RenderStudioFrame</c>.</summary>
    public (HarnessRenderResult Main, HarnessRenderResult? Board) RenderFrame(
        HarnessPipelineContext ctx,
        UnitForgeRenderJob job)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(job);
        if (ctx.UnitForgeApiType is null)
        {
            throw new InvalidOperationException("Harness.dll does not expose UnitForgeApi.");
        }

        MethodInfo renderMethod = ctx.UnitForgeApiType.GetMethod("RenderStudioFrame")
            ?? throw new MissingMethodException("UnitForgeApi.RenderStudioFrame not found.");
        Type tierEnumType = ctx.HarnessAssembly.GetType("Tier", throwOnError: true)!;
        bool isBoardTier = string.Equals(job.Tier, "board", StringComparison.OrdinalIgnoreCase);

        object tierEnum = ParseTierEnum(tierEnumType, job.Tier);
        object? overrideSet = BuildOverrideSet(ctx, job.TierOverride);
        object? harnessTweaks = BuildTweaks(ctx, job.Tweaks);
        object? boardOverrides = job.IncludeBoard && !isBoardTier ? BuildOverrideSet(ctx, job.BoardOverride) : null;

        object frame = InvokeRejectingBadOverrides(renderMethod, [
            job.UnitId,
            job.Spec,
            tierEnum,
            overrideSet,
            harnessTweaks,
            boardOverrides,
            job.IncludeBoard && !isBoardTier,
            isBoardTier,
            _paths.UnitsTxtPath,
        ]);

        HarnessRenderResult main = PackMainResult(frame);
        HarnessRenderResult? board = job.IncludeBoard && !isBoardTier ? PackBoardResult(frame) : null;
        return (main, board);
    }

    /// <summary>
    /// Invokes a harness render that applies saved overrides. The harness refuses overrides painted on another canvas, and
    /// that refusal is the caller's bad request, not a server fault, so it surfaces as an <see cref="ArgumentException"/>
    /// carrying the harness's message unchanged.
    /// </summary>
    internal static object InvokeRejectingBadOverrides(MethodInfo render, object?[] args)
    {
        try
        {
            return render.Invoke(null, args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException is InvalidDataException bad)
        {
            throw new ArgumentException(bad.Message, bad);
        }
    }

    /// <summary>
    /// Builds the harness <c>PaintedOverrides</c> of <paramref name="tierData"/>, tagged with the canvas it was painted on, without
    /// JSON roundtrips; <c>null</c> when the tier has no data.
    /// </summary>
    public static object? BuildOverrideSet(HarnessPipelineContext ctx, PfoTierData? tierData)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        if (tierData is null)
        {
            return null;
        }

        MethodInfo buildMethod = ctx.UnitForgeApiType?.GetMethod("BuildOverrideSet")
            ?? throw new MissingMethodException("UnitForgeApi.BuildOverrideSet not found.");
        Array semInputs = BuildSemanticLayerInputs(ctx, tierData.SemanticLayers);
        Array rgbaInputs = BuildRgbaLayerInputs(ctx, tierData.RgbaLayers);
        return buildMethod.Invoke(null, [tierData.CanvasSize.Width, tierData.CanvasSize.Height, semInputs, rgbaInputs])!;
    }

    /// <summary>Constructs a harness <c>ProceduralTweaks</c> object from <paramref name="tweaks"/>.</summary>
    public static object? BuildTweaks(HarnessPipelineContext ctx, PfoProceduralTweaks? tweaks)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        if (tweaks is null)
        {
            return null;
        }

        Type tweaksType = ctx.HarnessAssembly.GetType("ProceduralTweaks", throwOnError: true)!;
        Type specType = ctx.HarnessAssembly.GetType("PaletteOverrideSpec", throwOnError: true)!;
        IDictionary? palDict = BuildPaletteDict(specType, tweaks.PaletteOverrides);
        return Activator.CreateInstance(
            tweaksType,
            [tweaks.ExtraYawDeg, tweaks.PosePhase, tweaks.LightMood, palDict])!;
    }

    private HarnessRenderResult PackMainResult(object frame)
    {
        object spriteObj = GetProp(frame, "Sprite");
        int width = (int)GetProp(spriteObj, "Width");
        int height = (int)GetProp(spriteObj, "Height");
        byte[] finalSprite = (byte[])GetProp(frame, "SpriteRgba");
        FaceCheckDto faceCheck = _encoder.ReadFaceCheck((IEnumerable)GetProp(frame, "FaceBoxes"));
        PfoAnchorData anchor = _encoder.ReadAnchor(GetProp(frame, "Anchor"));

        return new HarnessRenderResult
        {
            Width = width,
            Height = height,
            ToneGrid = (byte[])GetProp(frame, "ToneGrid"),
            PixelWorldSize = anchor.PixelWorldSize,
            Palette = _encoder.ReadPaletteRamps((IEnumerable)GetProp(frame, "PaletteRamps")),
            Anchor = anchor,
            FaceCheck = faceCheck,
            LintFlags = _lintAnalyzer.Analyze(finalSprite, width, height, faceCheck.Boxes),
            Channels = BuildMainChannels(frame, finalSprite),
        };
    }

    private static Dictionary<string, byte[]> BuildMainChannels(object frame, byte[] finalSprite) =>
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["final"] = finalSprite,
            ["base"] = (byte[])GetProp(frame, "BaseSpriteRgba"),
            ["composite"] = (byte[])GetProp(frame, "CompositeRgba"),
            ["cutout"] = (byte[])GetProp(frame, "CutoutRgba"),
            ["tonemap"] = (byte[])GetProp(frame, "ToneRgba"),
            ["material"] = (byte[])GetProp(frame, "MaterialRgba"),
            ["group"] = (byte[])GetProp(frame, "GroupRgba"),
            ["normal"] = (byte[])GetProp(frame, "NormalRgba"),
            ["depth"] = (byte[])GetProp(frame, "DepthRgba"),
            ["occlusion"] = (byte[])GetProp(frame, "OcclusionRgba"),
            ["shadow"] = (byte[])GetProp(frame, "ShadowRgba"),
        };

    private static HarnessRenderResult PackBoardResult(object frame)
    {
        object boardSpriteCanvas = GetProp(frame, "BoardSprite");
        Dictionary<string, byte[]> channels = new(StringComparer.OrdinalIgnoreCase)
        {
            ["final"] = (byte[])GetProp(frame, "BoardSpriteRgba"),
            ["composite"] = (byte[])GetProp(frame, "BoardCompositeRgba"),
        };
        return new HarnessRenderResult
        {
            Width = (int)GetProp(boardSpriteCanvas, "Width"),
            Height = (int)GetProp(boardSpriteCanvas, "Height"),
            Channels = channels,
        };
    }

    private static Array BuildSemanticLayerInputs(HarnessPipelineContext ctx, List<PfoSemanticLayer> layers)
    {
        Type inputType = ctx.HarnessAssembly.GetType("SemanticLayerInput", throwOnError: true)!;
        Array arr = Array.CreateInstance(inputType, layers.Count);
        for (int i = 0; i < layers.Count; i++)
        {
            PfoSemanticLayer layer = layers[i];
            int count = layer.Ops.Count;
            int[] xs = new int[count];
            int[] ys = new int[count];
            string[] ops = new string[count];
            string?[] kinds = new string?[count];
            string?[] mats = new string?[count];
            int[] tones = new int[count];
            int[] deltas = new int[count];

            for (int j = 0; j < count; j++)
            {
                PfoSemanticOp op = layer.Ops[j];
                xs[j] = op.X;
                ys[j] = op.Y;
                ops[j] = op.Op;
                kinds[j] = op.Kind;
                mats[j] = op.Material;
                tones[j] = op.Tone ?? 0;
                deltas[j] = op.ToneDelta ?? 0;
            }

            object instance = Activator.CreateInstance(
                inputType,
                [layer.Id, layer.Name, layer.Stage, layer.Visible, layer.Locked, xs, ys, ops, kinds, mats, tones, deltas])!;
            arr.SetValue(instance, i);
        }

        return arr;
    }

    private static Array BuildRgbaLayerInputs(HarnessPipelineContext ctx, List<PfoRgbaLayer> layers)
    {
        Type inputType = ctx.HarnessAssembly.GetType("RgbaLayerInput", throwOnError: true)!;
        Array arr = Array.CreateInstance(inputType, layers.Count);
        for (int i = 0; i < layers.Count; i++)
        {
            PfoRgbaLayer layer = layers[i];
            string blendMode = RgbaBlending.NormalizeBlendMode(layer.BlendMode);
            (int[] xs, int[] ys, uint[] packed) = PackLayerPixels(layer.Pixels);
            object instance = Activator.CreateInstance(
                inputType,
                [layer.Id, layer.Name, layer.Visible, layer.Locked, layer.Opacity, blendMode, xs, ys, packed])!;
            arr.SetValue(instance, i);
        }

        return arr;
    }

    private static (int[] Xs, int[] Ys, uint[] Packed) PackLayerPixels(List<PfoRgbaPixel> pixels)
    {
        List<int> xs = new(pixels.Count);
        List<int> ys = new(pixels.Count);
        List<uint> packed = new(pixels.Count);
        foreach (PfoRgbaPixel px in pixels)
        {
            if (RgbaBlending.TryParseHexRgba(px.Rgba, out byte r, out byte g, out byte b, out byte a))
            {
                xs.Add(px.X);
                ys.Add(px.Y);
                packed.Add((uint)(r | (g << 8) | (b << 16) | (a << 24)));
            }
        }

        return ([.. xs], [.. ys], [.. packed]);
    }

    private static IDictionary? BuildPaletteDict(Type specType, Dictionary<string, PfoPaletteOverride> overrides)
    {
        if (overrides.Count == 0)
        {
            return null;
        }

        Type dictType = typeof(Dictionary<,>).MakeGenericType(typeof(string), specType);
        IDictionary dict = (IDictionary)Activator.CreateInstance(dictType)!;
        foreach ((string slot, PfoPaletteOverride ov) in overrides)
        {
            dict[slot] = Activator.CreateInstance(specType, [ov.Hex, ov.Finish ?? "Satin"])!;
        }

        return dict;
    }

    private static object ParseTierEnum(Type tierEnumType, string tier)
    {
        string enumName = tier.ToLowerInvariant() switch
        {
            "standard" or "board" => "Standard",
            "elite" => "Elite",
            "champion" => "Champion",
            _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown unit tier."),
        };
        return Enum.Parse(tierEnumType, enumName, ignoreCase: true);
    }

    private static object GetProp(object instance, string name) =>
        instance.GetType().GetProperty(name)!.GetValue(instance)!;
}
