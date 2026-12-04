using AstralBreach.Art.Units;
using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Shading;

namespace AstralBreach.Art.Sheet;

/// <summary>
/// Builds zoomed 4-unit review pages (3x portrait, 3x sprite, 6x face crop, and 3x straight-front check) plus a
/// dedicated flagship-fixes page so reviewers inspect faces, limbs, symmetry, legs, and grips without giant grids.
/// </summary>
internal static class ReviewPageBuilder
{
    private static readonly Rgba32 SlateBg = new(18, 20, 28, 255);

    public static void BuildPages(IReadOnlyList<string> allIds, string outDir, int perPage, string filter)
    {
        ArgumentNullException.ThrowIfNull(allIds);
        Directory.CreateDirectory(outDir);
        List<string> ids = [.. allIds.Where(id => id.Contains(filter, StringComparison.OrdinalIgnoreCase))];
        int pageSize = Math.Clamp(perPage, 1, 6);
        int page = 1;
        for (int i = 0; i < ids.Count; i += pageSize)
        {
            List<string> slice = ids.GetRange(i, Math.Min(pageSize, ids.Count - i));
            string file = Path.Combine(outDir, $"page_{page:D2}.png");
            SaveGrid(slice, file);
            page++;
        }

        List<string> flagship = PickFlagships(allIds);
        if (ids.Count == 0 && flagship.Count == 0)
        {
            Console.WriteLine($"No units matched to generate review pages in {outDir}");
            return;
        }

        if (flagship.Count > 0)
        {
            SaveGrid(flagship, Path.Combine(outDir, "flagship_fixes.png"));
        }

        string suffix = flagship.Count > 0 ? " + flagship_fixes.png" : string.Empty;
        Console.WriteLine($"Generated {page - 1} review pages{suffix} in {outDir}");
    }

    private static void SaveGrid(List<string> unitIds, string path)
    {
        var tiles = new List<PixelCanvas>(unitIds.Count * 4);
        foreach (string id in unitIds)
        {
            AppendUnitTiles(id, tiles);
        }

        PixelCanvas sheet = ContactSheet.Build(tiles, columns: 4);
        File.WriteAllBytes(path, PngEncoder.Encode(sheet));
    }

    private static void AppendUnitTiles(string unitId, List<PixelCanvas> tiles)
    {
        UnitArtProfile profile = UnitProfileResolver.Resolve(unitId);
        UnitArtRecipe recipe = UnitArtCatalog.For(unitId, profile);
        FactionLook look = FactionLook.For(profile.Faction);
        UnitModelAssembly assembly = UnitModelFactory.BuildDetailed(profile, recipe);
        ScenePalette palette = UnitPaletteFactory.Create(look, HumanLook.For(profile), recipe.AccentHueShift);
        LightRig light = UnitArtCatalog.ToLightRig(recipe.Light, look.Energy);
        var margins = new FrameMargins(6, 6, 6, 6);
        var renderOptions = new SpriteRenderOptions(MarchSettings.Standard, assembly.Stamps);

        OrthoCamera heroCam = CameraFraming.Fit(assembly.Model, recipe.Camera, UnitPortraitRenderer.NativeSize, UnitPortraitRenderer.NativeSize, margins);
        PixelCanvas sprite = SpriteRenderer.Render(assembly.Model, heroCam, palette, light, renderOptions);
        PixelCanvas portrait = PortraitComposer.Compose(sprite, look.Backdrop, look.Energy, recipe.Backdrop, groundShadow: true);
        OrthoCamera frontCam = CameraFraming.Fit(assembly.Model, CameraAngle.Front, UnitPortraitRenderer.NativeSize, UnitPortraitRenderer.NativeSize, margins);
        PixelCanvas front = SpriteRenderer.Render(assembly.Model, frontCam, palette, light, renderOptions);

        tiles.Add(portrait.Upscale(3));
        tiles.Add(OnSlate(sprite).Upscale(3));
        tiles.Add(ZoomFaceCrop(sprite).Upscale(6));
        tiles.Add(OnSlate(front).Upscale(3));
    }

    private static PixelCanvas OnSlate(PixelCanvas sprite)
    {
        var canvas = new PixelCanvas(sprite.Width, sprite.Height);
        for (int y = 0; y < sprite.Height; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                Rgba32 c = sprite[x, y];
                canvas[x, y] = c.A > 0 ? c : SlateBg;
            }
        }

        return canvas;
    }

    private static PixelCanvas ZoomFaceCrop(PixelCanvas sprite)
    {
        (int minX, int maxX, int minY) = OpaqueBounds(sprite);
        int centerX = (minX + maxX) / 2;
        int cropW = Math.Min(64, sprite.Width);
        int cropH = Math.Min(64, sprite.Height);
        int startX = Math.Clamp(centerX - (cropW / 2), 0, Math.Max(0, sprite.Width - cropW));
        int startY = Math.Clamp(minY - 6, 0, Math.Max(0, sprite.Height - cropH));
        var crop = new PixelCanvas(cropW, cropH);
        for (int y = 0; y < cropH; y++)
        {
            for (int x = 0; x < cropW; x++)
            {
                Rgba32 c = sprite[startX + x, startY + y];
                crop[x, y] = c.A > 0 ? c : SlateBg;
            }
        }

        return crop;
    }

    private static (int MinX, int MaxX, int MinY) OpaqueBounds(PixelCanvas sprite)
    {
        int minX = sprite.Width - 1;
        int maxX = 0;
        int minY = sprite.Height - 1;
        for (int y = 0; y < sprite.Height; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                if (sprite[x, y].A == 0)
                {
                    continue;
                }

                minX = Math.Min(minX, x);
                maxX = Math.Max(maxX, x);
                minY = Math.Min(minY, y);
            }
        }

        return minX > maxX ? (0, sprite.Width - 1, 0) : (minX, maxX, minY);
    }

    private static List<string> PickFlagships(IReadOnlyList<string> allIds)
    {
        var chosen = new List<string>();
        AddFirst(allIds, chosen, id => UnitProfileResolver.Resolve(id).Plan == BodyPlan.Heavy);
        AddFirst(allIds, chosen, id => UnitProfileResolver.Resolve(id).Plan == BodyPlan.Insectoid);
        AddFirst(allIds, chosen, id => UnitProfileResolver.Resolve(id).Plan == BodyPlan.Humanoid &&
            (id.Contains("mage", StringComparison.OrdinalIgnoreCase)
            || id.Contains("weaver", StringComparison.OrdinalIgnoreCase)
            || id.Contains("oracle", StringComparison.OrdinalIgnoreCase)
            || id.Contains("acolyte", StringComparison.OrdinalIgnoreCase)));
        AddFirst(allIds, chosen, id => UnitProfileResolver.Resolve(id).Loadout.OffHand == OffHandKind.Shield);
        AddFirst(allIds, chosen, id => UnitProfileResolver.Resolve(id).Loadout.MainHand is WeaponKind.Rifle or WeaponKind.Railgun);
        return chosen;
    }

    private static void AddFirst(IReadOnlyList<string> allIds, List<string> target, Func<string, bool> predicate)
    {
        foreach (string id in allIds)
        {
            if (!target.Contains(id, StringComparer.Ordinal) && predicate(id))
            {
                target.Add(id);
                return;
            }
        }
    }
}
