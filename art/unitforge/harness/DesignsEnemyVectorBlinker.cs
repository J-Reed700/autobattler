using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Chrono-Vector Blinker (<c>enemy_vector_blinker</c>): a sleek phase-cloak assassin crouching in a twin-dagger
/// sprint stance, clad in gunmetal aero-leathers under a swept visor helm, wielding twin cyan-and-amber chrono
/// daggers with swept dorsal thruster fins and flickering energy-scarf streams. Elite adds aero shoulder plates,
/// forearm bracers, box tassets, secondary glowing thruster fins, and longer notched chrono blades; Champion crowns
/// the helm with a swept vector blade crest, sweeps a tattered twin-panel energy-trimmed phase cloak, expands the
/// dorsal thruster-fin array with blazing exhaust flares, and upgrades to massive twin phase great-daggers.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyVectorBlinker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.06f : 1f;
        var u = StyleChronoVector(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.94f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.95f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.96f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.06f, 1.06f, "hand.L", "hand.R")
            .Bones(1.20f, 1.04f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Tilt("spine.001", 8f).Tilt("spine.002", 8f)
            .Scaled(0.96f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 40f, headOn: true);
        VectorBlinkerPose(u);
        AttachVectorBlinkerKit(u, elite, champion);
        return u;
    }

    private static void VectorBlinkerPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, sh - chest);
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.35f, -0.34f + lift) + (toward * 0.16f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.50f, -0.34f));
            Hands.Curl(u, "hand" + arm, 75f);
        }
    }

    private static void AttachVectorBlinkerKit(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new GearCrestHelm
            {
                CrestSize = 0f, Metal = MaterialSlot.Gunmetal, Crest = MaterialSlot.Trim,
                Visor = MaterialSlot.Abyss, VisorReach = 0.56f,
            },
            Faces.VectorSlashVisor(),
            new Cuirass
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Width = 0.86f,
            },
            new CrossedStraps
            {
                Standoff = 0.040f, Width = 0.84f, Girth = 1.40f,
                Plates = elite ? MaterialSlot.Armor : null,
            },
            new ShinGuards
            {
                Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                Knees = elite ? MaterialSlot.Trim : null, Sweep = 210f, Girth = 1.15f,
            });

        AttachVectorBlinkerFins(u, elite, champion);
        u.With([.. VectorBlinkerDaggers(u, elite, champion)]);

        if (elite)
        {
            u.With(
                new PlatePauldrons
                {
                    Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor,
                    Trim = MaterialSlot.Trim, Lames = 2, Size = 0.90f, Tip = 36f, Droop = 42f,
                },
                new LimbPlate
                {
                    Bone = "forearm.L", Span = new(0.16f, 0.80f), Radii = new(0.062f, 0.052f),
                    Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim,
                },
                new BoxTassets { Plate = MaterialSlot.Gunmetal, Edge = MaterialSlot.Trim, Lames = 1 });
        }
        if (!champion) return;
        u.With(
            new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = 0.18f },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Energy, Collar = false,
                Hem = 0.28f, Torn = true, Flare = 1.72f, Panels = 2,
            });
    }

    private static void AttachVectorBlinkerFins(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.42f, -0.12f);
        float s = champion ? 1.38f : elite ? 1.18f : 1f;
        Vector2[] upperFin = [V(0.10f, -0.02f), V(0.34f * s, 0.18f * s), V(0.42f * s, 0.34f * s),
            V(0.20f * s, 0.22f * s), V(0.10f, 0.08f)];
        Vector2[] glowEdge = [V(0.22f * s, 0.16f * s), V(0.42f * s, 0.34f * s), V(0.46f * s, 0.30f * s),
            V(0.28f * s, 0.12f * s)];
        // Symmetrical swept thruster fins with dual cyan/amber energy scarf blades.
        u.Rigid("spine.003", Slab(MaterialSlot.Armor, 0.030f, 0.006f, upperFin), back);
        u.Rigid("spine.003", Slab(MaterialSlot.Armor, 0.030f, 0.006f, upperFin), Mirror * back);
        u.Rigid("spine.003", Slab(MaterialSlot.Energy, 0.024f, 0.004f, glowEdge), At(0f, 0f, -0.015f) * back);
        u.Rigid("spine.003", Slab(MaterialSlot.Lava, 0.024f, 0.004f, glowEdge), At(0f, 0f, -0.015f) * Mirror * back);
        if (!elite) return;
        Vector2[] lowerFin = [V(0.12f, -0.10f), V(0.36f * s, -0.04f), V(0.46f * s, 0.08f * s), V(0.14f, -0.02f)];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Gunmetal, 0.028f, 0.006f, lowerFin), Id, back);
    }

    private static LongKnife[] VectorBlinkerDaggers(UnitBuild u, bool elite, bool champion)
    {
        Vector2[] notched = [V(1f, 0f), V(1.1f, 0.65f), V(0.75f, 0.75f), V(0f, 1f), V(-0.85f, 0.78f), V(-0.9f, 0f)];
        return [.. new[] { 1f, -1f }.Select(side => new LongKnife
        {
            Hand = side > 0f ? "hand.L" : "hand.R",
            Point = ScreenPlane.Mirrored(u, side, 0.34f, -0.94f) + (ScreenPlane.Toward(u) * 0.10f),
            Face = ScreenPlane.Toward(u),
            Blade = champion ? new(0.56f, 0.135f) : elite ? new(0.45f, 0.110f) : new(0.35f, 0.088f),
            Outline = elite ? notched : LongKnife.Knife,
            Thickness = elite ? 0.022f : 0.018f,
            Steel = side > 0f ? MaterialSlot.Energy : MaterialSlot.Lava,
            Fuller = elite ? MaterialSlot.Plate : null,
            Fittings = MaterialSlot.Trim,
            Guard = 0.078f,
            Grip = MaterialSlot.Gunmetal,
            Cup = 0f,
        })];
    }
}
