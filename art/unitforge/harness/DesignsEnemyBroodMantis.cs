using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Brood Mantis (<c>enemy_brood_mantis</c>): a lean predatory Swarm-Flux chitin mantis-stalker on
/// <see cref="InsectRig"/>. Stands reared high on four swift dark-teal chitin legs with a slender banded thorax,
/// glowing violet bio-electric abdomen vents, an angular mantis predator head with luminous electric-cyan compound
/// eyes, and twin jagged plasma-scythe forelimbs crackling with cyan-violet cutting edges. Elite widens into
/// double-serrated plasma-scythes with frost-chitin forearm guards, plates the chest and legs, expands the glowing
/// violet abdomen flux pods, and raises swept brow crests; Champion unleashes towering double-channeled plasma
/// great-scythes with spiked shoulders, a jagged triple-horned predator crown, and a flaring bio-electric winged
/// dorsal mantle with a glowing violet thorax core.
/// </summary>
public static partial class Designs
{
    private static InsectPlan BroodMantisPlan => new()
    {
        Height = 0.56f,
        Tail = -0.84f,
        Waist = -0.10f,
        Chest = 0.06f,
        Neck = 0.78f,
        Snout = 0.98f,
        Span = 0.13f,
        Pairs = [(0.22f, 30f), (-0.02f, 20f), (-0.22f, -26f)],
        Knee = V(0.30f, 0.58f),
        Ankle = V(0.44f, 0.16f),
        Toe = V(0.48f, 0f),
        Brow = new Vector3(0.08f, 0.64f, 0.88f),
        Feeler = new Vector3(0.12f, 0.88f, 0.92f),
    };

