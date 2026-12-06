using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;
using UnitForge.Harness;

/// <summary>One authored unit entry parsed from <c>art/unitforge/units.txt</c>.</summary>
public sealed record UnitEntry(string UnitId, string Spec);

/// <summary>Axis-aligned tight bounding box of non-transparent sprite pixels in canvas pixel coordinates.</summary>
public readonly record struct SilhouetteBbox(int X, int Y, int Width, int Height);

/// <summary>Per-slot color and finish override passed to <see cref="UnitForgeApi"/>.</summary>
public sealed record PaletteOverrideSpec(string Hex, string Finish = "Satin");

/// <summary>Live procedural render tweaks applied uniformly across Studio previews and exports.</summary>
public sealed record ProceduralTweaks(
    float ExtraYawDeg = 0f,
    float? PosePhase = null,
    string? LightMood = null,
    IReadOnlyDictionary<string, PaletteOverrideSpec>? PaletteOverrides = null);

/// <summary>Flat semantic override layer payload constructed directly without JSON re-serialization.</summary>
public sealed record SemanticLayerInput(
    string Id,
    string Name,
    string Stage,
    bool Visible,
    bool Locked,
    int[] Xs,
    int[] Ys,
    string[] Ops,
    string?[] Kinds,
    string?[] Materials,
    int[] Tones,
    int[] ToneDeltas);

/// <summary>Flat RGBA override layer payload constructed directly without JSON re-serialization.</summary>
public sealed record RgbaLayerInput(
    string Id,
    string Name,
    bool Visible,
    bool Locked,
    float Opacity,
    string BlendMode,
    int[] Xs,
    int[] Ys,
    uint[] PackedRgba);

/// <summary>Anchor metadata captured alongside a studio render for drift detection and alignment.</summary>
public sealed record StudioAnchorInfo(
    SilhouetteBbox SilhouetteBbox,
    (int X, int Y)? FaceCenterPx,
    float PixelWorldSize,
    Vector3 CameraTarget);

/// <summary>Complete in-process studio render output including sprite, 96px board preview, pre-encoded diagnostics, and anchors.</summary>
public sealed record StudioRenderFrame(
    string UnitId,
    string Spec,
    Tier Tier,
    PixelCanvas Sprite,
    PixelCanvas Composite,
    PixelCanvas? BoardComposite,
    PixelCanvas? BoardSprite,
    ToneMap Tones,
    GBuffer Buffer,
    ScenePalette Palette,
    OrthoCamera Camera,
    OrthoCamera? BoardCamera,
    FaceLanding[] Faces,
    StudioAnchorInfo Anchor,
    byte[] SpriteRgba,
    byte[] BaseSpriteRgba,
    byte[] CompositeRgba,
    byte[] CutoutRgba,
    byte[]? BoardSpriteRgba,
    byte[]? BoardCompositeRgba,
    byte[] ToneRgba,
    byte[] ToneGrid,
    byte[] MaterialRgba,
    byte[] GroupRgba,
    byte[] NormalRgba,
    byte[] DepthRgba,
    byte[] OcclusionRgba,
    byte[] ShadowRgba,
    StudioPaletteRamp[] PaletteRamps,
    StudioFaceBox[] FaceBoxes);

/// <summary>Baked Godot game asset bundle: the three opaque tier tokens, the three transparent tier cutouts, and the wide card strip.</summary>
public sealed record GodotUnitPack(
    PixelCanvas StandardToken,
    PixelCanvas EliteToken,
    PixelCanvas ChampionToken,
    PixelCanvas WideStrip,
    PixelCanvas StandardCutout,
    PixelCanvas EliteCutout,
    PixelCanvas ChampionCutout);

/// <summary>Public in-process entry point for PixelForge Studio hosting <c>Harness.dll</c> directly.</summary>
public static class UnitForgeApi
{
    private const int StripWidth = 320;
    private const int StripHeight = 160;

