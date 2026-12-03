using System.Numerics;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Shading;

/// <summary>One authored unit entry parsed from <c>art/unitforge/units.txt</c>.</summary>
public sealed record UnitEntry(string UnitId, string Spec);

/// <summary>Axis-aligned tight bounding box of non-transparent sprite pixels in canvas pixel coordinates.</summary>
public readonly record struct SilhouetteBbox(int X, int Y, int Width, int Height);

/// <summary>Anchor metadata captured alongside a studio render for drift detection and alignment.</summary>
public sealed record StudioAnchorInfo(
    SilhouetteBbox SilhouetteBbox,
    (int X, int Y)? FaceCenterPx,
    float PixelWorldSize,
    Vector3 CameraTarget);

/// <summary>Complete in-process studio render output including sprite, 96px board preview, GBuffer, ToneMap, and anchors.</summary>
public sealed record StudioRenderFrame(
    string UnitId,
    string Spec,
    Tier Tier,
    PixelCanvas Sprite,
    PixelCanvas Composite,
    PixelCanvas BoardComposite,
    PixelCanvas BoardSprite,
    ToneMap Tones,
    GBuffer Buffer,
    ScenePalette Palette,
    OrthoCamera Camera,
    OrthoCamera BoardCamera,
    FaceLanding[] Faces,
    StudioAnchorInfo Anchor);

/// <summary>Baked Godot game asset bundle: 3 opaque 150x150 tokens (Standard/Elite/Champion) + 160x80 wide card strip.</summary>
public sealed record GodotUnitPack(
    PixelCanvas StandardToken,
    PixelCanvas EliteToken,
    PixelCanvas ChampionToken,
    PixelCanvas WideStrip);

/// <summary>Public in-process entry point for PixelForge Studio hosting <c>Harness.dll</c> directly.</summary>
public static class UnitForgeApi
{
    private const int BoardSize = 96;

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

    /// <summary>Renders one unit tier plus its 96px board preview in-process with optional non-destructive overrides.</summary>
    public static StudioRenderFrame RenderStudioFrame(
        string unitId,
        string spec,
        Tier tier,
        int size = 150,
        PixelOverrideSet? overrides = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

        string resolvedSpec = ResolveBaseSpec(unitId, spec);
        LadderRow row = LadderRow.Of(resolvedSpec, size);
        Source src = row.Tiers[(int)tier];
        List<MeshTri> tris = src.Pose(src.Phase);
        List<PlacedMark> marks = src.Marks(src.Phase);

        PixelOverrideSet? effectiveOverrides = overrides ?? OverrideLoader.LoadForTier(unitId, tier, size);
        var (sprite, tones, buffer, cam, faces) = MeshProto.RenderDetailed(tris, row.Camera, src.Look, src.Ao, marks, effectiveOverrides);
        PixelCanvas composite = Token.ComposeFromSprite(sprite, src, tris, cam);

        (PixelCanvas boardSprite, PixelCanvas boardComposite, OrthoCamera boardCam) =
            RenderBoardPreview(unitId, src, tris, marks, size, sprite, composite, cam);

        StudioAnchorInfo anchor = BuildAnchorInfo(sprite, cam, faces);
        return new StudioRenderFrame(
            unitId,
            resolvedSpec,
            tier,
            sprite,
            composite,
            boardComposite,
            boardSprite,
            tones,
            buffer,
            src.Look.Palette,
            cam,
            boardCam,
            faces,
            anchor);
    }

    /// <summary>Renders all three opaque unit tokens (<c>150x150</c>) plus a framed <c>160x80</c> wide card strip on one shared camera.</summary>
    public static GodotUnitPack RenderGodotPack(
        string unitId,
        string spec,
        PixelOverrideSet? standardOverride = null,
        PixelOverrideSet? eliteOverride = null,
        PixelOverrideSet? championOverride = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitId);

        string resolvedSpec = ResolveBaseSpec(unitId, spec);
        LadderRow row = LadderRow.Of(resolvedSpec, 150);

