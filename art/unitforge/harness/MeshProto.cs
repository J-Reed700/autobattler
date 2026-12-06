using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;
using SharpGLTF.Geometry.VertexTypes;
using SharpGLTF.Schema2;

/// <summary>One posed triangle: world positions, authored normals, swatch colour, and optional part group id.</summary>
public sealed record MeshTri(Vector3 A, Vector3 B, Vector3 C, Vector3 NA, Vector3 NB, Vector3 NC, Rgba32 Swatch, int GroupId = 0);

/// <summary>One render request: model, clip, phase in [0,1), and authored options (recolours, glows, hidden gear).</summary>
public sealed record MeshSpec(string Path, string Anim, float Phase, Dictionary<string, string> Opts)
{
    public static MeshSpec Parse(string text)
    {
        string[] p = text.Split('|');
        var opts = new Dictionary<string, string>();
        foreach (string kv in (p.Length > 3 ? p[3] : "").Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            int i = kv.IndexOf('=');
            if (i < 0) opts[kv] = ""; else opts[kv[..i]] = kv[(i + 1)..];
        }
        return new MeshSpec(p[0], p[1], float.Parse(p[2]), opts);
    }
}

/// <summary>Prototype: human-made glTF characters through PixelForge's own shading and pixel passes.</summary>
public static class MeshProto
{
    private static MaterialSlot[] Slots =>
    [
        MaterialSlot.Armor, MaterialSlot.Plate, MaterialSlot.Trim, MaterialSlot.Cloth, MaterialSlot.Gunmetal, MaterialSlot.Bone,
        MaterialSlot.Hide, MaterialSlot.Energy, MaterialSlot.Crystal, MaterialSlot.Plinth, MaterialSlot.PlinthTrim, MaterialSlot.Stone,
        MaterialSlot.Gold, MaterialSlot.Lava, MaterialSlot.Wood, MaterialSlot.Skin, MaterialSlot.Hair,
    ];

    public static readonly Rgba32 GlowKey = new(1, 254, 253, 255);

    public static List<MeshTri> Load(MeshSpec spec) => Load(spec.Path, spec.Anim, spec.Phase, spec.Opts);

    public static List<MeshTri> Load(string path, string anim, float phase, Dictionary<string, string>? opts = null)
    {
        opts ??= [];
        ModelRoot model = ModelRoot.Load(path);
        if (opts.TryGetValue("hide", out string? hide))
        {
            string[] hidden = hide.Split(',');
            foreach (Node n in model.LogicalNodes) if (n.Mesh is not null && hidden.Contains(n.Name)) n.Mesh = null;
        }
        (int C, int R)? tiles = opts.TryGetValue("tiles", out string? t) ? (int.Parse(t.Split('x')[0]), int.Parse(t.Split('x')[1])) : null;
        Animation? clip = anim == "-" ? null : model.LogicalAnimations.First(a => a.Name == anim || a.Name.EndsWith("|" + anim));
        float time = clip is null ? 0f : clip.Duration * phase;
        var textures = new Dictionary<int, PixelCanvas?>();
        var tris = new List<MeshTri>();
        foreach (var e in model.DefaultScene.EvaluateTriangles<VertexPositionNormal, VertexTexture1>(null, clip, time))
        {
            PixelCanvas? tex = TextureOf(e.Material, textures);
            Vector2 uv = (e.A.Material.TexCoord + e.B.Material.TexCoord + e.C.Material.TexCoord) / 3f;
            Rgba32 swatch = tex is null ? (e.Material.Name.Contains("Glow") ? GlowKey : new Rgba32(200, 200, 200, 255))
                : tiles is null ? Sample(tex, uv) : TileColor(tex, uv, tiles.Value);
            tris.Add(new MeshTri(e.A.Geometry.Position, e.B.Geometry.Position, e.C.Geometry.Position,
                e.A.Geometry.Normal, e.B.Geometry.Normal, e.C.Geometry.Normal, swatch));
        }
        return tris;
    }

    public static string[] Clips(string path) => ModelRoot.Load(path).LogicalAnimations.Select(a => a.Name).ToArray();

    private static PixelCanvas? TextureOf(Material material, Dictionary<int, PixelCanvas?> cache)
    {
        if (cache.TryGetValue(material.LogicalIndex, out PixelCanvas? hit)) return hit;
        var image = material.FindChannel("BaseColor")?.Texture?.PrimaryImage;
        PixelCanvas? tex = image is null ? null : PngDecoder.Decode(image.Content.Content.ToArray());
        cache[material.LogicalIndex] = tex;
        return tex;
    }

