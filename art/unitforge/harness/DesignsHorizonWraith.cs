using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Horizon Wraith: a tall legless phantom hovering over a black event-horizon disc rimmed in hot magenta. Its ragged
/// near-black robe tapers straight down into the black singularity core, crowned by a deep cowl over a smooth pale-bone
/// mask with burning magenta eyes and symmetric crystal shards rising from each shoulder. Both arms rise high in a
/// mantis guard, dark armoured fists gripping long curved lavender-steel talon blades that sweep symmetrically downward
/// and out like mantis scythes. Elite adds a dusk-violet chest cuirass, domed shoulder pauldrons, thicker talon blades
/// with glowing collars, and a wider double-rimmed event horizon; champion keeps the cowl tail, raises an inverted
/// neon horn crown, flares a torn spectral cloak, and wields crystal talons.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HorizonWraith(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = WraithPalette(new UnitBuild(Ual, UnitFaction.Void))
            .Standing("Idle_Loop", 0.3f)
            .Body(["head", "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"],
                ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Armor, "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.92f, 1f, "spine.001", "spine.002")
            .Bones(1.06f, 1.06f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        u.Lifted(u.Lift + 0.16f);
        WraithPose(u);
        WraithBody(u, elite);
        u.With(
            new DeepCowl { Cloth = MaterialSlot.Cloth, Shadow = MaterialSlot.Bone, Rim = MaterialSlot.Abyss,
                Band = elite ? MaterialSlot.Armor : null, Tail = 0.7f,
                Plating = elite ? MaterialSlot.Armor : null, MantleDepth = 0.85f, MantleSweep = 230f },
            Faces.Wraith(), WraithTalon(u, "hand.L", 1f, tier), WraithTalon(u, "hand.R", -1f, tier));
        if (king)
        {
            u.With(new HornCrown { Height = 0.39f, Span = 0.26f },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Cloth, Collar = false, Torn = true,
                    Hem = 0.54f, Flare = 1.38f });
        }
        return u;
    }

    private static UnitBuild WraithPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5c4870")))
        .Style(MaterialSlot.Plate, Dulled("#b6a8ca", 0.14f))
        .Style(MaterialSlot.Bone, SurfaceStyle.Matte(Rgb.FromHex("#c8bad8")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#22172e")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#443a50")))
        .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#e2589c"),
            new RampStyle(Steps: 4, ShadowDrop: 0.36f, HighlightLift: 0.18f, HueShiftDegrees: 10f,
                ChromaScale: 1.15f)), 0.5f, 20f, false))
        .Style(MaterialSlot.Energy, Ember("#ff3a8a"))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07050c")))
        .Backdropped(Rgb.FromHex("#180d24"));

    /// <summary>
    /// Raised mantis guard: upper arms reach out and down, elbows bend cleanly in the picture plane so the fists
    /// sit out beside the shoulders without pointing the forearms straight at the camera.
    /// </summary>
    private static void WraithPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) + 0.04f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.32f, rise) + (ScreenPlane.Toward(u) * 0.14f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.2f, -1f));
        }
    }

    private static void WraithBody(UnitBuild u, bool elite)
    {
        // Ragged robe flaring at the hips then tapering straight into the black event-horizon core.
        Vector2[] robe = [V(0.045f, 0.32f), V(0.095f, 0.52f), V(0.16f, 0.74f), V(0.142f, 0.98f), V(0.15f, 1.24f)];
        u.Soft(Shell(MaterialSlot.Cloth, robe, 0.014f, 360f, new(1f, 0.8f), 90f, 18), At(0, 0, -0.01f),
            "spine.002", "spine.001", "hips");
        for (int k = 0; k < 6; k++)
        {
            float a = (25f + (k * 60f)) * MathF.PI / 180f;
            Shape tatter = Slab(MaterialSlot.Cloth, 0.01f, 0.003f, V(-0.04f, 0.02f), V(0.04f, 0.02f),
                V(0.01f, -0.22f), V(-0.012f, -0.26f));
            u.Rigid("hips", tatter.Moved(Rot(0, (MathF.PI / 2f) - a) * Rot(14)),
                At(0.14f * MathF.Cos(a), 0.72f, 0.115f * MathF.Sin(a)));
        }
        u.With(new PortalRing
        {
            Bone = "hips", Centre = new Vector3(0f, 0.32f, 0f),
            Radius = elite ? 0.33f : 0.27f, RimTube = elite ? 0.024f : 0.016f, Tilt = 30f,
            OuterRing = elite ? MaterialSlot.Armor : null,
        });
        // Paired crystal shoulder shards placed symmetrically in ViewerFrame clear of the fists and horns.
        Matrix4x4 shoulderFrame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.49f, 0f), 0.02f);
        foreach (float side in new[] { 1f, -1f })
        {
            Shape shard = Slab(MaterialSlot.Crystal, 0.022f, 0.004f, V(-0.03f, 0f), V(0.03f, 0f),
                V(0.045f * side, 0.17f), V(-0.01f * side, 0.13f));
            u.Rigid("spine.003", shard, Rot(0, 0, -24f * side) * At(0.185f * side, 0f, 0f) * shoulderFrame);
        }
        if (elite)
        {
            u.With(new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Crystal, Belt = null, Width = 0.86f },
                new DomePauldrons { Plate = MaterialSlot.Armor, Size = 0.92f });
        }
    }

    private static TalonBlade WraithTalon(UnitBuild u, string hand, float side, Tier tier) => new()
    {
        Hand = hand,
        Point = ScreenPlane.Mirrored(u, side, 0.22f, -0.96f) + (ScreenPlane.Toward(u) * 0.12f),
        Face = ScreenPlane.Toward(u),
        Length = tier switch { Tier.Standard => 0.56f, Tier.Elite => 0.64f, _ => 0.74f },
        Width = tier switch { Tier.Standard => 0.064f, Tier.Elite => 0.082f, _ => 0.096f },
        Curve = tier switch { Tier.Standard => 0.14f, Tier.Elite => 0.17f, _ => 0.2f },
        BendSign = -side,
        Blade = tier == Tier.Champion ? MaterialSlot.Crystal : MaterialSlot.Plate,
        Collar = tier >= Tier.Elite ? MaterialSlot.Energy : null,
    };
}
