using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Composition;
using PixelForge.Palette;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace AstralBreach.Art.Units.Profile;

/// <summary>
/// Resolves a complete <see cref="UnitArtRecipe"/> for any unit id, using hand-authored flagship recipes
/// where available and deterministically spreading pose, hook, pattern, framing and lighting across peers.
/// </summary>
public static class UnitArtCatalog
{
    private static readonly ImmutableArray<PortraitBackdropStyle> BackdropPool =
    [
        PortraitBackdropStyle.Halo,
        PortraitBackdropStyle.Arch,
        PortraitBackdropStyle.HexGrid,
        PortraitBackdropStyle.DiagonalRays,
        PortraitBackdropStyle.Vignette,
    ];

    private static readonly ImmutableArray<LightMood> LightPool =
    [
        LightMood.Standard,
        LightMood.DramaticRim,
        LightMood.ForgeUnderlight,
        LightMood.ZenithHero,
    ];

    public static UnitArtRecipe For(string unitDefId, UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        string key = unitDefId.Trim().ToLowerInvariant();
        if (CuratedArtRecipes.Entries.TryGetValue(key, out UnitArtRecipe? curated))
        {
            return curated;
        }

        uint s = profile.Seed;
        return new UnitArtRecipe(
            Camera: PickCamera(profile, s),
            Expression: PickExpression(profile, s),
            Emblem: PickEmblem(profile, s),
            Hook: PickHook(profile, s),
            Pattern: PickPattern(profile, s),
            Light: PickLight(profile, s),
            Backdrop: BackdropPool[(int)(StableHash.Of(s, 17) % (uint)BackdropPool.Length)])
        {
            PoseVariant = (int)(StableHash.Of(s, 11) % 3u),
            AccentHueShift = (StableHash.Unit(s, 13) - 0.5f) * 28f,
        };
    }

    public static SurfacePattern? ToSurfacePattern(ArmorPatternKind kind) => kind switch
    {
        ArmorPatternKind.None => null,
        ArmorPatternKind.PanelLines => SurfacePattern.PanelLines(1.1f),
        ArmorPatternKind.Rivets => SurfacePattern.Rivets(1.1f),
        ArmorPatternKind.Scales => SurfacePattern.Scales(1.0f),
        ArmorPatternKind.Stripes => SurfacePattern.Stripes(1.0f, MaterialSlot.Trim),
        ArmorPatternKind.TrimBand => SurfacePattern.TrimBand(-0.08f, -0.02f, MaterialSlot.Trim),
        ArmorPatternKind.RuneGlow => SurfacePattern.RuneGlow(1.1f, MaterialSlot.Energy),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported armor pattern kind."),
    };

    public static LightRig ToLightRig(LightMood mood, Rgb energy) => mood switch
    {
        LightMood.Standard => LightRig.Portrait(energy),
        LightMood.DramaticRim => LightRig.DramaticRim(energy),
        LightMood.ForgeUnderlight => LightRig.ForgeUnderlight(energy),
        LightMood.ZenithHero => LightRig.ZenithHero(energy),
        _ => throw new ArgumentOutOfRangeException(nameof(mood), mood, "Unsupported light mood."),
    };

    public static bool HasFaceStamp(FaceExpression expression) => expression switch
    {
        FaceExpression.Neutral or FaceExpression.None => false,
        FaceExpression.Stern
        or FaceExpression.Fierce
        or FaceExpression.ArcaneGlow
        or FaceExpression.Scarred
        or FaceExpression.VisorSlit
        or FaceExpression.SkullGlow => true,
        _ => throw new ArgumentOutOfRangeException(nameof(expression), expression, "Unsupported face expression."),
    };

    public static PixelStamp? ToFaceStamp(FaceExpression expression, Vector3 anchor) => expression switch
    {
        FaceExpression.Neutral or FaceExpression.None => null,
        FaceExpression.Stern => StampLibrary.SternEyes(anchor),
        FaceExpression.Fierce => StampLibrary.FierceEyes(anchor),
        FaceExpression.ArcaneGlow => StampLibrary.ArcaneEyes(anchor),
        FaceExpression.Scarred => StampLibrary.ScarredEyes(anchor),
        FaceExpression.VisorSlit => StampLibrary.VisorSlit(anchor),
        FaceExpression.SkullGlow => StampLibrary.SkullSockets(anchor),
        _ => throw new ArgumentOutOfRangeException(nameof(expression), expression, "Unsupported face expression."),
    };

