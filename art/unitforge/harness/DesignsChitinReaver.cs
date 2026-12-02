using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Mantis Ripper (<c>chitin_reaver</c>): an upright reared Abyssal Verdance chitinous mantis assassin standing on four
/// predatory legs, its reared thorax crowned with a triangular stalked-eyed mantis head, a ridge of coral spurs down
/// its back, a banded trailing abdomen, and two serrated scythe forelimbs with glowing lime cutting edges. Elite
/// widens and lengthens the scythes into double-serrated blades with forearm plates, layers a bleached bone-shell
/// chest cuirass and striped abdomen armour, plates the walking legs, raises taller dorsal spines, and adds swept
/// brow crests; champion unleashes towering double-channeled great-scythes with spiked raptorial shoulders, a flared
/// winged bone dorsal carapace mantle, a glowing thorax venom core, and a jagged triple-horned predator crown.
/// </summary>
public static partial class Designs
{
    private static InsectPlan MantisPlan => new()
    {
        Height = 0.56f, Tail = -0.82f, Waist = -0.10f, Chest = 0.06f, Neck = 0.76f, Snout = 0.96f, Span = 0.13f,
        Pairs = [(0.22f, 30f), (-0.02f, 20f), (-0.22f, -26f)],
        Knee = V(0.30f, 0.58f), Ankle = V(0.44f, 0.16f), Toe = V(0.48f, 0f),
        Brow = new Vector3(0.08f, 0.64f, 0.88f), Feeler = new Vector3(0.12f, 0.88f, 0.92f),
    };

