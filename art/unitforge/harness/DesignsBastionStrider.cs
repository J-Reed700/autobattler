using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Bastion Strider (<c>aegis_paladin_mech</c>): a towering long-legged bipedal Aegis mech with a wide cobalt hull
/// carapace inlaid with a white chevron plate, a glowing cyan glass cockpit dome with a crisp symmetric sensor
/// slit, twin symmetrical back antenna masts with glowing hex emitters, and heavy hydraulic piston arms whose
/// massive white piston fists hang cleanly down to knee level. Elite adds broader layered shoulder pauldrons with
/// upright shield fins, tall knee pylons, hull flank plates, and cyan arc shield coils on the forearms; Champion
/// adds a swept crowning carapace arch, an arc hex-halo bridging both antenna masts, and dual heavy gauntlets.
/// </summary>
public static partial class Designs
{
    private static UnitBuild BastionStrider(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head", "spine.002", "spine.003"],
                ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.24f * girth, 0.96f, "spine.001", "spine.002", "spine.003")
            .Bones(1.12f * girth, 1.12f, "upper_arm.L", "upper_arm.R")
            .Bones(1.22f * girth, 1.24f, "forearm.L", "forearm.R")
            .Bones(1.12f * girth, 1.16f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.18f, 1.18f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("neck", 1f, 0.35f)
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5f86b0")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c9d3dc")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#d8a948"))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#4a5262")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e1622")))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
            .Style(MaterialSlot.Energy, Kit.Ember("#5ff2ff"))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Glow(Rgb.FromHex("#5ff2ff"))
            .Scaled(tier.Size() * 1.42f);
        AlignChest(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        StriderArms(u);
        AttachStriderKit(u, elite, champion);
        return u;
    }

    private static void AlignChest(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        var (clip, phase) = Posing.Stance(u);
        Vector3 across = ScreenPlane.Across(u);
        for (int pass = 0; pass < 2; pass++)
        {
            Vector3 line = Vector3.Normalize(Limbs.Head(u, "upper_arm.L") - Limbs.Head(u, "upper_arm.R"));
            Matrix4x4 frame = Posing.Rotation(u.Joints(clip, phase)[u.Rig["spine.003"]] * u.Turn(clip));
            Matrix4x4.Invert(frame, out Matrix4x4 inverse);
            Quaternion swing = Kit.Between(line, across);
            Quaternion local = Quaternion.CreateFromRotationMatrix(
                frame * Matrix4x4.CreateFromQuaternion(swing) * inverse);
            u.Tilt("spine.003", Quaternion.Normalize(Quaternion.Concatenate(local, u.TiltOf("spine.003"))));
        }
    }

