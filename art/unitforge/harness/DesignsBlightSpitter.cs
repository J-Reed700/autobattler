using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Venom Anemone (<c>blight_spitter</c>): an upright ribbed Abyssal Verdance anemone column hovering above the
/// ground on <see cref="FloatRig"/> with trailing dark root tendrils below, a jagged bleached shell collar, and a
/// splayed crown of barbed purple venom tentacles with glowing lime stinger tips framing a central glowing
/// <see cref="LampreyHead"/> circular maw. Elite widens the column and encrusts it with heavy calcified bone-shell
/// carapace bands, a flared spiked bone collar, armoured root claws, and a denser 12-tentacle barbed crown;
/// champion blooms into a towering fortified reef anemone with a flared multi-petal bone-and-violet calyx crown
/// behind the maw, a double-layered arcing tentacle crown, overlapping spiked bone-shell calyx skirts flaring around
/// the upper-mid column, four flush socketed glowing lime venom sacs along its flanks, and glowing blight fissures.
/// </summary>
public static partial class Designs
{
    private static UnitBuild BlightSpitter(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        const float hover = 0.42f;
        float height = elite ? 0.96f : 0.88f, top = hover + height;
        float radius = king ? 0.265f : elite ? 0.245f : 0.180f;
        var u = OssuaryPalette(new UnitBuild(new FloatRig(hover, top, top + 0.64f), UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Scaled(0.95f * tier.Size())
            .Tilt("body", Faceted.TowardViewer(10f));
        u.With(
            new AnemoneColumn { Base = hover, Height = height, Radius = radius, Armoured = elite, Fissures = king },
            new AnemoneCrown
            {
                Centre = new(0f, top - 0.02f, 0f),
                Radius = radius,
                Reach = king ? 0.68f : elite ? 0.56f : 0.41f,
                Count = king ? 14 : elite ? 12 : 8,
                Girth = king ? 1.24f : elite ? 1.14f : 0.94f,
            });
        Vector3 toward = Faceted.Normal(1, Faceted.Viewer, 0);
        Seat maw = MawSeat("body", new Vector3(0f, top + 0.08f, 0f) + (toward * (radius * 0.58f)),
            king ? 1.26f : elite ? 1.18f : 1.06f);
        u.With(new LampreyHead { Seat = maw, Neck = false, Disc = king ? 0.155f : 0.142f },
            Faces.Lamprey(LampreyHead.FaceAt) with { Seat = maw });
        if (king) SpitterApexBloom(u, top, radius);
        return u;
    }

    private static Seat MawSeat(string bone, Vector3 target, float scale)
    {
        float yaw = (90f - Faceted.Viewer) * MathF.PI / 180f;
        Vector3 pivot = new(0f, 1.69f, 0.01f);
        Matrix4x4 rot = Matrix4x4.CreateRotationX(-0.18f) * Matrix4x4.CreateRotationY(yaw);
        return Seat.On(bone).Then(At(-pivot) * Matrix4x4.CreateScale(scale) * rot * At(target));
    }

    private static void SpitterApexBloom(UnitBuild u, float top, float radius)
    {
        u.With(new AnemoneCrown
        {
            Centre = new(0f, top + 0.16f, 0f),
            Radius = radius * 0.56f,
            Reach = 0.38f,
            Count = 7,
            Girth = 1.12f,
            Barbed = false,
            Flesh = MaterialSlot.Trim,
        });
        Matrix4x4 calyx = ViewerFrame.On(u, "body", new Vector3(0f, top + 0.08f, 0f), behind: 0.04f);
        Vector2[] petal = [V(-0.075f, 0f), V(-0.115f, 0.24f), V(0f, 0.44f), V(0.115f, 0.24f), V(0.075f, 0f)];
        Vector2[] inner = [V(-0.045f, 0.03f), V(-0.075f, 0.20f), V(0f, 0.34f), V(0.075f, 0.20f), V(0.045f, 0.03f)];
        foreach (float deg in new[] { -68f, -34f, 0f, 34f, 68f })
        {
            Matrix4x4 at = At(0f, 0.12f, -0.02f) * Rot(0f, 0f, deg) * calyx;
            u.Rigid("body", Slab(MaterialSlot.Plate, 0.034f, 0.008f, petal), at);
            u.Rigid("body", Slab(MaterialSlot.Trim, 0.024f, 0.005f, inner), At(0f, 0f, 0.016f) * at);
        }
        SpitterColumnSkirt(u, top, radius);
    }

    private static void SpitterColumnSkirt(UnitBuild u, float top, float radius)
    {
        Matrix4x4 flank = ViewerFrame.On(u, "body", new Vector3(0f, top - 0.28f, 0f));
        Vector2[] upperFin = [V(0f, -0.10f), V(0.24f, -0.04f), V(0.34f, 0.16f), V(0.14f, 0.22f), V(0f, 0.12f)];
        Vector2[] lowerFin = [V(0f, -0.14f), V(0.22f, -0.12f), V(0.28f, 0.04f), V(0.12f, 0.10f), V(0f, 0.04f)];
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Plate, 0.044f, 0.010f, upperFin),
            At(radius * 0.68f, 0.10f, -0.02f), flank);
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Trim, 0.030f, 0.006f, lowerFin),
            At(radius * 0.72f, 0.10f, 0.01f), flank);
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Plate, 0.044f, 0.010f, lowerFin),
            At(radius * 0.70f, -0.18f, -0.01f), flank);
        Symmetry.Pair(u, "body", Spike(MaterialSlot.Bone, 0.028f, 0.18f, 4).Moved(Rot(0f, 0f, -52f)),
            At(radius * 1.48f, 0.22f, 0f), flank);
        Symmetry.Pair(u, "body", Spike(MaterialSlot.Bone, 0.026f, 0.15f, 4).Moved(Rot(0f, 0f, -72f)),
            At(radius * 1.42f, -0.14f, 0f), flank);
        foreach (var (ry, sacR) in new[] { (0.14f, 0.080f), (-0.12f, 0.072f) })
        {
            Symmetry.Pair(u, "body", Ball(MaterialSlot.Armor, sacR * 1.04f, sacR * 1.04f, sacR * 0.80f, 8, 5),
                At(radius * 1.12f, ry, 0.03f), flank);
            Symmetry.Pair(u, "body", Ball(MaterialSlot.Energy, sacR, 9),
                At(radius * 1.24f, ry, 0.08f), flank);
        }
    }
}