    public static PixelStamp? ToEmblemStamp(EmblemMark mark, Vector3 anchor) => mark switch
    {
        EmblemMark.None => null,
        EmblemMark.Chevron => StampLibrary.ChevronEmblem(anchor),
        EmblemMark.Diamond => StampLibrary.DiamondEmblem(anchor),
        EmblemMark.Cross => StampLibrary.CrossEmblem(anchor),
        EmblemMark.Crescent => StampLibrary.CrescentEmblem(anchor),
        EmblemMark.Skull => StampLibrary.SkullEmblem(anchor),
        EmblemMark.Gear => StampLibrary.GearEmblem(anchor),
        EmblemMark.VoidEye => StampLibrary.VoidEyeEmblem(anchor),
        _ => throw new ArgumentOutOfRangeException(nameof(mark), mark, "Unsupported emblem mark."),
    };

    private static CameraAngle PickCamera(UnitArtProfile profile, uint seed)
    {
        if (profile.IsBoss)
        {
            return CameraAngle.HeroLow;
        }

        if (profile.Plan is BodyPlan.Beast or BodyPlan.Insectoid or BodyPlan.Serpent)
        {
            return (StableHash.Of(seed, 19) & 1u) == 0 ? CameraAngle.ThreeQuarter : CameraAngle.HeroLow;
        }

        return (StableHash.Of(seed, 19) % 3u) switch
        {
            0 => CameraAngle.ThreeQuarter,
            1 => CameraAngle.FrontHero,
            _ => CameraAngle.HeroLow,
        };
    }

    private static FaceExpression PickExpression(UnitArtProfile profile, uint seed)
    {
        Humans.HumanoidArchetype archetype = profile.Plan == BodyPlan.Armoured
            ? Humans.HumanoidArchetype.Bulwark
            : Humans.ArchetypeClassifier.Classify(profile.Loadout);
        bool wearsClosedHelm = Humans.HumanHead.WearsClosedHelm(profile.Loadout.Head, archetype);
        if (profile.Loadout.Head == HeadKind.Skull)
        {
            return FaceExpression.SkullGlow;
        }

        if (profile.Loadout.Head == HeadKind.Monoeye)
        {
            return FaceExpression.None;
        }

        if (wearsClosedHelm)
        {
            return FaceExpression.VisorSlit;
        }

        if (profile.Loadout.Head == HeadKind.Hood)
        {
            return (StableHash.Of(seed, 23) & 1u) == 0 ? FaceExpression.ArcaneGlow : FaceExpression.Fierce;
        }

        if (profile.Loadout.Head == HeadKind.Haloed)
        {
            return FaceExpression.ArcaneGlow;
        }

        return (StableHash.Of(seed, 23) % 4u) switch
        {
            0 => FaceExpression.Stern,
            1 => FaceExpression.Fierce,
            2 => FaceExpression.Scarred,
            _ => FaceExpression.ArcaneGlow,
        };
    }

    private static EmblemMark PickEmblem(UnitArtProfile profile, uint seed)
    {
        if (profile.Plan is BodyPlan.Beast or BodyPlan.Insectoid or BodyPlan.Serpent or BodyPlan.Flyer)
        {
            return EmblemMark.None;
        }

        return profile.Faction switch
        {
            UnitFaction.Aegis => (StableHash.Of(seed, 29) & 1u) == 0 ? EmblemMark.Cross : EmblemMark.Chevron,
            UnitFaction.Ossuary => EmblemMark.Skull,
            UnitFaction.Chrono => EmblemMark.Diamond,
            UnitFaction.Forge => EmblemMark.Gear,
            UnitFaction.Eclipse => EmblemMark.Crescent,
            UnitFaction.Kinetic => EmblemMark.Chevron,
            UnitFaction.Void => EmblemMark.VoidEye,
            UnitFaction.Neutral => EmblemMark.Chevron,
            _ => throw new ArgumentOutOfRangeException(nameof(profile), profile.Faction, "Unsupported unit faction."),
        };
    }

