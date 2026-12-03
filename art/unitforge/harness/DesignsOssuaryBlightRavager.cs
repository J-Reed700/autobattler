using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Marrow Ravager (<c>ossuary_blight_ravager</c>): a lean, hyena-hunched Abyssal Verdance reef hound with a gaping
/// fanged moray skull thrust forward over an uninterrupted pitch-black maw, swept bone dorsal fins webbed in mauve
/// membrane, and glowing lime blight vents along its spine. Elite adds heavy layered bleached bone-shell shoulder,
/// neck, and rib barding, plated forelimbs, a spiked bone ruff collar, a much taller mauve-webbed dorsal sail, and
/// a larger barbed tail fin; champion crowns the skull with massive sweeping twin bone horns and a horned bone
/// visor brow, raises a towering lime-veined dorsal fin-sail, swells bulging glowing venom cysts along the flanks,
/// armours the hindquarters with bone scutes and limb spurs, and arms the tail with a heavy spiked bone club.
/// </summary>
public static partial class Designs
{
    private static (float Z, float Y, float W, float H)[] RavagerTorso =>
    [
        (-0.56f, 0.69f, 0.07f, 0.07f), (-0.46f, 0.70f, 0.13f, 0.13f), (-0.32f, 0.72f, 0.14f, 0.14f),
        (-0.14f, 0.75f, 0.12f, 0.12f), (0.04f, 0.80f, 0.16f, 0.20f), (0.21f, 0.86f, 0.20f, 0.28f),
        (0.35f, 0.89f, 0.18f, 0.25f), (0.47f, 0.91f, 0.13f, 0.18f), (0.53f, 0.94f, 0.09f, 0.11f),
    ];

    private static string[] RavagerTrunk => ["pelvis", "spine1", "spine2", "chest"];

    private static Vector3[] RavagerNeck =>
        [new(0, 0.92f, 0.39f), new(0, 0.97f, 0.50f), new(0, 1.01f, 0.59f), new(0, 1.02f, 0.66f)];

    private static Vector3[] RavagerTail =>
        [new(0, 0.74f, -0.50f), new(0, 0.72f, -0.68f), new(0, 0.66f, -0.84f), new(0, 0.59f, -0.97f),
            new(0, 0.52f, -1.06f)];

    private static UnitBuild OssuaryBlightRavager(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.18f : elite ? 1.12f : 1f;
        var u = OssuaryPalette(new UnitBuild(new BeastRig(), UnitFaction.Ossuary))
            .Bones(1.14f * girth, 1.08f, "scap.L", "scap.R", "humerus.L", "humerus.R")
            .Bones(0.95f * girth, 0.75f, "tibia.L", "tibia.R", "meta.L", "meta.R")
            .Bones(1f, 0.78f, "tail1", "tail2", "tail3", "tail4")
            .Bones(king ? 1.12f : 1.06f, 1.06f, "head", "jaw")
            .Tilt("chest", -6f).Tilt("neck1", -14f).Tilt("head", 6f).Tilt("jaw", 40f)
            .Scaled(1.10f * tier.Size());
        RavagerBody(u, elite, king);
        var seat = Seat.On("head");
        u.With(new MorayHead { Seat = seat, BrowVisor = king, CrownHorns = king }, Faces.Moray() with { Seat = seat });
        RavagerLegs(u, elite, king);
        RavagerDorsalFin(u, elite, king);
        if (elite) RavagerBarding(u, king);
        if (king) RavagerApex(u);
        return u;
    }

