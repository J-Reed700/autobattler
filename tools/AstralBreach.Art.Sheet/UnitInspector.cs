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

        PixelCanvas heroSprite = UnitPortraitRenderer.RenderSprite(unitId);
        PixelCanvas heroPortrait = PortraitComposer.Compose(heroSprite, look.Backdrop, look.Energy, recipe.Backdrop, groundShadow: true);
        var margins = new FrameMargins(6, 6, 6, 6);
        OrthoCamera heroCam = CameraFraming.Fit(assembly.Model, recipe.Camera, 128, 128, margins);
        GBuffer heroGbuf = SpriteRenderer.RenderGBuffer(assembly.Model, heroCam, light);

        PixelCanvas front = RenderAngle(assembly, CameraAngle.Front, palette, light);
        PixelCanvas side = RenderAngle(assembly, CameraAngle.Side, palette, light);
        PixelCanvas back = RenderAngle(assembly, CameraAngle.Back, palette, light);
        PixelCanvas silhouette = DebugVisualizer.RenderSilhouette(heroSprite);
        PixelCanvas groupJoints = DebugVisualizer.RenderGroupAndJoints(heroGbuf, heroCam, assembly.DebugJoints);
        PixelCanvas materialMap = DebugVisualizer.RenderMaterialMap(heroGbuf);
        PixelCanvas nativeTile = DebugVisualizer.CenterInFrame(heroPortrait, 384, 384);

        PixelCanvas sheet = ContactSheet.Build(
        [
            heroPortrait.Upscale(3),
            front.Upscale(3),
            side.Upscale(3),
            back.Upscale(3),
            silhouette.Upscale(3),
            groupJoints.Upscale(3),
            materialMap.Upscale(3),
            nativeTile,
        ], 4);

        Directory.CreateDirectory(outDir);
        string outPath = Path.Combine(outDir, $"{unitId}_inspect.png");
        File.WriteAllBytes(outPath, PngEncoder.Encode(sheet));
        PrintTelemetry(unitId, profile, recipe, heroSprite, heroCam, rosterIds, outPath);
    }

    private static PixelCanvas RenderAngle(UnitModelAssembly assembly, CameraAngle angle, ScenePalette palette, LightRig light)
    {
        OrthoCamera cam = CameraFraming.Fit(assembly.Model, angle, 128, 128, new FrameMargins(6, 6, 6, 6));
        return SpriteRenderer.Render(assembly.Model, cam, palette, light, new SpriteRenderOptions(MarchSettings.Standard, assembly.Stamps));
    }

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
        Console.WriteLine($"  Recipe: Hook={recipe.Hook} Pattern={recipe.Pattern} Expr={recipe.Expression} Emblem={recipe.Emblem} Pose={recipe.PoseVariant} HueShift={recipe.AccentHueShift:F1}");
        Console.WriteLine($"  Sprite: Coverage={cov:P1} TopRow={topRow} Islands={islands}");
        if (profile.Plan is BodyPlan.Humanoid or BodyPlan.Armoured)
        {
            HumanRig rig = HumanFigure.Rig(profile, recipe.PoseVariant);
            float headPx = rig.Skeleton.HeadHeight / heroCam.PixelWorldSize;
            Console.WriteLine($"  Humanoid: HeadPx={headPx:F1} MainGripDev={rig.MainGrip.DeviationDegrees:F1}deg OffGripDev={(rig.OffHandGrips ? rig.OffGrip.DeviationDegrees.ToString("F1", System.Globalization.CultureInfo.InvariantCulture) : "n/a")}");
        }

        (string peer, float maxIou) = NearestFactionPeer(unitId, profile.Faction, sprite, rosterIds);
        Console.WriteLine($"  Uniqueness: NearestFactionPeer={peer} IoU={maxIou:F3}");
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