    /// <summary>Gradient-tile atlases (one material per tile): the tile's upper-middle colour stands for the whole tile.</summary>
    private static Rgba32 TileColor(PixelCanvas tex, Vector2 uv, (int C, int R) grid)
    {
        float u = uv.X - MathF.Floor(uv.X), v = uv.Y - MathF.Floor(uv.Y);
        int tx = Math.Clamp((int)(u * grid.C), 0, grid.C - 1), ty = Math.Clamp((int)(v * grid.R), 0, grid.R - 1);
        int x = (int)((tx + 0.3f) * tex.Width / grid.C), y = (int)((ty + 0.22f) * tex.Height / grid.R);
        return tex[x, y] with { A = 255 };
    }

    private static Rgba32 Sample(PixelCanvas tex, Vector2 uv)
    {
        float u = uv.X - MathF.Floor(uv.X), v = uv.Y - MathF.Floor(uv.Y);
        int x = Math.Clamp((int)(u * tex.Width), 0, tex.Width - 1), y = Math.Clamp((int)(v * tex.Height), 0, tex.Height - 1);
        Rgba32 c = tex[x, y];
        return c with { A = 255 };
    }

    /// <summary>Swatch-to-material map: authored overrides first (recolours, glows), every other swatch keeps its own colour.</summary>
    public sealed record Look(Dictionary<Rgba32, MaterialSlot> Map, ScenePalette Palette, Rgb Backdrop, Rgb Energy);

    public static Look BuildLook(IEnumerable<MeshTri> tris, MeshSpec spec) =>
        BuildLook(tris, string.Join(';', spec.Opts.Where(kv => kv.Key is "faction" or "glow" || kv.Key.StartsWith('#')).Select(kv => $"{kv.Key}={kv.Value}")));