    private static void RavagerBody(UnitBuild u, bool elite, bool king)
    {
        float g = king ? 1.15f : elite ? 1.08f : 1f;
        var path = RavagerTorso.Select(s => new Vector3(0, s.Y, s.Z)).ToArray();
        u.Soft(Shape.Sweep(MaterialSlot.Hide, path, RavagerTorso.Select(s => s.W * g).ToArray(),
            RavagerTorso.Select(s => s.H * g).ToArray(), 14, Vector3.UnitY), Id, RavagerTrunk);
        u.Soft(Shape.Sweep(MaterialSlot.Hide, RavagerNeck, [0.145f * g, 0.12f * g, 0.10f, 0.088f],
            [0.185f * g, 0.145f * g, 0.115f, 0.095f], 12, Vector3.UnitY), Id, "chest", "neck1", "neck2", "head");
        u.Soft(Tube(MaterialSlot.Hide, RavagerTail, [0.052f, 0.042f, 0.032f, 0.024f, 0.016f], 8), Id,
            "pelvis", "tail1", "tail2", "tail3", "tail4");
        RavagerBackPlates(u, g, elite);
        RavagerBlightVents(u, g, king);
    }

    private static void RavagerBackPlates(UnitBuild u, float g, bool elite)
    {
        (float y, float h, float w) = RavagerAt(0.22f);
        MaterialSlot slot = elite ? MaterialSlot.Plate : MaterialSlot.Armor;
        float sweep = elite ? 145f : 86f;
        u.Soft(Shell(slot, [V((w * g) + 0.018f, -0.11f), V((w * g * 0.92f) + 0.018f, 0.11f)],
            0.024f, sweep, new(1f, h / w), 90f, 12).Moved(Rot(-90f)), At(0, y, 0.22f), "chest", "spine2");
    }

    private static void RavagerBlightVents(UnitBuild u, float g, bool king)
    {
        foreach (float z in new[] { 0.22f, 0.01f, -0.22f })
        {
            (float y, float h, float w) = RavagerAt(z);
            float vy = y + (h * g * 0.28f), vx = w * g * 0.96f;
            string bone = z > 0.15f ? "chest" : z > -0.05f ? "spine2" : "spine1";
            float cup = king ? 0.062f : 0.036f, cyst = king ? 0.048f : 0.024f;
            u.Pair(bone, Cyl(MaterialSlot.Armor, cup, 0.034f, 8).Moved(Rot(0f, 0f, -72f)), At(vx, vy, z));
            u.Pair(bone, Ball(MaterialSlot.Energy, cyst, 8), At(vx + (king ? 0.026f : 0.012f), vy + 0.005f, z));
        }
    }

    private static void RavagerDorsalFin(UnitBuild u, bool elite, bool king)
    {
        float heightScale = king ? 2.65f : elite ? 1.95f : 1f;
        var webTops = new List<Vector3>();
        var roots = new List<Vector3>();
        for (int k = 0; k < 6; k++)
        {
            float z = 0.42f - (k * 0.165f);
            (float y, float h, _) = RavagerAt(z);
            string bone = z > 0.36f ? "neck1" : z > 0.15f ? "chest"
                : z > -0.05f ? "spine2" : z > -0.28f ? "spine1" : "pelvis";
            float tall = (0.16f - (MathF.Abs(k - 1.4f) * 0.015f)) * heightScale;
            Vector3 root = new(0, y + h - 0.020f, z);
            Vector3 web = root + new Vector3(0, tall * 0.65f, -tall * 0.28f);
            roots.Add(root);
            webTops.Add(web);
            u.Rigid(bone, Spike(MaterialSlot.Bone, king ? 0.036f : 0.028f, tall, 5).Moved(Rot(-26f)), At(root));
            if (king)
            {
                u.Rigid(bone, Tube(MaterialSlot.Energy, [root + new Vector3(0, 0.03f, -0.01f),
                    Vector3.Lerp(root, web, 0.88f)], [0.016f, 0.009f], 5), Id);
            }
        }
        for (int k = 0; k < webTops.Count - 1; k++)
        {
            Vector2[] web = [V(-roots[k].Z, roots[k].Y - 0.02f), V(-webTops[k].Z, webTops[k].Y),
                V(-webTops[k + 1].Z, webTops[k + 1].Y), V(-roots[k + 1].Z, roots[k + 1].Y - 0.02f)];
            u.Soft(Slab(MaterialSlot.Trim, king ? 0.024f : 0.016f, 0.004f, web).Moved(Rot(0f, 90f, 0f)), Id,
                "neck1", "chest", "spine2", "spine1", "pelvis");
        }
    }

