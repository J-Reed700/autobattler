using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Horizon Rift Weaver (<c>enemy_horizon_rift_weaver</c>): a void-crowned Eclipse/Swarm warlock on <c>Ual</c> in
/// tattered horizon robes and crescent shoulder mantle, deep cowl with glowing void-violet eyes, channeling a swirling
/// black-core violet-and-gold summoning rift-orb flanked by orbiting glowing void-wisp spheres. Elite adds a violet
/// chest cuirass, domed shoulder pauldrons, gauntlets, larger void-horn crown, double-ringed summoning rift-orb, and
/// four orbiting void-wisp spheres; Champion sweeps a tattered horizon warlock cloak, raises a towering spiked
/// eclipse-void crown spire behind the horns, and expands the rift-orb into a blazing triple-ring summoning portal.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyHorizonRiftWeaver(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleRiftWeaver(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.94f * girth, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.96f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Scaled(1.06f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        RiftWeaverPose(u);
        AttachRiftWeaverKit(u, elite, champion);
        AttachSummoningRiftOrb(u, elite, champion);
        return u;
    }

    private static UnitBuild StyleRiftWeaver(UnitBuild u) => u
        .Glow(Rgb.FromHex("#d47aff"))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#584084")))
        .Style(MaterialSlot.Plate, Dulled("#dfd2ec", 0.10f))
        .Style(MaterialSlot.Trim, Dulled("#eab848", 0.12f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#221436")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#3a2058")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3c324e")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07050c")))
        .Style(MaterialSlot.Energy, Capped("#d47aff"))
        .Style(MaterialSlot.Lava, Capped("#ff58a8"))
        .Backdropped(Rgb.FromHex("#1b0e2e"));

    private static void RiftWeaverPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, sh - chest);
            float dy = side > 0f ? -0.14f : -0.02f;
            float dx = side > 0f ? 0.34f : 0.42f;
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, dx, dy + lift) + (toward * 0.26f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.36f, -0.70f));
            Limbs.Aim(u, "hand" + arm, ScreenPlane.Mirrored(u, side, 0.32f, 0.80f) + (toward * 0.26f));
            Hands.Curl(u, "hand" + arm, 22f);
        }
    }

    private static void AttachRiftWeaverKit(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Trim, Hem = MaterialSlot.Trim,
                Shadow = MaterialSlot.Abyss, Tail = champion ? 0f : 0.78f,
                Band = elite ? MaterialSlot.Trim : null, Plating = elite ? MaterialSlot.Armor : null,
                MantleSweep = 230f, ShoulderMantle = MaterialSlot.Hide,
            },
            Faces.Executioner("#d47aff", "#f6ebff"),
            new VoidHornCrown
            {
                Seat = Seat.On("head"), Anchor = new Vector3(0f, 1.72f, 0.01f), Behind = 0.02f,
                Size = champion ? 1.38f : elite ? 1.12f : 0.90f,
                Horn = MaterialSlot.Trim, Trim = MaterialSlot.Energy,
            },
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = elite ? null : MaterialSlot.Armor,
                Buckle = elite ? null : MaterialSlot.Trim, Sleeves = Sides.Both },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Hide, Collar = false,
                Hem = champion ? 0.16f : 0.34f, Torn = true, Flare = champion ? 1.85f : 1.45f });

        AttachRiftWeaverArmor(u, elite, champion);
    }

    private static void AttachRiftWeaverArmor(UnitBuild u, bool elite, bool champion)
    {
        if (elite)
        {
            u.With(
                new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                    Belt = MaterialSlot.Trim, Width = 0.90f },
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Screen = true,
                    Plate = MaterialSlot.Armor, Size = 1.08f },
                new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim });
        }
        else
        {
            u.With(new GiltCuffs());
        }

        if (!champion) return;
        Matrix4x4 back = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.56f, 0f), behind: 0.16f);
        Vector2[] spire = [V(0.10f, -0.06f), V(0.32f, 0.12f), V(0.42f, 0.44f), V(0.22f, 0.28f), V(0.12f, 0.08f)];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Armor, 0.044f, 0.008f, spire), Id, back);
        u.Rigid("spine.003", Spike(MaterialSlot.Trim, 0.044f, 0.34f, 6), At(0f, 0.26f, 0f) * back);
    }

    private static void AttachSummoningRiftOrb(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 orb = At(-0.10f, 0.16f, 0.08f)
            * ViewerFrame.On(u, "hand.R", u.Rig.Tail[u.Rig["hand.R"]]);
        float r = champion ? 0.115f : elite ? 0.102f : 0.090f;
        u.Rigid("hand.R", Ball(MaterialSlot.Abyss, r, 14), orb);
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Energy, r + 0.020f, 0.026f, 20, 8).Moved(Rot(85f)), orb);

        if (elite)
        {
            u.Rigid("hand.R", Torus.Of(MaterialSlot.Trim, r + 0.048f, 0.024f, 24, 8)
                .Moved(Rot(85f)), At(0f, 0f, -0.008f) * orb);
        }
        if (champion)
        {
            u.Rigid("hand.R", Torus.Of(MaterialSlot.Lava, r + 0.078f, 0.024f, 24, 8)
                .Moved(Rot(85f)), At(0f, 0f, -0.016f) * orb);
        }

        float orbit = champion ? 0.215f : elite ? 0.185f : 0.155f;
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.044f, 8),
                At(side * orbit, 0.06f, 0.02f) * orb);
            if (elite)
            {
                u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.042f, 8),
                    At(side * orbit * 0.72f, -0.14f, 0.02f) * orb);
            }
        }
    }
}
