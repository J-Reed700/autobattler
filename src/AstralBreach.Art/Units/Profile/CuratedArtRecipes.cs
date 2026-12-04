using System.Collections.Immutable;
using PixelForge.Composition;
using PixelForge.Rendering;

namespace AstralBreach.Art.Units.Profile;

/// <summary>Hand-authored flagship recipes for commanders, bosses and named heroes.</summary>
internal static class CuratedArtRecipes
{
    public static ImmutableDictionary<string, UnitArtRecipe> Entries { get; } = Create();

    private static ImmutableDictionary<string, UnitArtRecipe> Create()
    {
        var map = ImmutableDictionary.CreateBuilder<string, UnitArtRecipe>(StringComparer.Ordinal);
        AddCommanders(map);
        AddHeroesAndBosses(map);
        return map.ToImmutable();
    }

    private static void AddCommanders(ImmutableDictionary<string, UnitArtRecipe>.Builder map)
    {
        map["commander_vaelis"] = new(CameraAngle.FrontHero, FaceExpression.Stern, EmblemMark.Cross, SilhouetteHook.HighCollar, ArmorPatternKind.TrimBand, LightMood.ZenithHero, PortraitBackdropStyle.Arch) { PoseVariant = 1, AccentHueShift = -8f };
        map["commander_ossuary"] = new(CameraAngle.HeroLow, FaceExpression.SkullGlow, EmblemMark.Skull, SilhouetteHook.ShoulderSpikes, ArmorPatternKind.Scales, LightMood.DramaticRim, PortraitBackdropStyle.Vignette) { PoseVariant = 2, AccentHueShift = 6f };
        map["commander_vexia"] = new(CameraAngle.ThreeQuarter, FaceExpression.ArcaneGlow, EmblemMark.Diamond, SilhouetteHook.ArcaneMantle, ArmorPatternKind.RuneGlow, LightMood.DramaticRim, PortraitBackdropStyle.HexGrid) { PoseVariant = 1, AccentHueShift = 12f };
        map["commander_solarius"] = new(CameraAngle.HeroLow, FaceExpression.Fierce, EmblemMark.Gear, SilhouetteHook.AsymmetricPauldron, ArmorPatternKind.Rivets, LightMood.ForgeUnderlight, PortraitBackdropStyle.DiagonalRays) { PoseVariant = 2, AccentHueShift = -10f };
        map["commander_selene"] = new(CameraAngle.FrontHero, FaceExpression.ArcaneGlow, EmblemMark.Crescent, SilhouetteHook.CrescentCrest, ArmorPatternKind.RuneGlow, LightMood.ZenithHero, PortraitBackdropStyle.Halo) { PoseVariant = 1, AccentHueShift = -12f };
        map["commander_varek"] = new(CameraAngle.HeroLow, FaceExpression.Scarred, EmblemMark.Chevron, SilhouetteHook.SplitCape, ArmorPatternKind.PanelLines, LightMood.DramaticRim, PortraitBackdropStyle.DiagonalRays) { PoseVariant = 2, AccentHueShift = 8f };
    }

    private static void AddHeroesAndBosses(ImmutableDictionary<string, UnitArtRecipe>.Builder map)
    {
        map["seraphina_solar_vanguard"] = new(CameraAngle.HeroLow, FaceExpression.VisorSlit, EmblemMark.Cross, SilhouetteHook.TwinBanners, ArmorPatternKind.TrimBand, LightMood.ZenithHero, PortraitBackdropStyle.DiagonalRays) { PoseVariant = 1, AccentHueShift = 10f };
        map["vex9_rift_phantom"] = new(CameraAngle.ThreeQuarter, FaceExpression.Fierce, EmblemMark.VoidEye, SilhouetteHook.SplitCape, ArmorPatternKind.Stripes, LightMood.DramaticRim, PortraitBackdropStyle.HexGrid) { PoseVariant = 2, AccentHueShift = -14f };
        map["morthos_ossuary_sovereign"] = new(CameraAngle.HeroLow, FaceExpression.SkullGlow, EmblemMark.Skull, SilhouetteHook.HighCollar, ArmorPatternKind.Scales, LightMood.DramaticRim, PortraitBackdropStyle.Arch) { PoseVariant = 1, AccentHueShift = -6f };
        map["chronos4_temporal_archon"] = new(CameraAngle.FrontHero, FaceExpression.ArcaneGlow, EmblemMark.Diamond, SilhouetteHook.ArcaneMantle, ArmorPatternKind.RuneGlow, LightMood.ZenithHero, PortraitBackdropStyle.HexGrid) { PoseVariant = 2, AccentHueShift = 14f };
        map["boss_scrapyard_sovereign"] = new(CameraAngle.HeroLow, FaceExpression.Stern, EmblemMark.Gear, SilhouetteHook.DorsalCannons, ArmorPatternKind.Rivets, LightMood.ForgeUnderlight, PortraitBackdropStyle.Vignette) { PoseVariant = 2, AccentHueShift = -8f };
        map["boss_eclipse_archon"] = new(CameraAngle.HeroLow, FaceExpression.ArcaneGlow, EmblemMark.Crescent, SilhouetteHook.CrescentCrest, ArmorPatternKind.RuneGlow, LightMood.DramaticRim, PortraitBackdropStyle.Arch) { PoseVariant = 1, AccentHueShift = 12f };
        map["boss_apex_leviathan"] = new(CameraAngle.HeroLow, FaceExpression.Fierce, EmblemMark.None, SilhouetteHook.ShoulderSpikes, ArmorPatternKind.PanelLines, LightMood.DramaticRim, PortraitBackdropStyle.Vignette) { PoseVariant = 1, AccentHueShift = -10f };
        map["boss_chitin_brood_queen"] = new(CameraAngle.HeroLow, FaceExpression.Fierce, EmblemMark.None, SilhouetteHook.ShoulderSpikes, ArmorPatternKind.Scales, LightMood.DramaticRim, PortraitBackdropStyle.Vignette) { PoseVariant = 2, AccentHueShift = 10f };
        map["boss_kinetic_dreadnought"] = new(CameraAngle.HeroLow, FaceExpression.VisorSlit, EmblemMark.Chevron, SilhouetteHook.DorsalCannons, ArmorPatternKind.PanelLines, LightMood.ZenithHero, PortraitBackdropStyle.DiagonalRays) { PoseVariant = 2, AccentHueShift = -12f };
        map["boss_void_harvester"] = new(CameraAngle.HeroLow, FaceExpression.SkullGlow, EmblemMark.VoidEye, SilhouetteHook.SplitCape, ArmorPatternKind.RuneGlow, LightMood.DramaticRim, PortraitBackdropStyle.HexGrid) { PoseVariant = 2, AccentHueShift = 14f };
        map["enemy_rift_phantom"] = new(CameraAngle.ThreeQuarter, FaceExpression.Fierce, EmblemMark.VoidEye, SilhouetteHook.ShoulderSpikes, ArmorPatternKind.Stripes, LightMood.DramaticRim, PortraitBackdropStyle.Vignette) { PoseVariant = 1, AccentHueShift = 14f };
    }
}