    private static void RavagerLegs(UnitBuild u, bool elite, bool king)
    {
        const MaterialSlot hide = MaterialSlot.Hide;
        Vector3[] fore = [new(0.11f, 0.93f, 0.32f), new(0.14f, 0.72f, 0.40f), new(0.14f, 0.46f, 0.32f),
            new(0.135f, 0.26f, 0.32f), new(0.135f, 0.10f, 0.34f)];
        u.SoftPair(Tube(hide, fore, [0.118f, 0.100f, 0.065f, 0.044f, 0.038f], 10), Id, "scap.L", "humerus.L",
            "radius.L", "fpaw.L");
        Vector3[] hind = [new(0.095f, 0.76f, -0.40f), new(0.125f, 0.60f, -0.32f), new(0.135f, 0.43f, -0.25f),
            new(0.135f, 0.22f, -0.44f), new(0.13f, 0.08f, -0.40f)];
        u.SoftPair(Tube(hide, hind, [0.126f, 0.108f, 0.062f, 0.040f, 0.035f], 10), Id, "femur.L", "tibia.L",
            "meta.L", "hpaw.L");
        u.Pair("fpaw.L", Ball(hide, 0.066f, 0.042f, 0.082f, 9, 5), At(0.135f, 0.05f, 0.38f));
        u.Pair("hpaw.L", Ball(hide, 0.060f, 0.038f, 0.076f, 9, 5), At(0.13f, 0.046f, -0.35f));
        foreach (float dx in new[] { -0.022f, 0f, 0.022f })
        {
            u.Pair("fpaw.L", Spike(MaterialSlot.Bone, 0.009f, 0.042f, 4).Moved(Rot(115f)), At(0.135f + dx, 0.035f,
                0.43f));
            u.Pair("hpaw.L", Spike(MaterialSlot.Bone, 0.008f, 0.036f, 4).Moved(Rot(115f)), At(0.13f + dx, 0.033f,
                -0.30f));
        }
        u.Pair("humerus.L", Spike(MaterialSlot.Bone, king ? 0.030f : 0.024f, king ? 0.16f : elite ? 0.13f : 0.065f, 5)
            .Moved(Rot(-40f, 0f, -50f)), At(0.18f, 0.80f, 0.36f));
    }