    /// <summary>Parses <c>art/unitforge/units.txt</c> into ordered <see cref="UnitEntry"/> records.</summary>
    public static IReadOnlyList<UnitEntry> ListUnits(string? unitsTxtPath = null)
    {
        string path = ResolveUnitsTxtPath(unitsTxtPath);
        if (!File.Exists(path))
        {
            return [];
        }

        var entries = new List<UnitEntry>();
        foreach (string rawLine in File.ReadAllLines(path))
        {
            string line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            if (TryExtractUnitId(line, out string unitId))
            {
                entries.Add(new UnitEntry(unitId, line));
            }
        }

        return entries;
    }

    /// <summary>Builds a tier's <see cref="PaintedOverrides"/> from in-memory layer inputs, painted on a canvas of the given size.</summary>
    public static PaintedOverrides BuildOverrideSet(
        int canvasWidth,
        int canvasHeight,
        SemanticLayerInput[] semanticLayers,
        RgbaLayerInput[] rgbaLayers)
    {
        var semBuilder = ImmutableArray.CreateBuilder<SemanticOverrideLayer>(semanticLayers.Length);
        foreach (SemanticLayerInput layer in semanticLayers)
        {
            semBuilder.Add(ConvertSemanticLayer(layer));
        }

        var rgbaBuilder = ImmutableArray.CreateBuilder<RgbaOverrideLayer>(rgbaLayers.Length);
        foreach (RgbaLayerInput layer in rgbaLayers)
        {
            rgbaBuilder.Add(ConvertRgbaLayer(layer));
        }

        return new PaintedOverrides(canvasWidth, canvasHeight, new PixelOverrideSet(semBuilder.ToImmutable(), rgbaBuilder.ToImmutable()));
    }

    /// <summary>
    /// Renders one unit tier on the render its token is baked from, plus its board preview when asked, with optional tweaks
    /// and non-destructive overrides. The board tier renders the board preview alone, framed on its own camera.
    /// </summary>
    public static StudioRenderFrame RenderStudioFrame(
        string unitId,
        string spec,
        Tier tier,
        PaintedOverrides? overrides,
        ProceduralTweaks? tweaks,
        PaintedOverrides? boardOverrides,
        bool includeBoard,
        bool isBoardTier,
        string? unitsTxtPath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitId);

        string resolvedSpec = ResolveBaseSpec(unitId, spec, unitsTxtPath);
        Source baseSrc = LadderRow.TiersOf(resolvedSpec)[(int)tier];
        (Source src, List<MeshTri> tris, List<PlacedMark> marks, LightRig light) = PrepareTweakState(baseSrc, tweaks);

        TierRender main = isBoardTier
            ? TierRender.ForBoard(unitId, src, tris, marks, light, overrides)
            : TierRender.ForToken(unitId, tier, src, tris, marks, light, overrides);
        TierRender? board = includeBoard && !isBoardTier
            ? TierRender.ForBoard(unitId, src, tris, marks, light, boardOverrides)
            : null;

        byte[] spriteRgba = main.Sprite.ToRgbaBytes();
        byte[] cutoutRgba = StudioDiagnostics.BuildCutout(spriteRgba);
        (byte[] toneRgba, byte[] toneGrid) = StudioDiagnostics.EncodeToneMap(main.Tones);
        (byte[] mat, byte[] grp, byte[] nrm, byte[] dep, byte[] occ, byte[] shd) = StudioDiagnostics.EncodeGBuffer(main.Buffer);

