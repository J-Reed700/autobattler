using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Chrono-Vector Lancer (<c>enemy_vector_lancer</c>): a disciplined armored chrono-lancer in gunmetal and slate
/// aero-plate with a swept angular cyan visor helm, streamlined high collar, and a forward-swept chrono mag-lance
/// braced diagonally across the front. Standard keeps a clean, sleek lancer profile; Elite adds layered 2-lame
/// pauldrons, rerebraces, box tassets, a glowing chest chrono-chevron, and a cohesive anchored dorsal Chrono-Vector
/// stabilizer rail harness with cyan-tipped chevron pylons; Champion crowns the helm with a blazing swept vector
/// blade crest, expands the dorsal rail harness with a glowing cyan chrono-arc halo, drapes a torn commander cloak,
/// and supercharges the lance tip with glowing cyan energy and four amber coils.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyVectorLancer(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.16f : elite ? 1.08f : 1f;
        var u = StyleChronoVector(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.98f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(0.98f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.98f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.14f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.02f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        VectorLancerPose(u);
        AttachVectorLancerKit(u, tier, elite, champion);
        return u;
    }

    private static void VectorLancerPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.52f, -0.02f, 0.84f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.58f, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.52f, -0.18f, 0.80f));
        Hands.Curl(u, "hand.L", 74f);
    }

    private static void AttachVectorLancerKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new GearCrestHelm
            {
                CrestSize = 0f, Metal = MaterialSlot.Armor, Crest = MaterialSlot.Trim,
                Visor = MaterialSlot.Abyss, VisorReach = 0.56f,
            },
            Faces.VectorSlashVisor(),
            champion
                ? new FlameBladeCrest
                {
                    Crown = new Vector3(0f, 1.84f, 0f), Metal = MaterialSlot.Trim, Height = 0.30f, Lean = 30f,
                }
                : new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = elite ? 0.18f : 0.13f },
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Width = champion ? 1.18f : elite ? 1.10f : 1.02f, Keel = null,
                BoldCollar = elite, Plackart = MaterialSlot.Gunmetal,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = champion ? 3 : elite ? 2 : 1,
                Size = champion ? 1.16f : elite ? 1.02f : 0.90f, Tip = 34f,
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, ClosedCuff = true },
            new Tassets
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                Size = elite ? 0.94f : 0.88f, Tabard = MaterialSlot.Cloth,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = champion ? 1.24f : elite ? 1.14f : 1f,
            },
            VectorLancerWeapon(tier));

        AttachVectorRailHarness(u, elite, champion);
    }

    private static void AttachVectorRailHarness(UnitBuild u, bool elite, bool champion)
    {
        // Cohesive Chrono-Vector progression: sleek armored collar (T1) -> anchored dorsal Chrono-Vector rail harness
        // (T2) -> expanded dorsal rail harness + glowing cyan chrono-arc crest & commander cloak (T3).
        u.With(new HighCollar
        {
            Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
            Height = champion ? 1.62f : elite ? 1.56f : 1.51f, Flare = elite ? 1.12f : 1.04f,
        });
        if (!elite) return;

        // Glowing cyan chrono-chevron emblem on the chestplate.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.33f, 0.175f, "spine.002");
        float cw = champion ? 0.105f : 0.085f;
        u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.030f, 0.005f,
            [V(0f, cw * 1.15f), V(cw, 0f), V(0f, -cw * 1.15f), V(-cw, 0f)]), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.038f, 0.004f,
            [V(0f, cw * 0.78f), V(cw * 0.65f, 0f), V(0f, -cw * 0.78f), V(-cw * 0.65f, 0f)]), chest);

        u.With(
            new Rerebraces { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim },
            new BoxTassets { Plate = MaterialSlot.Gunmetal, Edge = MaterialSlot.Trim, Lames = champion ? 2 : 1 });

        // Anchored symmetrical Chrono-Vector dorsal rail harness (NO random jet pods or mismatched double wings).
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.46f, -0.17f, "spine.003");
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, champion ? 0.34f : 0.28f, 0.22f, 0.10f, 0.012f), back);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, champion ? 0.26f : 0.22f, 0.034f, 0.112f, 0.006f), At(0f, 0.07f, 0f) * back);
        float s = champion ? 1.28f : 1f;
        Vector2[] rail =
        [
            V(0.12f, -0.02f), V(0.36f * s, 0.12f * s), V(0.48f * s, 0.30f * s),
            V(0.36f * s, 0.34f * s), V(0.12f, 0.11f),
        ];
        Vector2[] railTrim =
        [
            V(0.16f, 0.06f), V(0.37f * s, 0.31f * s), V(0.45f * s, 0.28f * s), V(0.16f, 0.01f),
        ];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.030f, 0.006f, rail),
            Slab(MaterialSlot.Trim, 0.036f, 0.004f, railTrim),
            Box(MaterialSlot.Energy, 0.036f, 0.11f * s, 0.036f, 0.005f)
                .Moved(Rot(0f, 0f, -34f) * At(0.43f * s, 0.29f * s, 0f)),
        ], Id, back);

        if (!champion) return;
        // Champion chrono-arc stabilizer crest bridging cleanly behind the dorsal rail harness + commander cape.
        Vector3[] arc = [.. Enumerable.Range(0, 15).Select(k =>
        {
            float a = MathF.PI * (0.14f + (0.72f * k / 14f));
            return new Vector3(0.44f * MathF.Cos(a), 0.18f + (0.40f * MathF.Sin(a)), -0.02f);
        })];
        u.Rigid("spine.003", Tube(MaterialSlot.Energy, arc, 0.024f, 8), back);
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
            Torn = true, Hem = 0.24f, Flare = 1.92f, Panels = 2,
        });
    }

    private static MagLance VectorLancerWeapon(Tier tier) => tier switch
    {
        Tier.Standard => new MagLance
        {
            Hand = "hand.R", Aim = new(-0.56f, 0.72f, 0.26f),
            Above = 0.76f, Below = 0.34f, HeadRadius = 0.068f, HeadLength = 0.24f,
            Coils = 2, Shaft = MaterialSlot.Gunmetal, Head = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
        },
        Tier.Elite => new MagLance
        {
            Hand = "hand.R", Aim = new(-0.56f, 0.72f, 0.26f),
            Above = 0.88f, Below = 0.38f, HeadRadius = 0.078f, HeadLength = 0.28f,
            Coils = 3, Fins = MaterialSlot.Armor, TipGlow = MaterialSlot.Energy,
            Shaft = MaterialSlot.Gunmetal, Head = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
        },
        _ => new MagLance
        {
            Hand = "hand.R", Aim = new(-0.56f, 0.72f, 0.26f),
            Above = 1.00f, Below = 0.42f, HeadRadius = 0.088f, HeadLength = 0.32f,
            Coils = 4, Fins = MaterialSlot.Trim, TipGlow = MaterialSlot.Energy,
            Shaft = MaterialSlot.Gunmetal, Head = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
        },
    };
}