    private static void RavagerBarding(UnitBuild u, bool king)
    {
        float g = king ? 1.15f : 1.08f;
        foreach (var (z, len, bone) in new[] { (0.24f, 0.32f, "chest"), (0.00f, 0.24f, "spine2"),
            (-0.28f, 0.26f, "spine1") })
        {
            (float y, float h, float w) = RavagerAt(z);
            float r = (w * g) + 0.034f;
            u.Soft(Shell(MaterialSlot.Plate, [V(r, -len * 0.5f), V(r * 0.94f, len * 0.5f)], 0.034f, 165f,
                new(1f, h / w), 90f, 14).Moved(Rot(-90f)), At(0, y, z), bone, "spine2");
        }
        u.Soft(Shell(MaterialSlot.Plate, [V(0.195f, -0.05f), V(0.175f, 0.13f)], 0.038f, 200f, new(1f, 1.20f), 90f, 14)
            .Moved(Rot(72f)), At(0, 0.97f, 0.50f), "neck1", "neck2");
        u.Pair("neck1", Spike(MaterialSlot.Bone, 0.034f, 0.21f, 5).Moved(Rot(-35f, 0f, -55f)), At(0.16f, 1.05f, 0.48f));
        u.Pair("chest", Spike(MaterialSlot.Bone, 0.036f, 0.23f, 5).Moved(Rot(-42f, 0f, -48f)), At(0.21f, 1.04f, 0.22f));
        u.Pair("humerus.L", Shell(MaterialSlot.Plate, [V(0.115f, -0.09f), V(0.095f, 0.09f)], 0.026f, 180f, null,
            90f, 10), At(0.14f, 0.72f, 0.40f));
        u.Pair("radius.L", Tube(MaterialSlot.Plate, [new(0.14f, 0.48f, 0.31f), new(0.135f, 0.18f, 0.32f)],
            [0.080f, 0.060f], 8), Id);
        u.Pair("radius.L", Spike(MaterialSlot.Bone, 0.026f, 0.15f, 5).Moved(Rot(-110f)), At(0.145f, 0.44f, 0.29f));
        u.Pair("tibia.L", Spike(MaterialSlot.Bone, 0.026f, 0.145f, 5).Moved(Rot(-120f)), At(0.138f, 0.24f, -0.46f));
        u.Soft(Slab(MaterialSlot.Trim, 0.018f, 0.004f, V(0.62f, 0.68f), V(1.18f, 0.80f), V(1.08f, 0.48f),
            V(0.64f, 0.66f)).Moved(Rot(0f, 90f, 0f)), Id, "tail2", "tail3", "tail4");
        u.Rigid("tail3", Tube(MaterialSlot.Bone, [new(0, 0.67f, -0.78f), new(0, 0.78f, -1.16f)],
            [0.024f, 0.007f], 6), Id);
    }

    private static void RavagerApex(UnitBuild u)
    {
        u.Pair("femur.L", Shell(MaterialSlot.Plate, [V(0.145f, -0.10f), V(0.125f, 0.10f)], 0.030f, 175f,
            new(1f, 1.15f), 90f, 12).Moved(Rot(-80f)), At(0.12f, 0.66f, -0.34f));
        u.Pair("meta.L", Tube(MaterialSlot.Plate, [new(0.135f, 0.36f, -0.31f), new(0.13f, 0.12f, -0.42f)],
            [0.068f, 0.050f], 8), Id);
        u.Pair("femur.L", Spike(MaterialSlot.Bone, 0.030f, 0.18f, 5).Moved(Rot(-125f, 0f, -38f)),
            At(0.19f, 0.72f, -0.38f));
        Vector3 club = RavagerTail[^1] + new Vector3(0f, 0.01f, -0.02f);
        u.Rigid("tail4", Ball(MaterialSlot.Plate, 0.095f, 0.082f, 0.135f, 10, 6), At(club));
        u.Rigid("tail4", Spike(MaterialSlot.Bone, 0.034f, 0.18f, 5).Moved(Rot(-35f)), At(club + new Vector3(0, 0.04f,
            -0.02f)));
        u.Rigid("tail4", Spike(MaterialSlot.Bone, 0.030f, 0.16f, 5).Moved(Rot(-115f)), At(club + new Vector3(0, 0,
            -0.07f)));
        u.Pair("tail4", Spike(MaterialSlot.Bone, 0.024f, 0.13f, 4).Moved(Rot(-75f, 0f, -55f)),
            At(club + new Vector3(0.065f, 0.015f, -0.02f)));
    }

    private static (float Y, float H, float W) RavagerAt(float z)
    {
        int i = Math.Clamp(Array.FindIndex(RavagerTorso, s => s.Z > z) - 1, 0, RavagerTorso.Length - 2);
        var (a, b) = (RavagerTorso[i], RavagerTorso[i + 1]);
        float t = Math.Clamp((z - a.Z) / (b.Z - a.Z), 0f, 1f);
        return (float.Lerp(a.Y, b.Y, t), float.Lerp(a.H, b.H, t), float.Lerp(a.W, b.W, t));
    }
}
