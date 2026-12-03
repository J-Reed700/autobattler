using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Chitin Scuttler (<c>enemy_chitin_scuttler</c>): a low aggressive Swarm/Blight bone-plated crawler on
/// <see cref="InsectRig"/>. Articulated bleached-bone carapace plates over a dark plum chitin underbody shield
/// wide-splayed chitin legs, flanked by bulging glowing blight-green venom glands in dark cups and a jagged bone
/// brow overhanging a gaping <see cref="MaterialSlot.Abyss"/> mouth cavity framed by wide lateral bone fangs.
/// Elite widens the front shield with flared bone shoulder spurs, adds a second pair of flank venom glands, armours
/// the leg femurs, and raises twin brow horns; Champion raises a towering spiked bone-and-mauve dorsal spine
/// crest, a triple-sac dorsal venom cluster, and massive serrated bone great-mandibles tipped with blight venom.
/// </summary>
public static partial class Designs
{
    private static InsectPlan ScuttlerPlan => new()
    {
        Height = 0.27f,
        Tail = -0.68f,
        Waist = -0.14f,
        Chest = 0.22f,
        Neck = 0.42f,
        Snout = 0.64f,
        Span = 0.22f,
        Pairs = [(0.30f, 22f), (0.04f, 0f), (-0.22f, -24f)],
        Knee = V(0.32f, 0.30f),
        Ankle = V(0.50f, 0.08f),
        Toe = V(0.56f, 0f),
        Brow = new Vector3(0.10f, 0.34f, 0.56f),
        Feeler = new Vector3(0.14f, 0.46f, 0.66f),
    };

    private static UnitBuild ChitinScuttler(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var blight = new RampStyle(Steps: 3, ShadowDrop: 0.14f, HighlightLift: 0.06f,
            HueShiftDegrees: 4f, ChromaScale: 1.25f);
        var rig = new InsectRig(ScuttlerPlan);
        var u = OssuaryPalette(new UnitBuild(rig, UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-24f)
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07050c")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#7a6c64", 0.09f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#dcd0b4", 0.10f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#ece2c8", 0.09f, 0.04f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#82ea38"), blight), 0f, 1f, true))
            .Scaled(0.62f * tier.Size());

        u.With(new JointedLegs
        {
            Femur = elite ? 0.052f : 0.042f,
            Tibia = elite ? 0.036f : 0.028f,
            Slot = MaterialSlot.Gunmetal,
            Armour = elite ? MaterialSlot.Plate : null,
            Trim = elite ? MaterialSlot.Armor : null,
        });
        ScuttlerCarapace(u, elite, champion);
        ScuttlerVenomGlands(u, elite, champion);
        ScuttlerMawAndJaws(u, elite, champion);
        if (champion) ScuttlerDorsalCrest(u);
        return u;
    }

    private static void ScuttlerCarapace(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.16f : elite ? 1.08f : 1f;
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.28f * g, 0.14f * g, 0.44f, 14, 7), At(0f, 0.27f, -0.02f));
        u.Rigid("abdomen", Ball(MaterialSlot.Hide, 0.24f * g, 0.14f * g, 0.28f, 12, 7), At(0f, 0.28f, -0.40f));

        // Three stepped bone-armoured carapace segments parted by dark chitin under-rims.
        (string Bone, float Z, float W, float Arch, float Len)[] plates =
        [
            ("abdomen", -0.36f, 0.26f * g, 0.16f * g, 0.24f),
            ("body", -0.05f, 0.32f * g, 0.18f * g, 0.26f),
            ("chest", 0.26f, 0.36f * g, 0.19f * g, 0.26f),
        ];
        foreach (var (bone, z, w, arch, len) in plates)
        {
            Vector2[] shell =
            [
                V(-w, 0f), V(-w * 0.74f, arch * 0.80f), V(0f, arch),
                V(w * 0.74f, arch * 0.80f), V(w, 0f), V(w * 0.65f, 0.02f),
                V(0f, 0.04f), V(-w * 0.65f, 0.02f),
            ];
            u.Rigid(bone, Slab(MaterialSlot.Plate, len, 0.026f, shell), At(0f, 0.29f, z));
            u.Rigid(bone, Box(MaterialSlot.Armor, w * 1.45f, 0.045f, len * 0.32f, 0.008f),
                At(0f, 0.29f + (arch * 0.72f), z - (len * 0.36f)));
        }