        return new StudioRenderFrame(
            unitId,
            resolvedSpec,
            tier,
            main.Sprite,
            main.Composite,
            board?.Composite,
            board?.Sprite,
            main.Tones,
            main.Buffer,
            src.Look.Palette,
            main.Camera,
            board?.Camera,
            main.Faces,
            BuildAnchorInfo(main.Sprite, main.Camera, main.Faces),
            spriteRgba,
            main.BaseSprite.ToRgbaBytes(),
            main.Composite.ToRgbaBytes(),
            cutoutRgba,
            board?.Sprite.ToRgbaBytes(),
            board?.Composite.ToRgbaBytes(),
            toneRgba,
            toneGrid,
            mat,
            grp,
            nrm,
            dep,
            occ,
            shd,
            StudioDiagnostics.ExtractPalette(src.Look.Palette),
            StudioDiagnostics.BuildFaceBoxes(main.Faces));
    }

    /// <summary>Renders the three opaque tier tokens and transparent tier cutouts, each fitted to its own pose, plus the wide card strip made from the standard sprite.</summary>
    public static GodotUnitPack RenderGodotPack(
        string unitId,
        string spec,
        PaintedOverrides? standardOverride,
        PaintedOverrides? eliteOverride,
        PaintedOverrides? championOverride,
        ProceduralTweaks? tweaks,
        string? unitsTxtPath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitId);

        IReadOnlyList<Source> tiers = LadderRow.TiersOf(ResolveBaseSpec(unitId, spec, unitsTxtPath));
        (TierRender standard, Source standardSrc) = RenderPackTier(unitId, Tier.Standard, tiers, standardOverride, tweaks);
        (TierRender elite, _) = RenderPackTier(unitId, Tier.Elite, tiers, eliteOverride, tweaks);
        (TierRender champion, _) = RenderPackTier(unitId, Tier.Champion, tiers, championOverride, tweaks);
        PixelCanvas strip = ComposeWideStrip(standard.Sprite, standardSrc.Look.Backdrop, standardSrc.Look.Energy);

        return new GodotUnitPack(
            standard.Composite,
            elite.Composite,
            champion.Composite,
            strip,
            standard.Sprite,
            elite.Sprite,
            champion.Sprite);
    }

    /// <summary>Composes a wide card banner with upper-body head framing on the unit's faction halo backdrop.</summary>
    public static PixelCanvas ComposeWideStrip(PixelCanvas sprite, Rgb backdrop, Rgb energy)
    {
        ArgumentNullException.ThrowIfNull(sprite);
        PixelCanvas fitted = sprite.Width > TokenFraming.Size ? DownsampleForStrip(sprite, TokenFraming.Size) : sprite;
        PixelCanvas strip = PortraitComposer.Compose(new PixelCanvas(StripWidth, StripHeight), backdrop, energy);
        SilhouetteBbox bbox = ComputeSilhouetteBbox(fitted);
        if (bbox.Width > 0 && bbox.Height > 0)
        {
            int centerX = bbox.X + (bbox.Width / 2);
            int dstX = (StripWidth / 2) - centerX;
            int idealTop = bbox.Height <= StripHeight - 8 ? (StripHeight - bbox.Height) / 2 : 8;
            int dstY = idealTop - bbox.Y;
            strip.Blit(fitted, dstX, dstY);
        }

        return strip;
    }

    private static PixelCanvas DownsampleForStrip(PixelCanvas sprite, int targetSize)
    {
        int step = Math.Max(1, sprite.Width / targetSize);
        int w = sprite.Width / step;
        int h = sprite.Height / step;
        var scaled = new PixelCanvas(w, h);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                scaled[x, y] = sprite[x * step, y * step];
            }
        }

        return scaled;
    }

    private static (TierRender Render, Source Src) RenderPackTier(
        string unitId,
        Tier tier,
        IReadOnlyList<Source> tiers,
        PaintedOverrides? overrides,
        ProceduralTweaks? tweaks)
    {
        (Source src, List<MeshTri> tris, List<PlacedMark> marks, LightRig light) = PrepareTweakState(tiers[(int)tier], tweaks);
        return (TierRender.ForToken(unitId, tier, src, tris, marks, light, overrides), src);
    }

    private static (Source Src, List<MeshTri> Tris, List<PlacedMark> Marks, LightRig Light) PrepareTweakState(
        Source baseSrc,
        ProceduralTweaks? tweaks)
    {
        float phase = tweaks?.PosePhase ?? baseSrc.Phase;
        List<MeshTri> tris = baseSrc.Pose(phase);
        List<PlacedMark> marks = baseSrc.Marks(phase);

        if (tweaks is not null && MathF.Abs(tweaks.ExtraYawDeg) > 0.001f)
        {
            Matrix4x4 yaw = Matrix4x4.CreateRotationY(tweaks.ExtraYawDeg * (MathF.PI / 180f));
            tris = Source.Turned(tris, yaw);
            marks = [.. marks.Select(m => m.Moved(yaw))];
        }

        MeshProto.Look look = ApplyPaletteOverrides(baseSrc.Look, tweaks?.PaletteOverrides);
        LightRig light = CreateLightRig(tweaks?.LightMood);
        return (baseSrc with { Look = look }, tris, marks, light);
    }

    private static MeshProto.Look ApplyPaletteOverrides(
        MeshProto.Look look,
        IReadOnlyDictionary<string, PaletteOverrideSpec>? paletteOverrides)
    {
        if (paletteOverrides is null || paletteOverrides.Count == 0)
        {
            return look;
        }

        var styles = new Dictionary<MaterialSlot, SurfaceStyle>();
        foreach (MaterialSlot slot in Enum.GetValues<MaterialSlot>())
        {
            if (look.Palette.TryGet(slot, out SurfaceStyle style))
            {
                styles[slot] = style;
            }
        }

        foreach ((string slotName, PaletteOverrideSpec ov) in paletteOverrides)
        {
            if (!Enum.TryParse<MaterialSlot>(slotName, ignoreCase: true, out MaterialSlot slot))
            {
                continue;
            }

            Rgb rgb = Rgb.FromHex(ov.Hex);
            SurfaceStyle nextStyle = (ov.Finish ?? "Satin").Trim().ToLowerInvariant() switch
            {
                "matte" => SurfaceStyle.Matte(rgb),
                "metal" => SurfaceStyle.Metal(rgb),
                "glow" => SurfaceStyle.Glow(rgb),
                _ => SurfaceStyle.Satin(rgb),
            };
            styles[slot] = nextStyle;
        }

        return look with { Palette = new ScenePalette(styles, look.Palette.Ink) };
    }

    private static LightRig CreateLightRig(string? lightMood)
    {
        Rgb rim = Rgb.FromHex("#d9cfc2");
        string mood = (lightMood ?? "Portrait").Trim();
        if (string.Equals(mood, "Dramatic", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(mood, "DramaticRim", StringComparison.OrdinalIgnoreCase))
        {
            return LightRig.DramaticRim(rim);
        }

        if (string.Equals(mood, "Flat", StringComparison.OrdinalIgnoreCase))
        {
            return new LightRig(
                Vector3.Normalize(new Vector3(-0.35f, 0.85f, 0.75f)),
                Vector3.Normalize(new Vector3(0.85f, 0.35f, -0.65f)),
                rim,
                0.78f);
        }

        if (string.Equals(mood, "ForgeUnderlight", StringComparison.OrdinalIgnoreCase))
        {
            return LightRig.ForgeUnderlight(rim);
        }

        if (string.Equals(mood, "ZenithHero", StringComparison.OrdinalIgnoreCase))
        {
            return LightRig.ZenithHero(rim);
        }

        return LightRig.Portrait(rim);
    }

    private static SemanticOverrideLayer ConvertSemanticLayer(SemanticLayerInput input)
    {
        OverrideStage stage = string.Equals(input.Stage, "post_outline", StringComparison.OrdinalIgnoreCase)
            ? OverrideStage.PostOutline
            : OverrideStage.PreOutline;

        int count = input.Xs.Length;
        var ops = ImmutableArray.CreateBuilder<SemanticOverrideOp>(count);
        for (int i = 0; i < count; i++)
        {
            string kind = (input.Ops[i] ?? "set").Trim().ToLowerInvariant();
            if (kind == "erase")
            {
                ops.Add(SemanticOverrideOp.Erase(input.Xs[i], input.Ys[i]));
            }
            else if (kind == "delta")
            {
                ops.Add(SemanticOverrideOp.Delta(input.Xs[i], input.Ys[i], input.ToneDeltas[i]));
            }
            else
            {
                ToneKind toneKind = Enum.TryParse<ToneKind>(input.Kinds[i], ignoreCase: true, out ToneKind tk) ? tk : ToneKind.Surface;
                MaterialSlot mat = Enum.TryParse<MaterialSlot>(input.Materials[i], ignoreCase: true, out MaterialSlot ms) ? ms : MaterialSlot.None;
                ops.Add(SemanticOverrideOp.Set(input.Xs[i], input.Ys[i], toneKind, mat, input.Tones[i]));
            }
        }

        return new SemanticOverrideLayer(input.Id, input.Name, stage, input.Visible, input.Locked, ops.ToImmutable());
    }

    private static RgbaOverrideLayer ConvertRgbaLayer(RgbaLayerInput input)
    {
        RgbaBlendMode blendMode = ParseBlendMode(input.BlendMode);
        int count = input.Xs.Length;
        var pixels = ImmutableArray.CreateBuilder<RgbaOverridePixel>(count);
        for (int i = 0; i < count; i++)
        {
            uint packed = input.PackedRgba[i];
            var color = new Rgba32(
                (byte)(packed & 0xFFu),
                (byte)((packed >> 8) & 0xFFu),
                (byte)((packed >> 16) & 0xFFu),
                (byte)((packed >> 24) & 0xFFu));
            pixels.Add(new RgbaOverridePixel(input.Xs[i], input.Ys[i], color));
        }

        return new RgbaOverrideLayer(input.Id, input.Name, input.Visible, input.Locked, input.Opacity, blendMode, pixels.ToImmutable());
    }

    private static RgbaBlendMode ParseBlendMode(string raw) => raw switch
    {
        "normal" => RgbaBlendMode.Normal,
        "multiply" => RgbaBlendMode.Multiply,
        "add" => RgbaBlendMode.Add,
        _ => throw new InvalidDataException($"Unknown RGBA blendMode '{raw}'."),
    };

    private static StudioAnchorInfo BuildAnchorInfo(PixelCanvas sprite, OrthoCamera cam, FaceLanding[] faces)
    {
        SilhouetteBbox bbox = ComputeSilhouetteBbox(sprite);
        (int X, int Y)? faceCenter = faces.Length > 0
            ? (faces[0].X + (faces[0].Width / 2), faces[0].Y + (faces[0].Height / 2))
            : null;
        return new StudioAnchorInfo(bbox, faceCenter, cam.PixelWorldSize, cam.Target);
    }

    private static SilhouetteBbox ComputeSilhouetteBbox(PixelCanvas sprite)
    {
        int minX = sprite.Width;
        int minY = sprite.Height;
        int maxX = -1;
        int maxY = -1;
        for (int y = 0; y < sprite.Height; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                if (sprite[x, y].A == 0)
                {
                    continue;
                }

                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }
        }

        return maxX >= minX && maxY >= minY
            ? new SilhouetteBbox(minX, minY, maxX - minX + 1, maxY - minY + 1)
            : new SilhouetteBbox(0, 0, 0, 0);
    }

    private static string ResolveUnitsTxtPath(string? unitsTxtPath) =>
        HarnessPaths.ResolveUnitForgePath(unitsTxtPath, Path.Combine("..", "units.txt"), "units.txt");

    private static string ResolveBaseSpec(string unitId, string spec, string? unitsTxtPath)
    {
        if (string.IsNullOrWhiteSpace(spec))
        {
            foreach (UnitEntry entry in ListUnits(unitsTxtPath))
            {
                if (string.Equals(entry.UnitId, unitId, StringComparison.OrdinalIgnoreCase))
                {
                    return entry.Spec;
                }
            }

            return $"u:{unitId}:Sword_Idle:0.3";
        }

        if (!spec.StartsWith("u:", StringComparison.Ordinal))
        {
            return spec;
        }

        string[] parts = spec.Split(':');
        int at = parts[1].IndexOf('@');
        if (at >= 0)
        {
            parts[1] = parts[1][..at];
        }

        return string.Join(':', parts);
    }

    private static bool TryExtractUnitId(string spec, out string unitId)
    {
        unitId = "";
        if (!spec.StartsWith("u:", StringComparison.Ordinal))
        {
            return false;
        }

        string[] parts = spec.Split(':');
        if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
        {
            return false;
        }

        int at = parts[1].IndexOf('@');
        unitId = at >= 0 ? parts[1][..at] : parts[1];
        return unitId.Length > 0;
    }
}
