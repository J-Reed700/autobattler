using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Bram-X, Mach-9 Juggernaut (<c>kinetic_mach9_juggernaut</c>): a massive four-legged Kinetic rhino siege-mech
/// built on <see cref="BeastRig"/> in crimson wedge hull plating with steel nose armour and orange racing stripes,
/// four stocky hydraulic pillar legs with three-toed feet, twin symmetrical crimson-and-gunmetal rocket boosters
/// flaring orange-red from its flanks, a raised steel cockpit hump with twin exhaust stacks and a glowing canopy
/// visor slit, and a huge piston pile-driver ram horn projecting forward from its lowered armoured snout. Elite
/// adds wide double hull armour plates, swept booster fins, an armoured sleeve on a heavier pile-driver horn, and
/// heavy steel leg greave shields; Champion adds a tall swept crimson-and-orange dorsal fin rising from the
/// cockpit hump, oversized twin rocket boosters with longer thruster plumes, and a trim-collared magnum ram.
/// </summary>
public static partial class Designs
{
    private static UnitBuild BramXMach9Juggernaut(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.14f : 1f;
        var u = new UnitBuild(new BeastRig(), UnitFaction.Kinetic)
            .Bones(1.18f * girth, 0.9f, "humerus.L", "humerus.R", "radius.L", "radius.R",
                "femur.L", "femur.R", "tibia.L", "tibia.R", "meta.L", "meta.R")
            .Bones(0.4f, 0.25f, "tail1", "tail2", "tail3", "tail4")
            .Tilt("neck1", 10f).Tilt("head", 8f)
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#a8423e")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#ee9a3a")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#484c58")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff6a3a"))
            .Style(MaterialSlot.Crystal, Kit.Ember("#ff8c5a"))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Scaled(tier.Size() * 1.22f);
        AttachRhinoHull(u, elite, champion);
        AttachRhinoHeadAndHorn(u, elite, champion);
        AttachRhinoLegs(u, elite, champion);
        AttachRhinoBoosters(u, elite, champion);
        return u;
    }

    private static void AttachRhinoHull(UnitBuild u, bool elite, bool champion)
    {
        // Rigid armoured mech chassis on spine2 so bevels stay crisp with zero soft-skinning fold artifacts.
        u.Rigid("spine2", Box(MaterialSlot.Gunmetal, 0.36f, 0.28f, 0.88f, 0.03f), At(0f, 0.72f, -0.04f));
        u.Rigid("spine2", Box(MaterialSlot.Armor, 0.44f, 0.34f, 0.92f, 0.045f), At(0f, 0.86f, -0.02f));
        u.Rigid("spine2", Box(MaterialSlot.Plate, 0.32f, 0.11f, 0.52f, 0.022f), At(0f, 0.995f, 0.16f));
        u.Rigid("spine2", Box(MaterialSlot.Trim, elite ? 0.64f : 0.475f, 0.048f, 0.78f, 0.008f),
            At(0f, 0.875f, 0.02f));

        // Raised armoured steel cockpit hump atop the forward hull + stout twin exhaust stacks.
        u.Rigid("chest", Box(MaterialSlot.Plate, 0.28f, 0.18f, 0.34f, 0.028f), Rot(10f) * At(0f, 1.16f, 0.24f));
        u.Rigid("chest", Box(MaterialSlot.Abyss, 0.295f, 0.068f, 0.24f, 0.008f), Rot(10f) * At(0f, 1.185f, 0.31f));
        u.Rigid("chest", Box(MaterialSlot.Crystal, 0.302f, 0.032f, 0.2f, 0.004f), Rot(10f) * At(0f, 1.185f, 0.32f));
        u.Pair("chest", Tube(MaterialSlot.Gunmetal, [new(0.11f, 1.14f, 0.12f), new(0.135f, 1.34f, 0.07f)],
            [0.038f, 0.042f], 10), Id);

        if (elite)
        {
            u.Pair("spine2", Box(MaterialSlot.Armor, 0.11f, 0.26f, 0.82f, 0.022f), At(0.255f, 0.89f, -0.02f));
            u.Pair("spine2", Box(MaterialSlot.Plate, 0.12f, 0.1f, 0.7f, 0.014f), At(0.26f, 0.96f, 0f));
        }

        if (champion)
        {
            Vector2[] fin =
            [
                V(-0.16f, 0f), V(-0.05f, 0.28f), V(0.16f, 0.5f), V(0.25f, 0.43f),
                V(0.14f, 0.16f), V(0.16f, 0f),
            ];
            u.Rigid("chest", Slab(MaterialSlot.Armor, 0.052f, 0.008f, fin).Moved(Rot(0f, 90f, 0f)),
                At(0f, 1.24f, 0.22f));
            Vector2[] edge =
            [
                V(-0.195f, 0f), V(-0.08f, 0.29f), V(0.135f, 0.515f), V(0.165f, 0.47f),
                V(-0.045f, 0.27f), V(-0.15f, 0f),
            ];
            u.Rigid("chest", Slab(MaterialSlot.Trim, 0.042f, 0.005f, edge).Moved(Rot(0f, 90f, 0f)),
                At(0f, 1.24f, 0.22f));
        }
    }

