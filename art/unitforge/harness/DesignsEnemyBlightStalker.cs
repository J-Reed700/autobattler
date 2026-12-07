using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Blighted Eclipse Stalker (<c>enemy_blight_stalker</c>): a crouching crescent-hooded assassin in obsidian and
/// verdigris leather with toxic-emerald cowl eyes and reverse-grip curved venom-etched daggers angled down and
/// outward. Elite adds layered verdigris shoulder plates with low hunched bone ridges, forearm bracers, box tassets,
/// bone knee guards, and longer glowing-edged curved daggers; Champion crowns the deep cowl with curved bone
/// crescent horns, sweeps a tattered obsidian-verdigris cloak, and upgrades to massive curved venom scimitars.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBlightStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleBlightEclipse(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.95f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.98f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.08f, 1.08f, "hand.L", "hand.R")
            .Bones(1.22f, 1.06f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Tilt("spine.001", 8f).Tilt("spine.002", 8f)
            .Scaled(0.96f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 42f, headOn: true);
        BlightStalkerPose(u);
        AttachBlightStalkerKit(u, elite, champion);
        return u;
    }

    private static void BlightStalkerPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, sh - chest);
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.36f, -0.34f + lift) + (toward * 0.16f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.52f, -0.32f));
            Hands.Curl(u, "hand" + arm, 75f);
        }
    }

    private static void AttachBlightStalkerKit(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Trim, Hem = MaterialSlot.Trim,
                Shadow = MaterialSlot.Abyss, Tail = champion ? 0f : 0.72f,
                Band = elite ? MaterialSlot.Bone : null, MantleSweep = 215f,
            },
            Faces.BlightCowlEyes(),
            new Cuirass
            {
                Plate = MaterialSlot.Hide, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Width = 0.88f,
            },
            new ShinGuards
            {
                Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                Knees = elite ? MaterialSlot.Bone : null, Sweep = 210f, Girth = 1.18f,
            });

        u.With([.. BlightStalkerDaggers(u, elite, champion)]);

        if (elite)
        {
            if (!champion)
            {
                // Clean side-anchored curved bone brow horns springing from the sides of the Elite hood.
                Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.74f, 0.02f), 0.01f);
                foreach (float side in new[] { -1f, 1f })
                {
                    Vector3[] horn =
                    [
                        new(side * 0.095f, -0.01f, 0.02f),
                        new(side * 0.165f, 0.01f, 0.03f),
                        new(side * 0.215f, 0.085f, 0.02f),
                        new(side * 0.195f, 0.165f, 0.01f),
                    ];
                    u.Rigid("head", Tube(MaterialSlot.Bone, horn, [0.026f, 0.022f, 0.016f, 0.006f], 8), brow);
                    u.Rigid("head", Ball(MaterialSlot.Trim, 0.024f, 8), At(horn[0]) * brow);
                }
            }
            u.With(
                new PlatePauldrons
                {
                    Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor,
                    Trim = MaterialSlot.Trim, Lames = 2, Size = champion ? 1.02f : 0.94f, Tip = 36f, Droop = 42f,
                },
                new LimbPlate
                {
                    Bone = "forearm.L", Span = new(0.16f, 0.80f), Radii = new(0.062f, 0.052f),
                    Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim,
                },
                new BoxTassets { Plate = MaterialSlot.Hide, Edge = MaterialSlot.Trim, Lames = champion ? 2 : 1 });
        }
        if (!champion) return;
        u.With(
            new VoidHornCrown { Size = 1.12f, Anchor = new Vector3(0f, 1.74f, 0.01f), Behind = 0.01f, Horn = MaterialSlot.Bone, Trim = MaterialSlot.Energy },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Energy, Collar = false,
                Hem = 0.26f, Torn = true, Flare = 1.82f,
            });
    }

    private static VoidBlade[] BlightStalkerDaggers(UnitBuild u, bool elite, bool champion) =>
        [.. new[] { 1f, -1f }.Select(side => new VoidBlade
        {
            Hand = side > 0f ? "hand.L" : "hand.R",
            Point = ScreenPlane.Mirrored(u, side, 0.36f, -0.92f) + (ScreenPlane.Toward(u) * 0.10f),
            Face = ScreenPlane.Toward(u),
            CurveSide = side,
            Length = champion ? 0.58f : elite ? 0.46f : 0.36f,
            Width = champion ? 0.115f : elite ? 0.095f : 0.080f,
            Thickness = elite ? 0.022f : 0.018f,
            Blade = MaterialSlot.Bone,
            Edge = MaterialSlot.Energy,
            Guard = MaterialSlot.Trim,
            Haft = MaterialSlot.Gunmetal,
        })];
}
