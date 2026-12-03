using System.Collections;
using System.Numerics;
using System.Reflection;
using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Executes the in-process UnitForge + PixelForge render pipeline against a loaded <see cref="HarnessPipelineContext"/>.</summary>
public sealed class HarnessPipelineExecutor
{
    private readonly OverrideApplier _overrideApplier;
    private readonly DiagnosticEncoder _encoder;
    private readonly ProceduralTweaksApplier _tweaksApplier;
    private readonly LintAnalyzer _lintAnalyzer;

    /// <summary>Initializes the pipeline executor.</summary>
    public HarnessPipelineExecutor(
        OverrideApplier overrideApplier,
        DiagnosticEncoder encoder,
        ProceduralTweaksApplier tweaksApplier,
        LintAnalyzer lintAnalyzer)
    {
        ArgumentNullException.ThrowIfNull(overrideApplier);
        ArgumentNullException.ThrowIfNull(encoder);
        ArgumentNullException.ThrowIfNull(tweaksApplier);
        ArgumentNullException.ThrowIfNull(lintAnalyzer);
        _overrideApplier = overrideApplier;
        _encoder = encoder;
        _tweaksApplier = tweaksApplier;
        _lintAnalyzer = lintAnalyzer;
    }

    /// <summary>Renders one unit tier with optional procedural tweaks and <c>.pfo.json</c> overrides.</summary>
    public HarnessRenderResult RenderFrame(
        HarnessPipelineContext ctx,
        string spec,
        string tier,
        int size,
        PfoProceduralTweaks? tweaks,
        PfoTierData? tierOverride)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        object row = ctx.LadderRowType.GetMethod("Of")!.Invoke(null, [spec, size])!;
        IList tiers = (IList)row.GetType().GetProperty("Tiers")!.GetValue(row)!;
        int tierIdx = ResolveTierIndex(tier);
        object src = tiers[tierIdx]!;
        object rowCamera = row.GetType().GetProperty("Camera")!.GetValue(row)!;