    public static Look BuildLook(IEnumerable<MeshTri> tris, string spec)
    {
        var overrides = new Dictionary<Rgba32, string>();
        var glows = new HashSet<Rgba32>();
        UnitFaction? faction = null;
        foreach (string part in spec.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] kv = part.Split('=');
            if (kv[0] == "faction") faction = Enum.Parse<UnitFaction>(kv[1]);
            else if (kv[0] == "glow") foreach (string h in kv[1].Split(',')) glows.Add(Hex(h));
            else overrides[Hex(kv[0])] = kv[1];
        }
        FactionLook look = FactionLook.For(faction ?? UnitFaction.Aegis);
        var styles = new Dictionary<MaterialSlot, SurfaceStyle>();
        if (faction is not null)
        {
            foreach (var (slot, style) in FactionStyles(look)) styles[slot] = style;
        }
        var map = new Dictionary<Rgba32, MaterialSlot>();
        foreach (var (swatch, target) in overrides)
        {
            map[swatch] = Enum.Parse<MaterialSlot>(target);
        }
        map[GlowKey] = MaterialSlot.Energy;
        if (!styles.ContainsKey(MaterialSlot.Energy)) styles[MaterialSlot.Energy] = SurfaceStyle.Glow(look.Energy);
        var used = new HashSet<MaterialSlot>(map.Values);
        foreach (Rgba32 swatch in tris.GroupBy(t => t.Swatch).OrderByDescending(g => g.Count()).Select(g => g.Key))
        {
            if (map.ContainsKey(swatch)) continue;
            Rgb c = new(swatch.R / 255f, swatch.G / 255f, swatch.B / 255f);
            MaterialSlot[] free = Slots.Where(s => !used.Contains(s)).ToArray();
            if (free.Length == 0)
            {
                map[swatch] = map.Where(kv => kv.Key != GlowKey).MinBy(kv => Distance(kv.Key, swatch)).Value;
                continue;
            }
            MaterialSlot slot = free[0];
            used.Add(slot);
            map[swatch] = slot;
            styles[slot] = glows.Contains(swatch) ? SurfaceStyle.Glow(c) : SurfaceStyle.Satin(c);
        }
        return new Look(map, new ScenePalette(styles, Rgb.FromHex("#0c0a14").Lerp(look.Backdrop, 0.3f)), look.Backdrop, look.Energy);
    }

    private static IReadOnlyDictionary<MaterialSlot, SurfaceStyle> FactionStyles(FactionLook look)
    {
        var p = UnitPaletteFactory.Create(look);
        var d = new Dictionary<MaterialSlot, SurfaceStyle>();
        foreach (MaterialSlot s in new[] { MaterialSlot.Armor, MaterialSlot.Plate, MaterialSlot.Trim, MaterialSlot.Cloth, MaterialSlot.Gunmetal, MaterialSlot.Bone, MaterialSlot.Energy, MaterialSlot.Crystal })
        {
            d[s] = p[s];
        }
        return d;
    }

    private static int Distance(Rgba32 a, Rgba32 b) => Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B);

    private static Rgba32 Hex(string h)
    {
        Rgba32 c = Rgb.FromHex(h).ToRgba32();
        return c;
    }

    public static OrthoCamera Fit(IEnumerable<Vector3> points, int width, int height, FrameMargins m)
    {
        CameraAngle angle = CameraAngle.ThreeQuarter;
        var probe = new OrthoCamera(Vector3.Zero, angle.YawDegrees, angle.PitchDegrees, 1f, width, height);
        float minU = float.MaxValue, maxU = float.MinValue, minV = float.MaxValue, maxV = float.MinValue, minF = float.MaxValue, maxF = float.MinValue;
        foreach (Vector3 p in points)
        {
            float u = Vector3.Dot(p, probe.Right), v = Vector3.Dot(p, probe.Up), f = Vector3.Dot(p, probe.Forward);
            minU = MathF.Min(minU, u); maxU = MathF.Max(maxU, u);
            minV = MathF.Min(minV, v); maxV = MathF.Max(maxV, v);
            minF = MathF.Min(minF, f); maxF = MathF.Max(maxF, f);
        }
        float s = MathF.Max((maxU - minU) / (width - m.Left - m.Right), (maxV - minV) / (height - m.Top - m.Bottom));
        float uT = ((minU + maxU) * 0.5f) - ((m.Left - m.Right) * 0.5f * s);
        float vT = ((minV + maxV) * 0.5f) + ((m.Top - m.Bottom) * 0.5f * s);
        Vector3 target = (probe.Right * uT) + (probe.Up * vT) + (probe.Forward * ((minF + maxF) * 0.5f));
        return new OrthoCamera(target, angle.YawDegrees, angle.PitchDegrees, s, width, height);
    }

    public static IEnumerable<Vector3> Points(IEnumerable<MeshTri> tris) => tris.SelectMany(t => new[] { t.A, t.B, t.C });

    /// <summary>Full shading + optional non-destructive override render returning only the final sprite canvas.</summary>
    public static PixelCanvas Render(
        List<MeshTri> tris,
        OrthoCamera camera,
        Look look,
        bool ao,
        IReadOnlyList<PlacedMark>? marks = null,
        PixelOverrideSet? overrides = null,
        LightRig? lightOverride = null) =>
        RenderCore(tris, camera, look, ao, marks, overrides, auditFaces: false, captureBase: false, lightOverride).Sprite;

    /// <summary>Full shading + optional override render returning sprite, ToneMap, GBuffer, aligned camera, and face landings.</summary>
    public static (PixelCanvas Sprite, ToneMap Tones, GBuffer Buffer, OrthoCamera Camera, FaceLanding[] Faces) RenderDetailed(
        List<MeshTri> tris,
        OrthoCamera camera,
        Look look,
        bool ao,
        IReadOnlyList<PlacedMark>? marks = null,
        PixelOverrideSet? overrides = null,
        LightRig? lightOverride = null)
    {
        var r = RenderCore(tris, camera, look, ao, marks, overrides, auditFaces: true, captureBase: false, lightOverride);
        return (r.Sprite, r.Tones, r.Buffer, r.Camera, r.Faces);
    }

    /// <summary>Full shading + optional override render returning both final and un-overridden base sprites.</summary>
    public static (PixelCanvas Sprite, PixelCanvas BaseSprite, ToneMap Tones, GBuffer Buffer, OrthoCamera Camera, FaceLanding[] Faces) RenderDetailedWithBase(
        List<MeshTri> tris,
        OrthoCamera camera,
        Look look,
        bool ao,
        IReadOnlyList<PlacedMark>? marks = null,
        PixelOverrideSet? overrides = null,
        LightRig? lightOverride = null) =>
        RenderCore(tris, camera, look, ao, marks, overrides, auditFaces: true, captureBase: true, lightOverride);

    private static (PixelCanvas Sprite, PixelCanvas BaseSprite, ToneMap Tones, GBuffer Buffer, OrthoCamera Camera, FaceLanding[] Faces) RenderCore(
        List<MeshTri> tris,
        OrthoCamera camera,
        Look look,
        bool ao,
        IReadOnlyList<PlacedMark>? marks,
        PixelOverrideSet? overrides,
        bool auditFaces,
        bool captureBase,
        LightRig? lightOverride)
    {
        marks ??= [];
        var (cam, light, buffer) = Frame(tris, camera, look, marks, lightOverride);
        if (ao) MeshRaster.ScreenOcclusionWithPalette(buffer, cam.PixelWorldSize, look.Palette);
        ToneMap tones = new CelShader(look.Palette, light, cam.Forward, cam.PixelWorldSize * 7.5f).Shade(buffer);
        SurfaceCleanupPass.RestrainNoisyRimAndGlint(buffer, tones, cam.PixelWorldSize);
        ToneMap preEdge = tones.Clone();
        EdgeLinePass.Standard(cam.PixelWorldSize).Apply(buffer, tones, look.Palette);
        OrphanCleanupPass.Apply(tones);
        LineThinningPass.Apply(tones, look.Palette);
        OrphanCleanupPass.Apply(tones);
        SurfaceCleanupPass.ProtectCleanSurfacesPostEdge(buffer, tones, preEdge, cam.PixelWorldSize);
        SurfaceCleanupPass.CleanArtifactsAndPinholes(buffer, tones, preEdge, look.Palette, cam.PixelWorldSize);

        bool hasPreSemantic = overrides is { IsEmpty: false } && overrides.HasSemanticStage(OverrideStage.PreOutline);
        bool hasPostSemantic = overrides is { IsEmpty: false } && overrides.HasSemanticStage(OverrideStage.PostOutline);
        ToneMap? baseTones = captureBase && (hasPreSemantic || hasPostSemantic) ? tones.Clone() : null;

        if (hasPreSemantic)
        {
            OverridePass.ApplySemantic(tones, look.Palette, overrides, OverrideStage.PreOutline);
        }

        new OutlinePass(look.Palette).Apply(tones);
        new GlowPass(look.Palette).Apply(tones);
        FacePass.Shade(tones, buffer, cam, marks);
        if (hasPostSemantic)
        {
            OverridePass.ApplySemantic(tones, look.Palette, overrides, OverrideStage.PostOutline);
        }

        PixelCanvas sprite = new ToneResolver(look.Palette, light).Resolve(tones);
        FacePass.Ink(sprite, buffer, cam, marks);

        PixelCanvas baseSprite;
        if (!captureBase)
        {
            baseSprite = sprite;
        }
        else if (baseTones is not null)
        {
            new OutlinePass(look.Palette).Apply(baseTones);
            new GlowPass(look.Palette).Apply(baseTones);
            FacePass.Shade(baseTones, buffer, cam, marks);
            baseSprite = new ToneResolver(look.Palette, light).Resolve(baseTones);
            FacePass.Ink(baseSprite, buffer, cam, marks);
        }
        else
        {
            baseSprite = sprite.Clone();
        }

        if (overrides is { IsEmpty: false })
        {
            OverridePass.ApplyRgba(sprite, overrides);
        }

        FaceLanding[] faces = auditFaces ? [.. FacePass.Audit(buffer, cam, marks)] : [];
        return (sprite, baseSprite, tones, buffer, cam, faces);
    }

    /// <summary>For checks: each face mark <see cref="Render"/> would draw, with its stamp's ink pixels and how many land.</summary>
    public static IReadOnlyList<FaceLanding> Faces(List<MeshTri> tris, OrthoCamera camera, Look look, IReadOnlyList<PlacedMark> marks)
    {
        var (cam, _, buffer) = Frame(tris, camera, look, marks);
        return FacePass.Audit(buffer, cam, marks).ToList();
    }

    /// <summary>The camera framed on the face, the light, and the rasterised surfaces a render shades and inks.</summary>
    private static (OrthoCamera Cam, LightRig Light, GBuffer Buffer) Frame(List<MeshTri> tris, OrthoCamera camera, Look look, IReadOnlyList<PlacedMark> marks, LightRig? lightOverride = null)
    {
        OrthoCamera cam = FaceAlign.Centred(camera, marks);
        // One warm neutral rim for every unit, so a mixed board reads as lit by one lamp; a unit-coloured rim outlines each
        // figure like a selection highlight.
        LightRig light = lightOverride ?? LightRig.Portrait(Rgb.FromHex("#d9cfc2"));
        var shadow = new ShadowMap(tris, light.ToKey, 640);
        return (cam, light, MeshRaster.RasterizeWithPalette(tris, cam, look.Map, shadow, 3, look.Palette));
    }
}