        (PixelCanvas standardSprite, PixelCanvas standardToken, Source standardSrc) = RenderPackTier(row, Tier.Standard, unitId, standardOverride);
        (_, PixelCanvas eliteToken, _) = RenderPackTier(row, Tier.Elite, unitId, eliteOverride);
        (_, PixelCanvas championToken, _) = RenderPackTier(row, Tier.Champion, unitId, championOverride);
        PixelCanvas strip = ComposeWideStrip(standardSprite, standardSrc.Look.Backdrop, standardSrc.Look.Energy);

        return new GodotUnitPack(standardToken, eliteToken, championToken, strip);
    }

    /// <summary>Composes a <c>160x80</c> wide card banner with upper-body head framing on the unit's faction halo backdrop.</summary>
    public static PixelCanvas ComposeWideStrip(PixelCanvas sprite, Rgb backdrop, Rgb energy, int width = 160, int height = 80)
    {
        ArgumentNullException.ThrowIfNull(sprite);
        PixelCanvas strip = PortraitComposer.Compose(new PixelCanvas(width, height), backdrop, energy);
        SilhouetteBbox bbox = ComputeSilhouetteBbox(sprite);
        if (bbox.Width > 0 && bbox.Height > 0)
        {
            int centerX = bbox.X + (bbox.Width / 2);
            int dstX = (width / 2) - centerX;
            int idealTop = bbox.Height <= height - 8 ? (height - bbox.Height) / 2 : 4;
            int dstY = idealTop - bbox.Y;
            strip.Blit(sprite, dstX, dstY);
        }

        return strip;
    }

    private static (PixelCanvas Sprite, PixelCanvas Token, Source Src) RenderPackTier(
        LadderRow row,
        Tier tier,
        string unitId,
        PixelOverrideSet? overrideSet)
    {
        Source src = row.Tiers[(int)tier];
        List<MeshTri> tris = src.Pose(src.Phase);
        List<PlacedMark> marks = src.Marks(src.Phase);
        PixelOverrideSet? effective = overrideSet ?? OverrideLoader.LoadForTier(unitId, tier, 150);
        PixelCanvas sprite = MeshProto.Render(tris, row.Camera, src.Look, src.Ao, marks, effective);
        PixelCanvas token = Token.ComposeFromSprite(sprite, src, tris, row.Camera);
        return (sprite, token, src);
    }

    private static (PixelCanvas Sprite, PixelCanvas Composite, OrthoCamera Camera) RenderBoardPreview(
        string unitId,
        Source src,
        List<MeshTri> tris,
        List<PlacedMark> marks,
        int size,
        PixelCanvas existingSprite,
        PixelCanvas existingComposite,
        OrthoCamera existingCam)
    {
        if (size == BoardSize && src.UnitTier == Tier.Standard)
        {
            return (existingSprite, existingComposite, existingCam);
        }

        OrthoCamera fittedBoardCam = MeshProto.Fit(MeshProto.Points(tris), BoardSize, BoardSize, LadderRow.Margins);
        PixelOverrideSet? boardOverrides = OverrideLoader.LoadForTier(unitId, "board_96");
        var (boardSprite, _, _, alignedBoardCam, _) = MeshProto.RenderDetailed(tris, fittedBoardCam, src.Look, src.Ao, marks, boardOverrides);
        PixelCanvas boardComposite = Token.ComposeFromSprite(boardSprite, src, tris, alignedBoardCam);
        return (boardSprite, boardComposite, alignedBoardCam);
    }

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

    private static string ResolveUnitsTxtPath(string? unitsTxtPath)
    {
        if (!string.IsNullOrWhiteSpace(unitsTxtPath))
        {
            return unitsTxtPath;
        }

        string relativeToHarness = Path.Combine("..", "units.txt");
        return File.Exists(relativeToHarness) ? relativeToHarness : "units.txt";
    }

    private static string ResolveBaseSpec(string unitId, string spec)
    {
        if (string.IsNullOrWhiteSpace(spec))
        {
            foreach (UnitEntry entry in ListUnits())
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