        (object tris, object marks, object camera) = PreparePoseAndCamera(ctx, src, rowCamera, tier, size, tweaks);
        return ExecuteShadingAndPasses(ctx, src, tris, marks, camera, tweaks, tierOverride);
    }

    private HarnessRenderResult ExecuteShadingAndPasses(
        HarnessPipelineContext ctx,
        object src,
        object tris,
        object marks,
        object camera,
        PfoProceduralTweaks? tweaks,
        PfoTierData? tierOverride)
    {
        object look = src.GetType().GetProperty("Look")!.GetValue(src)!;
        object basePalette = look.GetType().GetProperty("Palette")!.GetValue(look)!;
        object palette = _tweaksApplier.ApplyPaletteOverrides(ctx, basePalette, tweaks);
        bool ao = (bool)src.GetType().GetProperty("Ao")!.GetValue(src)!;

        object cam = ctx.FaceAlignType.GetMethod("Centred")!.Invoke(null, [camera, marks])!;
        object light = _tweaksApplier.CreateLightRig(ctx, tweaks);
        object buffer = RasterizeGBuffer(ctx, tris, cam, look, light, ao);

        object preOutlineTones = BuildPreOutlineTones(ctx, buffer, palette, light, cam);
        bool hasSemantic = HasVisibleSemanticLayers(tierOverride);
        object baseTones = hasSemantic ? CloneToneMap(ctx, preOutlineTones) : preOutlineTones;

        _overrideApplier.ApplySemantic(ctx, preOutlineTones, palette, tierOverride, "pre_outline");
        byte[] finalSprite = ResolveSprite(ctx, preOutlineTones, palette, light, buffer, cam, marks);
        byte[] baseSprite = hasSemantic
            ? ResolveSprite(ctx, baseTones, palette, light, buffer, cam, marks)
            : (byte[])finalSprite.Clone();

        RenderPassState state = new(ctx, look, palette, light, buffer, cam, marks);
        return PackRenderResult(state, preOutlineTones, baseSprite, finalSprite, tierOverride);
    }

    private HarnessRenderResult PackRenderResult(
        RenderPassState state,
        object tones,
        byte[] baseSprite,
        byte[] finalSprite,
        PfoTierData? tierOverride)
    {
        int width = (int)state.Context.ToneMapType.GetProperty("Width")!.GetValue(tones)!;
        int height = (int)state.Context.ToneMapType.GetProperty("Height")!.GetValue(tones)!;
        if (HasVisibleSemanticStage(tierOverride, "post_outline"))
        {
            _overrideApplier.ApplySemantic(state.Context, tones, state.Palette, tierOverride, "post_outline");
            finalSprite = ResolvePostOutlineOnly(state.Context, tones, state.Palette, state.Light, state.Buffer, state.Cam, state.Marks);
        }

        _overrideApplier.ApplyRgba(finalSprite, width, height, tierOverride);

        byte[] composite = BuildComposite(state.Context, state.Look, finalSprite, width, height);
        (byte[] toneRgba, byte[] toneGrid) = _encoder.EncodeToneMap(state.Context, tones);
        GBufferChannels gbuf = _encoder.EncodeGBuffer(state.Context, state.Buffer);
        FaceCheckDto faceCheck = AuditFaces(state.Context, state.Buffer, state.Cam, state.Marks);
        PfoAnchorData anchor = _encoder.ComputeAnchor(state.Context, finalSprite, width, height, state.Cam, faceCheck.Boxes);

        return new HarnessRenderResult
        {
            Width = width,
            Height = height,
            ToneGrid = toneGrid,
            PixelWorldSize = anchor.PixelWorldSize,
            Palette = _encoder.ExtractPalette(state.Context, state.Palette),
            Anchor = anchor,
            FaceCheck = faceCheck,
            LintFlags = _lintAnalyzer.Analyze(finalSprite, width, height, faceCheck.Boxes),
            Channels = BuildChannels(finalSprite, baseSprite, composite, toneRgba, gbuf),
        };
    }

    private Dictionary<string, byte[]> BuildChannels(
        byte[] finalSprite,
        byte[] baseSprite,
        byte[] composite,
        byte[] toneRgba,
        GBufferChannels gbuf) => new(StringComparer.OrdinalIgnoreCase)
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
    };

    private static (object Tris, object Marks, object Camera) PreparePoseAndCamera(
        HarnessPipelineContext ctx,
        object src,
        object rowCamera,
        string tier,
        int size,
        PfoProceduralTweaks? tweaks)
    {
        float phase = tweaks?.PosePhase ?? (float)src.GetType().GetProperty("Phase")!.GetValue(src)!;
        Delegate poseFn = (Delegate)src.GetType().GetProperty("Pose")!.GetValue(src)!;
        Delegate marksFn = (Delegate)src.GetType().GetProperty("Marks")!.GetValue(src)!;
        object tris = poseFn.DynamicInvoke(phase)!;
        object marks = marksFn.DynamicInvoke(phase)!;

        if (tweaks is not null && MathF.Abs(tweaks.ExtraYawDeg) > 0.001f)
        {
            (tris, marks) = ApplyExtraYaw(ctx, tris, marks, tweaks.ExtraYawDeg);
        }

        object camera = rowCamera;
        if (string.Equals(tier, "board", StringComparison.OrdinalIgnoreCase))
        {
            object points = ctx.MeshProtoType.GetMethod("Points")!.Invoke(null, [tris])!;
            object margins = ctx.LadderRowType.GetField("Margins")!.GetValue(null)!;
            camera = ctx.MeshProtoType.GetMethod("Fit")!.Invoke(null, [points, size, size, margins])!;
        }

        return (tris, marks, camera);
    }

    private static (object Tris, object Marks) ApplyExtraYaw(HarnessPipelineContext ctx, object tris, object marks, float extraYawDeg)
    {
        Matrix4x4 yaw = Matrix4x4.CreateRotationY(extraYawDeg * (MathF.PI / 180f));
        Type? sourceType = ctx.HarnessAssembly.GetType("Source", throwOnError: false);
        MethodInfo? turned = sourceType?.GetMethod("Turned", BindingFlags.NonPublic | BindingFlags.Static);
        object rotatedTris = turned is not null ? turned.Invoke(null, [tris, yaw])! : tris;

        Type markType = ctx.HarnessAssembly.GetType("PlacedMark", throwOnError: true)!;
        MethodInfo? moved = markType.GetMethod("Moved");
        IList oldMarks = (IList)marks;
        Type listType = typeof(List<>).MakeGenericType(markType);
        IList newMarks = (IList)Activator.CreateInstance(listType)!;
        foreach (object m in oldMarks)
        {
            newMarks.Add(moved is not null ? moved.Invoke(m, [yaw, 1f])! : m);
        }

        return (rotatedTris, newMarks);
    }

    private static object RasterizeGBuffer(
        HarnessPipelineContext ctx,
        object tris,
        object cam,
        object look,
        object light,
        bool ao)
    {
        Vector3 toKey = (Vector3)light.GetType().GetProperty("ToKey")!.GetValue(light)!;
        object shadow = Activator.CreateInstance(ctx.ShadowMapType, [tris, toKey, 640])!;
        object map = look.GetType().GetProperty("Map")!.GetValue(look)!;
        object palette = look.GetType().GetProperty("Palette")!.GetValue(look)!;
        MethodInfo? rasterWithPalette = ctx.MeshRasterType.GetMethod("RasterizeWithPalette");
        object buffer = rasterWithPalette is not null
            ? rasterWithPalette.Invoke(null, [tris, cam, map, shadow, 3, palette])!
            : ctx.MeshRasterType.GetMethod("Rasterize")!.Invoke(null, [tris, cam, map, shadow, 3])!;
        if (ao)
        {
            float pws = (float)ctx.OrthoCameraType.GetProperty("PixelWorldSize")!.GetValue(cam)!;
            MethodInfo? occWithPalette = ctx.MeshRasterType.GetMethod("ScreenOcclusionWithPalette");
            if (occWithPalette is not null)
            {
                occWithPalette.Invoke(null, [buffer, pws, palette]);
            }
            else
            {
                ctx.MeshRasterType.GetMethod("ScreenOcclusion")!.Invoke(null, [buffer, pws]);
            }
        }

        return buffer;
    }

    private static object BuildPreOutlineTones(
        HarnessPipelineContext ctx,
        object buffer,
        object palette,
        object light,
        object cam)
    {
        Vector3 forward = (Vector3)ctx.OrthoCameraType.GetProperty("Forward")!.GetValue(cam)!;
        float pws = (float)ctx.OrthoCameraType.GetProperty("PixelWorldSize")!.GetValue(cam)!;
        ConstructorInfo? fourArgShader = ctx.CelShaderType.GetConstructor([palette.GetType(), light.GetType(), typeof(Vector3), typeof(float)]);
        object shader = fourArgShader is not null
            ? fourArgShader.Invoke([palette, light, forward, pws * 7.5f])
            : Activator.CreateInstance(ctx.CelShaderType, [palette, light, forward])!;
        object tones = ctx.CelShaderType.GetMethod("Shade")!.Invoke(shader, [buffer])!;
        object edgePass = ctx.EdgeLinePassType.GetMethod("Standard")!.Invoke(null, [pws])!;
        MethodInfo edgeApply = ctx.EdgeLinePassType
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .First(m => m.Name == "Apply" && m.GetParameters().Length == 3);
        edgeApply.Invoke(edgePass, [buffer, tones, palette]);
        ctx.OrphanCleanupPassType.GetMethod("Apply")!.Invoke(null, [tones]);
        ctx.LineThinningPassType.GetMethod("Apply")!.Invoke(null, [tones, palette]);
        ctx.OrphanCleanupPassType.GetMethod("Apply")!.Invoke(null, [tones]);
        return tones;
    }

    private byte[] ResolveSprite(
        HarnessPipelineContext ctx,
        object tones,
        object palette,
        object light,
        object buffer,
        object cam,
        object marks)
    {
        object outline = Activator.CreateInstance(ctx.OutlinePassType, [palette])!;
        ctx.OutlinePassType.GetMethod("Apply")!.Invoke(outline, [tones]);
        object glow = Activator.CreateInstance(ctx.GlowPassType, [palette])!;
        ctx.GlowPassType.GetMethod("Apply")!.Invoke(glow, [tones]);
        ctx.FacePassType.GetMethod("Shade")!.Invoke(null, [tones, buffer, cam, marks]);
        return ResolvePostOutlineOnly(ctx, tones, palette, light, buffer, cam, marks);
    }

    private byte[] ResolvePostOutlineOnly(
        HarnessPipelineContext ctx,
        object tones,
        object palette,
        object light,
        object buffer,
        object cam,
        object marks)
    {
        object resolver = Activator.CreateInstance(ctx.ToneResolverType, [palette, light])!;
        object canvas = ctx.ToneResolverType.GetMethod("Resolve")!.Invoke(resolver, [tones])!;
        ctx.FacePassType.GetMethod("Ink")!.Invoke(null, [canvas, buffer, cam, marks]);
        return _encoder.ExtractCanvasRgba(ctx, canvas);
    }

    private static byte[] BuildComposite(
        HarnessPipelineContext ctx,
        object look,
        byte[] spriteRgba,
        int width,
        int height)
    {
        object backdrop = look.GetType().GetProperty("Backdrop")!.GetValue(look)!;
        object energy = look.GetType().GetProperty("Energy")!.GetValue(look)!;
        object emptySprite = Activator.CreateInstance(ctx.PixelCanvasType, [width, height])!;
        MethodInfo compose = ctx.PortraitComposerType
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .First(m => m.Name == "Compose" && m.GetParameters().Length == 3);
        object composed = compose.Invoke(null, [emptySprite, backdrop, energy])!;
        byte[] bg = (byte[])ctx.PixelCanvasType.GetMethod("ToRgbaBytes")!.Invoke(composed, null)!;
        BlendSpriteOver(bg, spriteRgba);
        return bg;
    }

    private static void BlendSpriteOver(byte[] dst, byte[] src)
    {
        for (int i = 0; i < src.Length; i += 4)
        {
            byte sa = src[i + 3];
            if (sa == 0)
            {
                continue;
            }

            if (sa == 255)
            {
                dst[i] = src[i];
                dst[i + 1] = src[i + 1];
                dst[i + 2] = src[i + 2];
                dst[i + 3] = 255;
                continue;
            }

            float a = sa / 255f;
            float inv = 1f - a;
            dst[i] = (byte)Math.Clamp((int)MathF.Round((src[i] * a) + (dst[i] * inv)), 0, 255);
            dst[i + 1] = (byte)Math.Clamp((int)MathF.Round((src[i + 1] * a) + (dst[i + 1] * inv)), 0, 255);
            dst[i + 2] = (byte)Math.Clamp((int)MathF.Round((src[i + 2] * a) + (dst[i + 2] * inv)), 0, 255);
            dst[i + 3] = 255;
        }
    }

    private static FaceCheckDto AuditFaces(HarnessPipelineContext ctx, object buffer, object cam, object marks)
    {
        IEnumerable landings = (IEnumerable)ctx.FacePassType.GetMethod("Audit")!.Invoke(null, [buffer, cam, marks])!;
        List<FaceBoxDto> boxes = [];
        int landedTotal = 0;
        int inksTotal = 0;
        int droppedTotal = 0;
        List<string> rawParts = [];

        foreach (object landing in landings)
        {
            FaceBoxDto box = ReadFaceBox(landing, out string summary);
            boxes.Add(box);
            landedTotal += box.Landed;
            inksTotal += box.Inks;
            droppedTotal += box.Dropped.Count;
            rawParts.Add(summary);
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

    private static FaceBoxDto ReadFaceBox(object landing, out string summary)
    {
        Type t = landing.GetType();
        int x = (int)t.GetProperty("X")!.GetValue(landing)!;
        int y = (int)t.GetProperty("Y")!.GetValue(landing)!;
        int w = (int)t.GetProperty("Width")!.GetValue(landing)!;
        int h = (int)t.GetProperty("Height")!.GetValue(landing)!;
        int landed = (int)t.GetProperty("Landed")!.GetValue(landing)!;
        int inks = (int)t.GetProperty("Inks")!.GetValue(landing)!;
        IEnumerable droppedRaw = (IEnumerable)t.GetProperty("Dropped")!.GetValue(landing)!;

        List<int[]> dropped = [];
        foreach (object pt in droppedRaw)
        {
            Type ptType = pt.GetType();
            int px = (int)ptType.GetField("Item1")!.GetValue(pt)!;
            int py = (int)ptType.GetField("Item2")!.GetValue(pt)!;
            dropped.Add([px, py]);
        }

        summary = $"{landed}/{inks}@{x},{y},{w}x{h}";
        return new FaceBoxDto { X = x, Y = y, W = w, H = h, Landed = landed, Inks = inks, Dropped = dropped };
    }

    private static object CloneToneMap(HarnessPipelineContext ctx, object toneMap) =>
        ctx.ToneMapType.GetMethod("Clone")!.Invoke(toneMap, null)!;

    private static bool HasVisibleSemanticLayers(PfoTierData? tierOverride) =>
        tierOverride is not null && tierOverride.SemanticLayers.Any(l => l.Visible && l.Ops.Count > 0);

    private static bool HasVisibleSemanticStage(PfoTierData? tierOverride, string stage) =>
        tierOverride is not null &&
        tierOverride.SemanticLayers.Any(l => l.Visible && l.Ops.Count > 0 && string.Equals(l.Stage, stage, StringComparison.OrdinalIgnoreCase));

    private static int ResolveTierIndex(string tier) => tier.ToLowerInvariant() switch
    {
        "elite" => 1,
        "champion" => 2,
        _ => 0,
    };

    private sealed record RenderPassState(
        HarnessPipelineContext Context,
        object Look,
        object Palette,
        object Light,
        object Buffer,
        object Cam,
        object Marks);
}
