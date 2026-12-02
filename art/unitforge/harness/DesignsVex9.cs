using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// VEX-9, Neon Phantom: a lean cyber-phantom standing square in a near-black bodysuit and dusk-violet cyber-helmet
/// with a glowing white-magenta V-visor slit. Both arms extend symmetrically to either side, each fist gripping a
/// hollow lavender-silver chakram ring rimmed inside with hot magenta neon, while two crimson scarf tails stream behind
/// the shoulders and a sharp angular fin crowns the left shoulder. Elite armours the chest and thighs, thickens the
/// chakrams with outer crescent teeth, and adds paired heavier shoulder fins and pauldrons; champion keeps the helm
/// crest, raises an inverted neon horn crown above the helmet, and wields larger crystal-finned signature chakrams.
/// </summary>
public static partial class Designs
{
    private static Vector3[] ScarfPath =>
    [
        new(0.16f, 0.02f, -0.14f),
        new(0.27f, -0.16f, -0.24f),
        new(0.32f, -0.44f, -0.28f),
        new(0.38f, -0.7f, -0.24f),
    ];

    private static UnitBuild Vex9RiftPhantom(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, ["shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"])
            .Bones(0.92f, 1f, "spine.001", "spine.002")
            .Bones(1.06f, 1.06f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5c4870")))
            .Style(MaterialSlot.Plate, Dulled("#b4a6c8", 0.14f))
            .Style(MaterialSlot.Trim, Dulled("#d0405e", 0.12f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#241930")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#443a50")))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#e2589c"),
                new RampStyle(Steps: 4, ShadowDrop: 0.36f, HighlightLift: 0.18f, HueShiftDegrees: 10f,
                    ChromaScale: 1.15f)), 0.5f, 20f, false))
            .Style(MaterialSlot.Energy, Ember("#ff3a8a"))
            .Backdropped(Rgb.FromHex("#180d24"))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        PhantomPose(u);
        PhantomSuit(u, elite, king);
        u.With(new CyberHelm { Crest = true }, Faces.Phantom(),
            PhantomChakram(u, "hand.L", 1f, tier), PhantomChakram(u, "hand.R", -1f, tier));
        if (king) u.With(new HornCrown { Height = 0.36f, Span = 0.22f });
        return u;
    }

    private static void PhantomPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.12f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.42f, rise) + (ScreenPlane.Toward(u) * 0.16f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.25f, -0.6f));
        }
    }

    private static void PhantomSuit(UnitBuild u, bool elite, bool king)
    {
        u.With(new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
            Knees = elite ? MaterialSlot.Plate : null, Sweep = 210f, Girth = elite ? 1.18f : 1.05f },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Size = elite ? 1.08f : 0.95f });
        // Crimson scarf collar + two streaming scarf tails behind the shoulders (low twist, shallow notch).
        u.Rigid("spine.003", Shell(MaterialSlot.Trim, [V(0.115f, 1.46f), V(0.105f, 1.525f)], 0.018f, 360f,
            new(1f, 0.85f), 90f, 16), Id);
        foreach (float side in new[] { 1f, -1f })
        {
            Vector3[] path = [.. ScarfPath.Select(p =>
                ScreenPlane.Mirrored(u, side, p.X, p.Y * (king ? 1.12f : 1f)) + (ScreenPlane.Toward(u) * p.Z))];
            u.With(new Ribbon { Bone = "spine.003", Root = new Vector3(0.08f * side, 1.44f, -0.08f), Path = path,
                Width = 0.15f, Notch = 0.05f, Twist = 8f * side, Across = ScreenPlane.Across(u),
                Cloth = MaterialSlot.Trim });
        }
        // Angular shoulder fin on left shoulder; elite upgrades with chest/thigh plates & symmetric paired fins.
        Shape fin = Slab(MaterialSlot.Plate, 0.024f, 0.005f, V(-0.04f, 0f), V(0.06f, 0f), V(0.14f, 0.16f),
            V(-0.01f, 0.11f));
        if (elite)
        {
            u.Pair("upper_arm.L", fin.Moved(Matrix4x4.CreateScale(1.26f)),
                Rot(0, 0, -18) * At(0.245f, 1.505f, -0.05f));
            u.With(new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                Width = 0.84f },
                new DomePauldrons { Plate = MaterialSlot.Armor, Size = 0.9f },
                new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                    Size = 0.9f, Tabard = null });
        }
        else
        {
            u.Rigid("upper_arm.L", fin, Rot(0, 0, -18) * At(0.22f, 1.48f, -0.05f));
        }
        // Tall cyber neon sternum seam bowed proud of the convex chest or cuirass bulge.
        float seamZ = elite ? 0.204f : 0.178f;
        Vector3[] seam = [new(0f, 1.38f, seamZ), new(0f, 1.28f, seamZ + 0.015f), new(0f, 1.16f, seamZ - 0.002f)];
        u.Soft(Tube(MaterialSlot.Energy, seam, 0.012f, 5), Id, "spine.002", "spine.003");
    }

    private static Chakram PhantomChakram(UnitBuild u, string hand, float side, Tier tier) => new()
    {
        Hand = hand,
        Aim = ScreenPlane.Mirrored(u, side, 0.15f, 1f),
        Face = ScreenPlane.Toward(u),
        Radius = tier switch { Tier.Standard => 0.21f, Tier.Elite => 0.24f, _ => 0.27f },
        BladeWidth = tier >= Tier.Elite ? 0.05f : 0.038f,
        RimTube = tier >= Tier.Elite ? 0.018f : 0.014f,
        Teeth = tier switch { Tier.Standard => 0, Tier.Elite => 4, _ => 6 },
        ToothLength = tier == Tier.Champion ? 0.088f : 0.062f,
        ToothMaterial = tier == Tier.Champion ? MaterialSlot.Crystal : null,
    };
}
