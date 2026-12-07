using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Null Reaver (<c>enemy_null_reaver</c>): a grim hooded Null-Reaper Concord executioner-reaver on <c>Ual</c>.
/// Draped in matte obsidian-black armor, a tattered silver-lined cloak, and a deep pointed cowl with piercing
/// crimson-violet eyes burning in shadow, gripping twin outward-facing curved crescent void-scythes with harsh
/// crimson-violet cutting edges sweeping away from the body in flared silver-trimmed gauntlets. Elite plates the hood,
/// shoulders, shins, and chest straps, widens the tattered cloak, and lengthens the twin void-scythes with inner
/// barbs; Champion unleashes massive blazing twin great-crescent void-scythes, flared obsidian shoulder fins, and a
/// soaring inverted silver-and-crimson Void horn crown above the hood.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyNullReaver(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = NullReaperPalette(new UnitBuild(Ual, UnitFaction.Void))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Abyss))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, ["foot.L", "foot.R", "toe.L", "toe.R"])
            .Bones(1f, 0.72f, "shoulder.L", "shoulder.R")
            .Bones(0.96f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.02f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.06f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(0.98f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 38f, headOn: true);
        NullReaverPose(u);
        AttachNullReaverGarb(u, elite, champion);
        AttachNullReaverScythes(u, tier, elite, champion);
        return u;
    }

    private static void NullReaverPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.30f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.30f, rise) + (ScreenPlane.Toward(u) * 0.24f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.46f, -0.54f));
        }
    }

    private static void AttachNullReaverGarb(UnitBuild u, bool elite, bool champion)
    {
        Seat hood = Seat.On("head").Resized(new Vector3(0f, 1.50f, 0f), elite ? 1.22f : 1.16f);
        u.With(
            new DeepCowl
            {
                Seat = hood, Cloth = MaterialSlot.Cloth, Shadow = MaterialSlot.Abyss,
                Rim = MaterialSlot.Armor, Band = elite ? MaterialSlot.Trim : MaterialSlot.Plate,
                Hem = MaterialSlot.Plate, Tail = elite ? 1.35f : 1.18f,
                Plating = elite ? MaterialSlot.Armor : null,
                MantleDepth = 0.92f, MantleWidth = 0.78f, MantleSweep = 225f,
            },
            Faces.NullCowlEyes() with { Seat = hood },
            new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal,
                Width = 0.84f },
            new CrossedStraps
            {
                Leather = MaterialSlot.Gunmetal, Plates = elite ? MaterialSlot.Plate : MaterialSlot.Armor,
                Standoff = 0.044f, Width = 0.82f, Girth = 1.45f,
            },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Torn = true,
                Hem = champion ? 0.28f : elite ? 0.48f : 0.66f,
                Flare = champion ? 1.72f : elite ? 1.50f : 1.32f,
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim });
        AttachNullReaverUpgrades(u, hood, elite, champion);
    }

    private static void AttachNullReaverUpgrades(UnitBuild u, Seat hood, bool elite, bool champion)
    {
        if (elite)
        {
            Matrix4x4 pauldronFrame = Symmetry.ChestFrame(u, 1.44f, 0f);
            Symmetry.Pair(u, "spine.003", [
                Ball(MaterialSlot.Armor, 0.115f, 0.095f, 0.125f, 12, 7).Moved(At(0.24f, 0.02f, 0f)),
                Box(MaterialSlot.Trim, 0.11f, 0.022f, 0.13f, 0.005f).Moved(At(0.24f, -0.02f, 0f)),
            ], Id, pauldronFrame);
            u.With(new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                Knees = MaterialSlot.Plate, Sweep = 210f, Girth = 1.12f });
        }
        if (!champion) return;
        u.With(new VoidHornCrown
        {
            Seat = hood, Anchor = new Vector3(0f, 1.76f, -0.02f), Size = 1.32f,
            Horn = MaterialSlot.Plate, Trim = MaterialSlot.Energy,
        });
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.48f, -0.06f);
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Armor, 0.048f, 0.008f,
            V(0.16f, -0.02f), V(0.38f, 0.08f), V(0.44f, 0.28f), V(0.22f, 0.16f)), Id, sh);
    }

    private static void AttachNullReaverScythes(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        float len = tier switch { Tier.Champion => 0.66f, Tier.Elite => 0.54f, _ => 0.42f };
        float sweep = tier switch { Tier.Champion => 0.46f, Tier.Elite => 0.36f, _ => 0.28f };
        foreach (float side in new[] { 1f, -1f })
        {
            AttachOneReaverScythe(u, side, len, sweep, elite, champion);
        }
    }

    private static void AttachOneReaverScythe(
        UnitBuild u, float side, float len, float sweep, bool elite, bool champion)
    {
        string hand = side > 0f ? "hand.L" : "hand.R";
        // Forward-gripped twin reaper scythes: shafts angle outward and upward, while the curved crescent blades
        // sweep OUTWARD and DOWNWARD away from the body (exact opposite of inward-curling blades) across all 3 tiers.
        Vector3 aim = Vector3.Normalize(ScreenPlane.Mirrored(u, side, 0.66f, 0.75f));
        Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, aim), ScreenPlane.Toward(u));
        float root = len * 0.56f;
        u.Rigid(hand, Tube(MaterialSlot.Gunmetal, [new(0f, -0.14f, 0f), new(0f, root + 0.02f, 0f)], 0.016f, 7), fist);
        u.Rigid(hand, Spike(MaterialSlot.Trim, 0.022f, 0.07f, 5), Rot(180f) * At(0f, -0.14f, 0f) * fist);
        u.Rigid(hand, Cyl(MaterialSlot.Trim, 0.032f, 0.055f, 8), At(0f, root, 0f) * fist);

        // In fist space (+Y = aim up-out, +Z = toward viewer), local X points outward-down for side=+1 and
        // inward-up for side=-1, so dir = side sweeps both crescent blades cleanly OUTWARD and DOWNWARD!
        float dir = side;
        Vector2[] blade =
        [
            V(0f, root + 0.04f),
            V(dir * sweep * 0.52f, root + 0.10f),
            V(dir * sweep * 1.02f, root - (len * 0.10f)),
            V(dir * sweep * 1.16f, root - (len * 0.44f)),
            V(dir * sweep * 0.86f, root - (len * 0.72f)),
            V(dir * sweep * 0.88f, root - (len * 0.42f)),
            V(dir * sweep * 0.74f, root - (len * 0.14f)),
            V(dir * sweep * 0.30f, root - 0.01f),
            V(0f, root - 0.03f),
        ];
        if (dir < 0f) Array.Reverse(blade);
        u.Rigid(hand, Slab(MaterialSlot.Plate, 0.022f, 0.006f, blade), fist);

        Vector3[] edge =
        [
            new(dir * sweep * 0.30f, root - 0.01f, 0f),
            new(dir * sweep * 0.74f, root - (len * 0.14f), 0f),
            new(dir * sweep * 0.88f, root - (len * 0.42f), 0f),
            new(dir * sweep * 0.86f, root - (len * 0.72f), 0f),
        ];
        u.Rigid(hand, Tube(MaterialSlot.Energy, edge, champion ? 0.026f : elite ? 0.021f : 0.017f,
            6, 0.55f, Vector3.UnitZ), fist);
        if (elite)
        {
            Vector2[] barb = [V(0f, root + 0.04f), V(-dir * 0.16f, root + 0.12f), V(-dir * 0.07f, root - 0.02f)];
            if (dir > 0f) Array.Reverse(barb);
            u.Rigid(hand, Slab(MaterialSlot.Armor, 0.020f, 0.005f, barb), fist);
        }
        if (champion) u.Rigid(hand, Ball(MaterialSlot.Energy, 0.038f, 8), At(0f, root, 0.024f) * fist);
    }
}
