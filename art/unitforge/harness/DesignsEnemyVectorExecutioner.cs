using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Chrono-Vector Executioner (<c>enemy_vector_executioner</c>): an imposing elite syndicate killer clad in heavy
/// gunmetal and slate aero-plate with a horned electric-cyan cyber-visor, twin swept wing-like jet-blades mounted on
/// the back, and a massive energized chrono executioner greatsword gripped in the right fist. Elite adds double-lamed
/// pauldrons, rerebraces, armored jet-blade wing-roots and thruster cowls, glowing wingtip emitters, and a banded
/// elongated greatsword; Champion enlarges the swept cyber-horns with a vector crown crest, sweeps a tattered
/// gunmetal-and-amber cape, ignites twin afterburner flares beneath a dorsal tail fin, and supercharges the
/// executioner greatsword with a blazing electric-cyan wedge edge.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyVectorExecutioner(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleChronoVector(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.04f * girth, 1.03f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.18f, 1.18f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.12f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        VectorExecutionerPose(u);
        AttachVectorExecutionerKit(u, tier, elite, champion);
        return u;
    }

    private static void VectorExecutionerPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.46f, -0.04f, 0.88f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.58f, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.60f, -0.14f, 0.78f));
        Hands.Curl(u, "hand.L", 76f);
    }

    private static void AttachVectorExecutionerKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new CyberHelm
            {
                Armor = MaterialSlot.Armor, Plate = MaterialSlot.Gunmetal,
                Crest = true, Accent = MaterialSlot.Trim,
            },
            Faces.VectorCyberVisor(),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.06f, Keel = null,
                Plackart = MaterialSlot.Gunmetal,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = elite ? 2 : 1,
                Size = champion ? 1.14f : elite ? 1.04f : 0.94f, Tip = 34f,
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, ClosedCuff = true },
            new Tassets
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                Size = 0.92f, Tabard = MaterialSlot.Cloth,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.18f : 1f,
            },
            new DeltaWingPack
            {
                MountY = 1.40f, Behind = 0.22f,
                Span = champion ? 0.72f : elite ? 0.62f : 0.52f,
                NozzleLength = champion ? 0.24f : elite ? 0.20f : 0.17f,
                Wing = MaterialSlot.Plate, Casing = MaterialSlot.Gunmetal, Stripe = MaterialSlot.Energy,
                Nozzle = MaterialSlot.Gunmetal, Core = MaterialSlot.Lava,
                RootPlate = elite ? MaterialSlot.Armor : null,
                Cowl = elite ? MaterialSlot.Armor : null,
                TipLight = elite ? MaterialSlot.Energy : null,
                TailFin = 0f,
                Flare = champion ? 0.26f : elite ? 0.14f : 0f,
            },
            VectorExecutionerGreatsword(tier));

        // Swept cyber-horns flanking the executioner's visor helm.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.74f, 0f));
        float h = champion ? 1.32f : elite ? 1.14f : 0.96f;
        Vector3[] horn = new Curve(
            new(0.085f, 0.02f, 0.01f), new(0.18f * h, 0.12f * h, 0f),
            new(0.24f * h, 0.26f * h, -0.02f), new(0.16f * h, 0.36f * h, -0.02f)).Path(5);
        Symmetry.Pair(u, "head", [
            Tube(MaterialSlot.Plate, horn, [0.030f, 0.026f, 0.020f, 0.014f, 0.008f], 6),
            Ball(MaterialSlot.Trim, 0.024f, 6).Moved(At(horn[0])),
        ], Id, head);

        if (elite) u.With(new Rerebraces { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim });
        if (!champion) return;
        u.With(
            new VectorCrest { Metal = MaterialSlot.Trim, Edge = MaterialSlot.Energy, Height = 0.18f },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.24f, Torn = true, Flare = 1.84f, Panels = 2,
            });
    }

    private static WedgeGreatsword VectorExecutionerGreatsword(Tier tier) => tier switch
    {
        Tier.Standard => new WedgeGreatsword
        {
            Hand = "hand.R", Aim = new(-0.50f, 0.84f, 0.22f),
            Length = 0.84f, TipWidth = 0.105f, Banded = false, Energised = false,
            Blade = MaterialSlot.Plate, Stripe = MaterialSlot.Energy, Guard = MaterialSlot.Trim,
            Edge = MaterialSlot.Energy, Haft = MaterialSlot.Gunmetal,
        },
        Tier.Elite => new WedgeGreatsword
        {
            Hand = "hand.R", Aim = new(-0.50f, 0.84f, 0.22f),
            Length = 0.94f, TipWidth = 0.120f, Banded = true, Energised = true,
            Blade = MaterialSlot.Plate, Stripe = MaterialSlot.Lava, Guard = MaterialSlot.Trim,
            Edge = MaterialSlot.Energy, Haft = MaterialSlot.Gunmetal,
        },
        _ => new WedgeGreatsword
        {
            Hand = "hand.R", Aim = new(-0.50f, 0.84f, 0.22f),
            Length = 1.06f, TipWidth = 0.138f, Banded = true, Energised = true,
            Blade = MaterialSlot.Armor, Stripe = MaterialSlot.Lava, Guard = MaterialSlot.Trim,
            Edge = MaterialSlot.Energy, Haft = MaterialSlot.Gunmetal,
        },
    };
}