    private static void AttachRhinoHeadAndHorn(UnitBuild u, bool elite, bool champion)
    {
        u.Soft(Box(MaterialSlot.Gunmetal, 0.28f, 0.24f, 0.24f, 0.03f), At(0f, 0.96f, 0.48f), "chest", "neck1", "neck2");
        u.Rigid("head", Box(MaterialSlot.Armor, 0.3f, 0.24f, 0.34f, 0.032f), Rot(12f) * At(0f, 0.99f, 0.68f));
        u.Rigid("head", Box(MaterialSlot.Plate, 0.26f, 0.14f, 0.3f, 0.024f), Rot(16f) * At(0f, 1.07f, 0.7f));
        u.Rigid("head", Box(MaterialSlot.Trim, 0.28f, 0.034f, 0.28f, 0.006f), Rot(16f) * At(0f, 1.03f, 0.72f));
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.314f, 0.078f, 0.22f, 0.006f), Rot(12f) * At(0f, 1.02f, 0.75f));
        u.With(
            new PileDriverHorn
            {
                Root = new Vector3(0f, 0.97f, 0.84f),
                Pitch = -14f,
                Length = champion ? 0.6f : elite ? 0.54f : 0.46f,
                Size = champion ? 1.28f : elite ? 1.15f : 1f,
                Sleeved = elite ? MaterialSlot.Armor : null,
                Gilded = champion ? MaterialSlot.Trim : null,
            },
            new FaceSet([
                new FaceMark(
                    new Vector3(0.159f, 1.02f, 0.75f),
                    new Vector3(0.85f, 0.1f, 0.52f),
                    Stamp.Of(Stamp.Palette(('g', "#ff6a3a"), ('G', "#ffe6c8")), "gGg"),
                    Small: Stamp.Of(Stamp.Palette(('g', "#ff6a3a"), ('G', "#ffe6c8")), "gGg"),
                    Skin: MaterialSlot.Abyss,
                    Reach: 0.12f,
                    Paired: true),
            ]));
    }

    private static void AttachRhinoLegs(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.08f : elite ? 1.05f : 1f;
        u.Pair("humerus.L", Box(MaterialSlot.Armor, 0.16f * g, 0.26f, 0.19f * g, 0.024f), At(0.18f, 0.62f, 0.37f));
        u.Pair("radius.L", Cyl(MaterialSlot.Gunmetal, 0.078f, 0.34f, 10), At(0.18f, 0.29f, 0.32f));
        u.Pair("radius.L", Box(elite ? MaterialSlot.Plate : MaterialSlot.Armor, elite ? 0.165f : 0.125f,
            elite ? 0.27f : 0.24f, elite ? 0.18f : 0.13f, 0.02f), At(0.195f, 0.3f, 0.35f));

        u.Pair("femur.L", Box(MaterialSlot.Armor, 0.18f * g, 0.28f, 0.22f * g, 0.026f), At(0.19f, 0.65f, -0.34f));
        u.Pair("tibia.L", Cyl(MaterialSlot.Gunmetal, 0.075f, 0.28f, 10), At(0.18f, 0.37f, -0.35f));
        u.Pair("meta.L", Box(elite ? MaterialSlot.Plate : MaterialSlot.Armor, elite ? 0.16f : 0.12f,
            elite ? 0.25f : 0.22f, elite ? 0.17f : 0.125f, 0.02f), At(0.19f, 0.18f, -0.43f));

        foreach (var (bone, z) in new[] { ("fpaw.L", 0.36f), ("hpaw.L", -0.36f) })
        {
            u.Pair(bone, Box(MaterialSlot.Gunmetal, 0.16f * g, 0.075f, 0.185f, 0.016f), At(0.185f, 0.05f, z));
            foreach (float dx in new[] { -0.048f, 0f, 0.048f })
            {
                u.Pair(bone, Box(MaterialSlot.Plate, 0.036f, 0.048f, 0.078f, 0.008f),
                    At(0.185f + dx, 0.035f, z + 0.092f));
            }
        }
    }

    private static void AttachRhinoBoosters(UnitBuild u, bool elite, bool champion)
    {
        float s = champion ? 1.28f : elite ? 1.12f : 1f;
        Matrix4x4 pod = Rot(90f, 0f, 0f) * At(0.285f, 0.85f, -0.18f);
        u.Pair("spine2", Box(MaterialSlot.Armor, 0.14f * s, 0.15f * s, 0.32f * s, 0.024f), At(0.265f, 0.85f, -0.14f));
        u.Pair("spine2", Cyl(MaterialSlot.Gunmetal, 0.084f * s, 0.34f * s, 12, 0.012f), pod);
        u.Pair("spine2", Cyl(champion ? MaterialSlot.Trim : MaterialSlot.Armor, 0.092f * s, 0.048f * s, 12),
            Rot(90f) * At(0.285f, 0.85f, -0.1f));
        u.Pair("spine2", Spike(MaterialSlot.Gunmetal, 0.108f * s, 0.15f * s, 10).Moved(Rot(90f)),
            At(0.285f, 0.85f, -0.28f));
        u.Pair("spine2", Spike(MaterialSlot.Energy, 0.082f * s, (champion ? 0.3f : 0.22f) * s, 8).Moved(Rot(-90f)),
            At(0.285f, 0.85f, -0.38f));

        if (elite)
        {
            Vector2[] wing = [V(-0.14f, 0f), V(-0.08f, 0.12f), V(0.1f, 0.12f), V(0.14f, 0f)];
            u.Pair("spine2", Slab(MaterialSlot.Armor, 0.034f, 0.006f, wing).Moved(Rot(0f, 90f, 0f)),
                At(0.285f, 0.85f + (0.084f * s), -0.17f));
        }
    }
}