        if (!elite) return;
        Vector2[] flank = [V(0.18f, 0f), V(0.47f * g, -0.02f), V(0.43f * g, 0.12f), V(0.16f, 0.14f)];
        u.Pair("chest", Slab(MaterialSlot.Plate, 0.26f, 0.018f, flank).Moved(Rot(0f, -14f, 0f)),
            At(0.06f, 0.29f, 0.24f));
        u.Pair("chest", Spike(MaterialSlot.Bone, 0.028f, 0.17f * g, 5).Moved(Rot(24f, 0f, -54f)),
            At(0.37f * g, 0.36f, 0.26f));
    }

    private static void ScuttlerVenomGlands(UnitBuild u, bool elite, bool champion)
    {
        float rRear = champion ? 0.128f : elite ? 0.110f : 0.098f;
        Vector3 rearAt = new(0.28f, 0.36f, -0.38f);
        u.Pair("abdomen", Ball(MaterialSlot.Hide, rRear * 1.15f, rRear * 0.82f, rRear * 1.18f, 10, 6),
            At(rearAt + new Vector3(-0.03f, -0.03f, 0f)));
        u.Pair("abdomen", Ball(MaterialSlot.Energy, rRear, rRear * 1.02f, rRear * 1.24f, 10, 6), At(rearAt));

        if (!elite) return;
        float rMid = champion ? 0.110f : 0.092f;
        Vector3 midAt = new(0.32f, 0.35f, -0.10f);
        u.Pair("body", Ball(MaterialSlot.Hide, rMid * 1.14f, rMid * 0.82f, rMid * 1.16f, 9, 5),
            At(midAt + new Vector3(-0.03f, -0.03f, 0f)));
        u.Pair("body", Ball(MaterialSlot.Energy, rMid, rMid * 0.98f, rMid * 1.18f, 9, 5), At(midAt));
    }

    private static void ScuttlerMawAndJaws(UnitBuild u, bool elite, bool champion)
    {
        u.Rigid("head", Box(MaterialSlot.Hide, 0.32f, 0.18f, 0.22f, 0.022f), At(0f, 0.27f, 0.50f));
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.28f, 0.155f, 0.17f, 0.010f), At(0f, 0.245f, 0.555f));
        Vector2[] brow = [V(-0.23f, 0f), V(-0.17f, 0.12f), V(0f, 0.16f), V(0.17f, 0.12f), V(0.23f, 0f),
            V(0.10f, 0.02f), V(0f, -0.01f), V(-0.10f, 0.02f)];
        u.Rigid("head", Slab(MaterialSlot.Plate, 0.20f, 0.020f, brow), Rot(12f) * At(0f, 0.335f, 0.54f));
        u.With(Faces.ScuttlerEyes(new Vector3(0f, 0.296f, 0.642f)) with { Seat = Seat.On("head") });
        if (elite)
        {
            u.Pair("head", Spike(MaterialSlot.Bone, 0.028f, champion ? 0.24f : 0.17f, 5)
                .Moved(Rot(34f, 0f, -26f)), At(0.14f, 0.39f, 0.54f));
        }
        float jawReach = champion ? 1.32f : elite ? 1.14f : 1f;
        float jawThick = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector3[] fang = [new(0.15f, 0.19f, 0.54f), new(0.25f * jawReach, 0.18f, 0.68f * jawReach),
            new(0.20f * jawReach, 0.19f, 0.82f * jawReach), new(0.08f * jawReach, 0.20f, 0.87f * jawReach)];
        u.Pair("head", Tube(MaterialSlot.Bone, fang,
            [0.036f * jawThick, 0.032f * jawThick, 0.024f * jawThick, 0.008f], 7), Id);
        u.Pair("head", Spike(MaterialSlot.Bone, 0.020f * jawThick, 0.09f * jawReach, 4)
            .Moved(Rot(82f, 0f, 20f)), At(0.085f, 0.18f, 0.61f));
        if (champion) u.Pair("head", Ball(MaterialSlot.Energy, 0.028f, 7), At(fang[^1]));
    }

    private static void ScuttlerDorsalCrest(UnitBuild u)
    {
        Vector2[] crest =
        [
            V(-0.44f, 0.38f), V(0.32f, 0.40f), V(0.22f, 0.64f), V(0.06f, 0.50f),
            V(-0.10f, 0.72f), V(-0.24f, 0.52f), V(-0.40f, 0.62f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Bone, 0.056f, 0.012f, crest).Moved(Rot(0f, -90f, 0f)), Id);
        Vector2[] web = [V(-0.38f, 0.38f), V(0.26f, 0.40f), V(0.10f, 0.52f), V(-0.28f, 0.52f)];
        u.Rigid("body", Slab(MaterialSlot.Trim, 0.066f, 0.008f, web).Moved(Rot(0f, -90f, 0f)), Id);

        foreach (var (sx, sy, sz, sr) in new[]
            { (0f, 0.50f, -0.34f, 0.112f), (-0.12f, 0.44f, -0.44f, 0.088f), (0.12f, 0.44f, -0.44f, 0.088f) })
        {
            u.Rigid("abdomen", Ball(MaterialSlot.Energy, sr, sr * 1.05f, sr, 10, 6), At(sx, sy, sz));
        }
        u.Pair("abdomen", Tube(MaterialSlot.Plate,
            [new(0.20f, 0.36f, -0.38f), new(0.20f, 0.50f, -0.38f), new(0.08f, 0.56f, -0.36f)],
            [0.028f, 0.024f, 0.018f], 6), Id);
    }
}
