using System.Globalization;
using AstralBreach.Art.Units;
using AstralBreach.Art.Units.Humans;
using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Shading;

namespace AstralBreach.Art.Sheet;

/// <summary>
/// Builds a multi-view turnaround, silhouette test, PartId+Joint overlay, MaterialId map, and telemetry
/// report for any unit id so coding/vision agents can critique geometry and uniqueness directly.
/// </summary>
internal static class UnitInspector
{
    public static void Inspect(string unitId, IReadOnlyList<string> rosterIds, string outDir)
    {
        UnitArtProfile profile = UnitProfileResolver.Resolve(unitId);
        UnitArtRecipe recipe = UnitArtCatalog.For(unitId, profile);
        FactionLook look = FactionLook.For(profile.Faction);
        UnitModelAssembly assembly = UnitModelFactory.BuildDetailed(profile, recipe);
        ScenePalette palette = UnitPaletteFactory.Create(look, HumanLook.For(profile), recipe.AccentHueShift);
        LightRig light = UnitArtCatalog.ToLightRig(recipe.Light, look.Energy);

        OrthoCamera heroCam = CameraFraming.Fit(
            assembly.Model,
            recipe.Camera,
            UnitPortraitRenderer.NativeSize,
            UnitPortraitRenderer.NativeSize,
            new FrameMargins(6, 6, 6, 6));
        PixelCanvas heroSprite = RenderSprite(assembly, heroCam, palette, light);
        PixelCanvas heroPortrait = PortraitComposer.Compose(heroSprite, look.Backdrop, look.Energy, recipe.Backdrop, groundShadow: true);
        PixelCanvas sheet = BuildInspectSheet(assembly, heroCam, heroSprite, heroPortrait, palette, light);

        Directory.CreateDirectory(outDir);
        string outPath = Path.Combine(outDir, $"{unitId}_inspect.png");
        File.WriteAllBytes(outPath, PngEncoder.Encode(sheet));
        PrintTelemetry(unitId, profile, recipe, heroSprite, heroCam, rosterIds, outPath);
    }

    private static PixelCanvas BuildInspectSheet(
        UnitModelAssembly assembly,
        OrthoCamera heroCam,
        PixelCanvas heroSprite,
        PixelCanvas heroPortrait,
        ScenePalette palette,
        LightRig light)
    {
        GBuffer heroGbuf = SpriteRenderer.RenderGBuffer(assembly.Model, heroCam, light);
        return ContactSheet.Build(
        [
            heroPortrait.Upscale(3),
            RenderAngle(assembly, CameraAngle.Front, palette, light).Upscale(3),
            RenderAngle(assembly, CameraAngle.Side, palette, light).Upscale(3),
            RenderAngle(assembly, CameraAngle.Back, palette, light).Upscale(3),
            DebugVisualizer.RenderSilhouette(heroSprite).Upscale(3),
            DebugVisualizer.RenderGroupAndJoints(heroGbuf, heroCam, assembly.DebugJoints).Upscale(3),
            DebugVisualizer.RenderMaterialMap(heroGbuf).Upscale(3),
            DebugVisualizer.CenterInFrame(heroPortrait, 384, 384),
        ], 4);
    }

    private static PixelCanvas RenderAngle(UnitModelAssembly assembly, CameraAngle angle, ScenePalette palette, LightRig light)
    {
        OrthoCamera cam = CameraFraming.Fit(
            assembly.Model,
            angle,
            UnitPortraitRenderer.NativeSize,
            UnitPortraitRenderer.NativeSize,
            new FrameMargins(6, 6, 6, 6));
        return RenderSprite(assembly, cam, palette, light);
    }

    private static PixelCanvas RenderSprite(UnitModelAssembly assembly, OrthoCamera cam, ScenePalette palette, LightRig light) =>
        SpriteRenderer.Render(assembly.Model, cam, palette, light, new SpriteRenderOptions(MarchSettings.Standard, assembly.Stamps));

    private static void PrintTelemetry(
        string unitId,
        UnitArtProfile profile,
        UnitArtRecipe recipe,
        PixelCanvas sprite,
        OrthoCamera heroCam,
        IReadOnlyList<string> rosterIds,
        string outPath)
    {
        (float cov, int topRow, int islands) = SilhouetteAnalyzer.Measure(sprite);
        Console.WriteLine($"Inspect: {unitId} -> {outPath}");
        Console.WriteLine($"  Plan={profile.Plan} Faction={profile.Faction} Weapon={profile.Loadout.MainHand} Off={profile.Loadout.OffHand} Head={profile.Loadout.Head} Back={profile.Loadout.Back}");
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  Recipe: Hook={recipe.Hook} Pattern={recipe.Pattern} Expr={recipe.Expression} Emblem={recipe.Emblem} Pose={recipe.PoseVariant} HueShift={recipe.AccentHueShift:F1}"));
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  Sprite: Coverage={cov:P1} TopRow={topRow} Islands={islands}"));
        if (profile.Plan is BodyPlan.Humanoid or BodyPlan.Armoured)
        {
            HumanRig rig = HumanFigure.Rig(profile, recipe.PoseVariant);
            float headPx = rig.Skeleton.HeadHeight / heroCam.PixelWorldSize;
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  Humanoid: HeadPx={headPx:F1} MainGripDev={rig.MainGrip.DeviationDegrees:F1}deg OffGripDev={(rig.OffHandGrips ? rig.OffGrip.DeviationDegrees.ToString("F1", CultureInfo.InvariantCulture) : "n/a")}"));
        }

        (string peer, float maxIou) = NearestFactionPeer(unitId, profile.Faction, sprite, rosterIds);
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  Uniqueness: NearestFactionPeer={peer} IoU={maxIou:F3}"));
    }

    private static (string Peer, float IoU) NearestFactionPeer(string unitId, UnitFaction faction, PixelCanvas target, IReadOnlyList<string> rosterIds)
    {
        string bestId = "none";
        float best = 0f;
        foreach (string other in rosterIds)
        {
            if (other == unitId || UnitProfileResolver.Resolve(other).Faction != faction)
            {
                continue;
            }

            float iou = SilhouetteAnalyzer.ComputeIoU(target, UnitPortraitRenderer.RenderSprite(other));
            if (iou > best)
            {
                best = iou;
                bestId = other;
            }
        }

        return (bestId, best);
    }
}