    private static UnitBuild ChitinReaver(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var rig = new InsectRig(MantisPlan);
        var u = OssuaryPalette(new UnitBuild(rig, UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-22f)
            .Tilt("chest", -64f)
            .Tilt("head", 56f)
            .Scaled(1.05f * tier.Size());
        MantisBody(u, elite, king);
        u.With(
            new JointedLegs
            {
                Start = 3, Femur = elite ? 0.060f : 0.042f, Tibia = elite ? 0.038f : 0.028f,
                Slot = MaterialSlot.Gunmetal, Trim = elite ? MaterialSlot.Plate : null,
            },
            new MantisScythes
            {
                Scale = king ? 1.28f : elite ? 1.08f : 0.84f,
                BladeWidth = king ? 1.32f : elite ? 1.18f : 0.92f,
                DoubleSerrated = elite,
                GreatScythe = king,
            },
            new MantisHead { Centre = new(0f, 0.56f, 0.90f), BrowCrest = elite, PredatorCrown = king });
        MantisEyeStamps(u, Seat.On("head"), new(0f, 0.56f, 0.90f));
        if (king) MantisApexMantle(u);
        return u;
    }

    private static void MantisBody(UnitBuild u, bool elite, bool king)
    {
        float g = king ? 1.22f : elite ? 1.14f : 1f;
        float tg = elite ? 0.86f : 1f;
        Vector3[] thorax = [new(0, 0.56f, 0.02f), new(0, 0.56f, 0.24f), new(0, 0.56f, 0.48f), new(0, 0.56f, 0.70f)];
        u.Rigid("chest", Shape.Sweep(MaterialSlot.Armor, thorax, [0.105f * tg, 0.135f * tg, 0.145f * tg, 0.088f],
            [0.095f * tg, 0.125f * tg, 0.135f * tg, 0.078f], 10, Vector3.UnitY), Id);
        if (elite)
        {
            u.Rigid("chest", Shape.Sweep(MaterialSlot.Plate, [new(0, 0.60f, 0.12f), new(0, 0.63f, 0.40f),
                new(0, 0.61f, 0.64f)], [0.115f * g, 0.148f * g, 0.085f], [0.068f, 0.092f, 0.055f], 10,
                Vector3.UnitY), Id);
        }
        Vector3[] abd = [new(0, 0.56f, -0.06f), new(0, 0.55f, -0.30f), new(0, 0.52f, -0.56f), new(0, 0.48f, -0.82f)];
        u.Rigid("abdomen", Shape.Sweep(MaterialSlot.Hide, abd, [0.11f * g, 0.165f * g, 0.145f * g, 0.055f],
            [0.10f * g, 0.155f * g, 0.135f * g, 0.050f], 12, Vector3.UnitY), Id);
        for (int k = 0; k < 3; k++)
        {
            float z = -0.18f - (k * 0.20f), y = 0.55f - (k * 0.02f);
            u.Rigid("abdomen", Shell(MaterialSlot.Trim, [V(0.165f * g, -0.048f), V(0.158f * g, 0.048f)], 0.024f,
                220f, new(1f, 0.9f), 90f, 12).Moved(Rot(82f)), At(0, y, z));
        }
        MantisCoralSpines(u, elite, king);
        if (elite) MantisElitePlates(u, g);
    }

    private static void MantisCoralSpines(UnitBuild u, bool elite, bool king)
    {
        float s = king ? 1.65f : elite ? 1.32f : 0.85f;
        for (int k = 0; k < 4; k++)
        {
            float z = 0.16f + (k * 0.14f);
            float tall = (0.14f + (k * 0.016f)) * s;
            u.Rigid("chest", Spike(MaterialSlot.Bone, 0.028f, tall, 5).Moved(Rot(-26f)), At(0, 0.67f, z));
        }
        for (int k = 0; k < 2; k++)
        {
            float z = -0.24f - (k * 0.20f);
            u.Rigid("abdomen", Spike(MaterialSlot.Bone, 0.026f, 0.14f * s, 5).Moved(Rot(-35f)),
                At(0, 0.67f - (k * 0.03f), z));
        }
    }

    private static void MantisElitePlates(UnitBuild u, float g)
    {
        for (int k = 0; k < 3; k++)
        {
            float z = 0.18f + (k * 0.15f);
            u.Rigid("chest", Shell(MaterialSlot.Plate, [V((0.185f + (k * 0.005f)) * g, -0.085f),
                V((0.168f + (k * 0.005f)) * g, 0.085f)], 0.032f, 235f, new(1f, 0.88f), 90f, 12)
                .Moved(Rot(90f)), At(0, 0.56f, z));
            float az = -0.18f - (k * 0.20f), ay = 0.56f - (k * 0.02f);
            u.Rigid("abdomen", Shell(MaterialSlot.Plate, [V(0.190f * g, -0.055f), V(0.175f * g, 0.065f)], 0.032f, 195f,
                new(1f, 0.92f), 90f, 12).Moved(Rot(82f)), At(0, ay, az));
        }
    }

    private static void MantisEyeStamps(UnitBuild u, Seat seat, Vector3 centre)
    {
        Matrix4x4 frame = ViewerFrame.On(u, seat.Bone, Vector3.Transform(centre, seat.Move));
        var eye = Faces.Mantis(Vector3.Zero);
        Vector3 n = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, frame));
        Vector3 p = Vector3.Transform(new Vector3(0f, 0.064f, 0.132f), frame);
        u.Face(seat.Bone, p, n, eye.Marks[0].Draw);
    }

    private static void MantisApexMantle(UnitBuild u)
    {
        Matrix4x4 back = ViewerFrame.On(u, "chest", new Vector3(0f, 0.56f, 0.46f), behind: 0.12f);
        Vector2[] wing =
        [
            V(0.08f, -0.20f), V(0.48f, -0.04f), V(0.76f, 0.26f),
            V(0.64f, 0.50f), V(0.32f, 0.36f), V(0.10f, 0.14f),
        ];
        Symmetry.Pair(u, "chest", Slab(MaterialSlot.Plate, 0.038f, 0.008f, wing), Id, back);
        Vector2[] web = [V(0.10f, -0.14f), V(0.52f, 0.08f), V(0.64f, 0.34f), V(0.16f, 0.18f)];
        Symmetry.Pair(u, "chest", Slab(MaterialSlot.Trim, 0.026f, 0.004f, web), At(0f, -0.03f, -0.022f), back);
        Symmetry.Pair(u, "chest", Spike(MaterialSlot.Bone, 0.030f, 0.28f, 5).Moved(Rot(0f, 0f, -46f)),
            At(0.60f, 0.30f, 0f), back);
        Symmetry.Pair(u, "chest", Spike(MaterialSlot.Bone, 0.026f, 0.22f, 5).Moved(Rot(0f, 0f, -70f)),
            At(0.46f, 0.04f, 0f), back);
        Matrix4x4 front = ViewerFrame.On(u, "chest", new Vector3(0f, 0.56f, 0.42f));
        u.Rigid("chest", Box(MaterialSlot.Abyss, 0.068f, 0.16f, 0.04f, 0.008f), At(0f, -0.02f, 0.165f) * front);
        u.Rigid("chest", Ball(MaterialSlot.Energy, 0.024f, 0.065f, 0.028f, 8, 5), At(0f, -0.02f, 0.175f) * front);
    }
}