    private static SilhouetteHook PickHook(UnitArtProfile profile, uint seed)
    {
        uint v = StableHash.Of(seed, 31);
        if (profile.Plan is BodyPlan.Structure or BodyPlan.Flyer or BodyPlan.Beast or BodyPlan.Insectoid or BodyPlan.Serpent)
        {
            return SilhouetteHook.None;
        }

        if (profile.Plan == BodyPlan.Heavy)
        {
            return v % 4u == 0 ? SilhouetteHook.DorsalCannons : v % 4u == 1 ? SilhouetteHook.TwinBanners : SilhouetteHook.ShoulderSpikes;
        }

        WeaponKind w = profile.Loadout.MainHand;
        if (w == WeaponKind.Staff || profile.Loadout.OffHand == OffHandKind.Orb)
        {
            return v % 3u == 0 ? SilhouetteHook.ArcaneMantle : v % 3u == 1 ? SilhouetteHook.CrescentCrest : SilhouetteHook.HighCollar;
        }

        if (w is WeaponKind.TwinBlades or WeaponKind.Claws || profile.Loadout.Head == HeadKind.Hood)
        {
            return v % 3u == 0 ? SilhouetteHook.SplitCape : v % 3u == 1 ? SilhouetteHook.ShoulderSpikes : SilhouetteHook.HighCollar;
        }

        return v % 3u == 0 ? SilhouetteHook.AsymmetricPauldron : v % 3u == 1 ? SilhouetteHook.TwinBanners : SilhouetteHook.HighCollar;
    }

    private static ArmorPatternKind PickPattern(UnitArtProfile profile, uint seed)
    {
        if (profile.Plan == BodyPlan.Flyer)
        {
            return ArmorPatternKind.PanelLines;
        }

        return profile.Faction switch
        {
            UnitFaction.Ossuary => (StableHash.Of(seed, 37) & 1u) == 0 ? ArmorPatternKind.Scales : ArmorPatternKind.Stripes,
            UnitFaction.Forge => (StableHash.Of(seed, 37) & 1u) == 0 ? ArmorPatternKind.Rivets : ArmorPatternKind.PanelLines,
            UnitFaction.Chrono or UnitFaction.Void => (StableHash.Of(seed, 37) & 1u) == 0 ? ArmorPatternKind.RuneGlow : ArmorPatternKind.Stripes,
            UnitFaction.Eclipse => (StableHash.Of(seed, 37) & 1u) == 0 ? ArmorPatternKind.RuneGlow : ArmorPatternKind.TrimBand,
            UnitFaction.Aegis or UnitFaction.Kinetic or UnitFaction.Neutral => (StableHash.Of(seed, 37) % 3u) switch
            {
                0 => ArmorPatternKind.PanelLines,
                1 => ArmorPatternKind.TrimBand,
                2 => ArmorPatternKind.Stripes,
                _ => throw new InvalidOperationException("Unexpected pattern modulo value."),
            },
            _ => throw new ArgumentOutOfRangeException(nameof(profile), profile.Faction, "Unsupported unit faction."),
        };
    }

    private static LightMood PickLight(UnitArtProfile profile, uint seed) => profile.Faction switch
    {
        UnitFaction.Forge => LightMood.ForgeUnderlight,
        UnitFaction.Ossuary or UnitFaction.Void => LightMood.DramaticRim,
        UnitFaction.Aegis or UnitFaction.Eclipse => (StableHash.Of(seed, 41) & 1u) == 0 ? LightMood.ZenithHero : LightMood.Standard,
        UnitFaction.Chrono or UnitFaction.Kinetic or UnitFaction.Neutral => LightPool[(int)(StableHash.Of(seed, 41) % (uint)LightPool.Length)],
        _ => throw new ArgumentOutOfRangeException(nameof(profile), profile.Faction, "Unsupported unit faction."),
    };
}