    private static UnitBuild EnemyBroodMantis(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var u = SwarmFluxPalette(new UnitBuild(new InsectRig(BroodMantisPlan), UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-22f)
            .Tilt("chest", -64f)
            .Tilt("head", 56f)
            .Scaled(1.04f * tier.Size());

        AttachBroodMantisBody(u, elite, champion);
        AttachBroodMantisLimbsAndHead(u, elite, champion);
        AttachBroodMantisEyes(u, Seat.On("head"), new(0f, 0.56f, 0.92f));
        if (champion) AttachBroodMantisApexMantle(u);
        return u;
    }

    private static void AttachBroodMantisLimbsAndHead(UnitBuild u, bool elite, bool champion) => u.With(
            new JointedLegs
            {
                Start = 3,
                Femur = elite ? 0.060f : 0.044f,
                Tibia = elite ? 0.038f : 0.028f,
                Slot = MaterialSlot.Gunmetal,
                Trim = elite ? MaterialSlot.Plate : null,
            },
            new MantisScythes
            {
                Scale = champion ? 1.30f : elite ? 1.10f : 0.86f,
                BladeWidth = champion ? 1.34f : elite ? 1.18f : 0.94f,
                DoubleSerrated = elite,
                GreatScythe = champion,
                Limb = MaterialSlot.Hide,
                Armor = MaterialSlot.Armor,
                ForearmPlate = MaterialSlot.Trim,
                Blade = MaterialSlot.Plate,
                EdgeGlow = MaterialSlot.Energy,
            },
            new MantisHead
            {
                Centre = new(0f, 0.56f, 0.92f),
                Shell = MaterialSlot.Plate,
                Crest = MaterialSlot.Trim,
                Stalk = MaterialSlot.Hide,
                EyeSocket = MaterialSlot.Abyss,
                Mandible = MaterialSlot.Bone,
                Antenna = MaterialSlot.Energy,
                BrowCrest = elite,
                PredatorCrown = champion,
            });

    private static void AttachBroodMantisBody(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.22f : elite ? 1.14f : 1f;
        float tg = elite ? 0.88f : 1f;
        Vector3[] thorax = [new(0f, 0.56f, 0.02f), new(0f, 0.56f, 0.24f), new(0f, 0.56f, 0.50f), new(0f, 0.56f, 0.72f)];
        u.Rigid("chest", Shape.Sweep(MaterialSlot.Armor, thorax, [0.105f * tg, 0.132f * tg, 0.142f * tg, 0.088f],
            [0.095f * tg, 0.122f * tg, 0.132f * tg, 0.078f], 10, Vector3.UnitY), Id);

        Vector3[] abd = [new(0f, 0.56f, -0.06f), new(0f, 0.55f, -0.32f), new(0f, 0.52f, -0.58f), new(0f, 0.48f, -0.84f)];
        u.Rigid("abdomen", Shape.Sweep(MaterialSlot.Hide, abd, [0.11f * g, 0.165f * g, 0.145f * g, 0.055f],
            [0.10f * g, 0.155f * g, 0.135f * g, 0.050f], 12, Vector3.UnitY), Id);

        // Glowing violet bio-electric vents along the abdomen flanks.
        u.Pair("abdomen", Ball(MaterialSlot.Crystal, 0.058f * g, 8), At(0.15f * g, 0.55f, -0.32f));
        u.Pair("abdomen", Ball(MaterialSlot.Energy, 0.048f * g, 8), At(0.13f * g, 0.52f, -0.56f));

        for (int k = 0; k < 3; k++)
        {
            float z = -0.18f - (k * 0.20f), y = 0.55f - (k * 0.02f);
            u.Rigid("abdomen", Shell(MaterialSlot.Trim, [V(0.168f * g, -0.046f), V(0.160f * g, 0.046f)], 0.024f,
                220f, new(1f, 0.9f), 90f, 12).Moved(Rot(82f)), At(0f, y, z));
        }

        AttachBroodMantisSpinesAndPlates(u, elite, champion, g);
    }

    private static void AttachBroodMantisSpinesAndPlates(UnitBuild u, bool elite, bool champion, float g)
    {
        float s = champion ? 1.68f : elite ? 1.32f : 0.88f;
        for (int k = 0; k < 4; k++)
        {
            float z = 0.16f + (k * 0.14f);
            float tall = (0.14f + (k * 0.016f)) * s;
            u.Rigid("chest", Spike(MaterialSlot.Bone, 0.028f, tall, 5).Moved(Rot(-26f)), At(0f, 0.67f, z));
        }
        if (!elite) return;

        u.Rigid("chest", Shape.Sweep(MaterialSlot.Plate, [new(0f, 0.60f, 0.12f), new(0f, 0.63f, 0.42f),
            new(0f, 0.61f, 0.66f)], [0.115f * g, 0.148f * g, 0.085f], [0.068f, 0.092f, 0.055f], 10,
            Vector3.UnitY), Id);
        for (int k = 0; k < 3; k++)
        {
            float z = 0.18f + (k * 0.15f);
            u.Rigid("chest", Shell(MaterialSlot.Plate, [V((0.185f + (k * 0.005f)) * g, -0.082f),
                V((0.168f + (k * 0.005f)) * g, 0.082f)], 0.030f, 235f, new(1f, 0.88f), 90f, 12)
                .Moved(Rot(90f)), At(0f, 0.56f, z));
        }
    }

    private static void AttachBroodMantisEyes(UnitBuild u, Seat seat, Vector3 centre)
    {
        Matrix4x4 frame = ViewerFrame.On(u, seat.Bone, Vector3.Transform(centre, seat.Move));
        var eye = Faces.BroodMantisEyes(Vector3.Zero);
        Vector3 n = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, frame));
        Vector3 p = Vector3.Transform(new Vector3(0f, 0.064f, 0.132f), frame);
        u.Face(seat.Bone, p, n, eye.Marks[0].Draw);
    }

    private static void AttachBroodMantisApexMantle(UnitBuild u)
    {
        Matrix4x4 back = ViewerFrame.On(u, "chest", new Vector3(0f, 0.56f, 0.46f), behind: 0.12f);
        Vector2[] wing =
        [
            V(0.08f, -0.20f), V(0.50f, -0.02f), V(0.78f, 0.28f),
            V(0.64f, 0.52f), V(0.32f, 0.36f), V(0.10f, 0.14f),
        ];
        Symmetry.Pair(u, "chest", Slab(MaterialSlot.Plate, 0.038f, 0.008f, wing), Id, back);
        Vector2[] web = [V(0.12f, -0.14f), V(0.54f, 0.08f), V(0.66f, 0.34f), V(0.18f, 0.18f)];
        Symmetry.Pair(u, "chest", Slab(MaterialSlot.Crystal, 0.026f, 0.005f, web), At(0f, -0.02f, -0.020f), back);
        Symmetry.Pair(u, "chest", Spike(MaterialSlot.Energy, 0.028f, 0.26f, 5).Moved(Rot(0f, 0f, -46f)),
            At(0.62f, 0.30f, 0f), back);

        Matrix4x4 front = ViewerFrame.On(u, "chest", new Vector3(0f, 0.56f, 0.42f));
        u.Rigid("chest", Box(MaterialSlot.Abyss, 0.072f, 0.16f, 0.042f, 0.008f), At(0f, -0.02f, 0.165f) * front);
        u.Rigid("chest", Ball(MaterialSlot.Crystal, 0.032f, 0.070f, 0.034f, 8, 5), At(0f, -0.02f, 0.175f) * front);
    }
}