    /// <summary>
    /// Symmetrical mech stance: upper arms flared clearly outboard of the hull, forearms hanging down so the piston
    /// fists hang at knee height with crisp separation from both forearms and legs.
    /// </summary>
    private static void StriderArms(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, shoulder - chest);
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.38f, -0.88f + lift)
                + (ScreenPlane.Toward(u) * 0.14f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.58f, -0.16f));
            Hands.Curl(u, "hand" + arm, 80f);
        }
    }

    private static void AttachStriderKit(UnitBuild u, bool elite, bool champion)
    {
        AttachStriderHull(u, elite);
        AttachStriderCockpit(u, champion);
        AttachStriderMasts(u, elite, champion);
        AttachStriderArms(u, elite, champion);
        AttachStriderLegs(u, elite);
        if (champion)
        {
            u.With(new HexHalo
            {
                Centre = new Vector3(0f, 1.90f, -0.18f),
                Face = ScreenPlane.Toward(u),
                Radius = 0.40f,
                Span = 74f,
                Shard = 0.068f,
                Plate = MaterialSlot.Stone,
                Edge = MaterialSlot.Trim,
                Inlay = null,
                Band = MaterialSlot.Trim,
                Lean = 12f,
                Upright = true,
            });
        }
    }

    private static void AttachStriderHull(UnitBuild u, bool elite)
    {
        Matrix4x4 hull = ViewerFrame.On(u, "spine.002", new Vector3(0f, 1.29f, 0f), 0f);
        u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.45f, 0.38f, 0.36f, 0.04f), hull);
        u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, 0.24f, 0.14f, 0.26f, 0.02f), At(0f, -0.2f, 0f) * hull);
        u.Rigid("spine.002", Box(MaterialSlot.Trim, 0.46f, 0.045f, 0.355f, 0.008f), At(0f, -0.15f, 0f) * hull);
        Vector2[] chevron =
        [
            V(-0.18f, 0.08f), V(0f, -0.05f), V(0.18f, 0.08f),
            V(0.18f, 0.15f), V(0f, 0.02f), V(-0.18f, 0.15f),
        ];
        u.Rigid("spine.002", Slab(MaterialSlot.Plate, 0.045f, 0.01f, chevron), At(0f, -0.04f, 0.175f) * hull);

        if (!elite) return;
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.12f, 0.3f, 0.36f, 0.024f),
                Rot(0f, 0f, -side * 10f) * At(side * 0.22f, 0.05f, 0f) * hull);
            u.Rigid("spine.002", Box(MaterialSlot.Plate, 0.13f, 0.09f, 0.37f, 0.014f),
                Rot(0f, 0f, -side * 10f) * At(side * 0.22f, 0.15f, 0f) * hull);
        }
    }

    private static void AttachStriderCockpit(UnitBuild u, bool champion)
    {
        Seat head = Seat.On("head").Then(At(0f, -0.08f, 0.035f));
        head.Rigid(u, Dome(MaterialSlot.Armor, 0.148f, 0.11f, seg: 18, lip: 0.06f), At(0f, 1.65f, -0.02f));
        head.Rigid(u, Box(MaterialSlot.Trim, 0.26f, 0.03f, 0.21f, 0.006f), At(0f, 1.595f, 0.015f));
        head.Rigid(u, Ball(MaterialSlot.Crystal, 0.122f, 0.106f, 0.122f, 16, 8), At(0f, 1.685f, 0.036f));
        head.Rigid(u, Box(MaterialSlot.Abyss, 0.184f, 0.068f, 0.048f, 0.006f), At(0f, 1.675f, 0.14f));
        u.With(Faces.MechVisor(new Vector3(0f, 1.675f, 0.166f), divided: true) with { Seat = head });

        if (!champion) return;
        Vector2[] arch =
        [
            V(-0.2f, 0.02f), V(-0.14f, 0.17f), V(0f, 0.21f), V(0.14f, 0.17f),
            V(0.2f, 0.02f), V(0.13f, 0.06f), V(0f, 0.13f), V(-0.13f, 0.06f),
        ];
        head.Rigid(u, Slab(MaterialSlot.Armor, 0.14f, 0.016f, arch), At(0f, 1.69f, -0.055f));
        head.Rigid(u, Slab(MaterialSlot.Trim, 0.148f, 0.008f,
            [V(-0.16f, 0.15f), V(0f, 0.215f), V(0.16f, 0.15f), V(0.13f, 0.12f), V(0f, 0.175f), V(-0.13f, 0.12f)]),
            At(0f, 1.69f, -0.05f));
    }

    private static void AttachStriderMasts(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.48f, 0f), 0.18f);
        float mastH = champion ? 0.44f : elite ? 0.42f : 0.38f;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 foot = new(side * 0.28f, 0f, 0f);
            Vector3 tip = new(side * 0.32f, mastH, 0f);
            u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.075f, 0.12f, 0.075f, 0.01f), At(foot) * frame);
            u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal, [foot, tip], [0.028f, 0.02f], 8), frame);
            u.Rigid("spine.003", Cyl(MaterialSlot.Trim, 0.036f, 0.024f, 8), At(foot + new Vector3(side * 0.018f,
                mastH * 0.62f, 0f)) * frame);
            u.Rigid("spine.003", Slab(MaterialSlot.Energy, 0.026f, 0.004f, Polygons.Regular(6, 0.054f)),
                At(tip + new Vector3(0f, 0.038f, 0f)) * frame);
        }
    }

    private static void AttachStriderArms(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 shoulder = Symmetry.ChestFrame(u, 1.495f, 0f);
        Symmetry.Pair(u, "spine.003",
            Box(elite ? MaterialSlot.Plate : MaterialSlot.Armor, elite ? 0.22f : 0.16f,
                elite ? 0.18f : 0.13f, elite ? 0.25f : 0.19f, 0.024f),
            Rot(0f, 0f, -18f) * At(0.305f, 0f, 0f), shoulder);
        Symmetry.Pair(u, "spine.003",
            Box(MaterialSlot.Trim, elite ? 0.23f : 0.17f, 0.034f, elite ? 0.26f : 0.2f, 0.008f),
            Rot(0f, 0f, -18f) * At(0.315f, -0.06f, 0f), shoulder);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003",
                Box(MaterialSlot.Armor, 0.17f, 0.12f, 0.22f, 0.02f),
                Rot(0f, 0f, -26f) * At(0.355f, -0.11f, 0f), shoulder);
            Symmetry.Pair(u, "spine.003",
                Slab(MaterialSlot.Plate, 0.15f, 0.012f,
                    V(-0.04f, 0f), V(0.06f, 0f), V(0.08f, 0.14f), V(0.01f, 0.16f)),
                Rot(0f, 0f, -26f) * At(0.385f, 0.045f, 0.05f), shoulder);
        }

        foreach (string side in new[] { ".L", ".R" })
        {
            u.With(new PistonFist
            {
                Side = side,
                Size = champion ? 1.26f : elite ? 1.16f : 1f,
                Fist = MaterialSlot.Plate,
                Piston = MaterialSlot.Gunmetal,
                Casing = MaterialSlot.Armor,
                Coils = elite ? MaterialSlot.Crystal : null,
                HeavyGauntlet = champion,
            });
        }
    }

    private static void AttachStriderLegs(UnitBuild u, bool elite)
    {
        u.With(
            new LimbPlate
            {
                Bone = "thigh.L",
                Span = new(0.14f, 0.86f),
                Radii = new(elite ? 0.112f : 0.094f, elite ? 0.094f : 0.078f),
                Plate = MaterialSlot.Armor,
                Rim = MaterialSlot.Trim,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor,
                Trim = MaterialSlot.Trim,
                Knee = elite ? MaterialSlot.Plate : MaterialSlot.Armor,
                Pointed = true,
                Sabatons = elite ? 1.28f : 1.1f,
            });
        u.Rigid("hips", Box(MaterialSlot.Gunmetal, 0.38f, 0.16f, 0.28f, 0.02f), At(0f, 0.96f, 0f));
        u.Rigid("hips", Box(MaterialSlot.Trim, 0.40f, 0.036f, 0.29f, 0.008f), At(0f, 1.03f, 0f));
        u.Pair("hips", Box(MaterialSlot.Armor, 0.08f, 0.18f, 0.22f, 0.014f),
            Rot(0f, 0f, 14f) * At(0.185f, 0.91f, 0.01f));
        u.Pair("foot.L", Slab(MaterialSlot.Gunmetal, 0.048f, 0.008f, Polygons.Regular(6, 0.12f)).Moved(Rot(90)),
            At(0.089f, 0.024f, 0.07f));
        if (elite)
        {
            u.Pair("shin.L", Box(MaterialSlot.Plate, 0.095f, 0.27f, 0.095f, 0.014f), At(0.089f, 0.56f, 0.068f));
            u.Pair("shin.L", Box(MaterialSlot.Crystal, 0.048f, 0.095f, 0.024f, 0.004f), At(0.089f, 0.58f, 0.11f));
        }
    }
}
