using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Rift Warden (<c>chrono_rift_warden</c>): a Chrono Rare Medium sleek cobalt-and-brass temporal frontline warden
/// with an hourglass-crested visor helm, a cobalt-and-brass chrono halberd-spear in the right hand, and a floating
/// brass-and-cyan temporal ring shield projected on the left forearm. Elite broadens the silhouette with layered
/// cobalt pauldrons, armored tassets, rerebraces, a taller hourglass helm crest, a broader halberd blade with clock
/// guard, and a doubled concentric temporal ring shield; Champion crowns the helm with a gilt clock halo, drapes a
/// sweeping midnight-cobalt cape, widens the temporal ring shield with cardinal clock lugs, and blazes the halberd
/// with a luminous cyan cutting edge.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ChronoRiftWarden(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.09f : 1f;
        var u = RiftWardenPalette(new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.98f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.00f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.02f * girth, 1.03f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.04f * tier.Size()));
        TokenStance.Square(u, knees: 16f, headOn: true);
        RiftWardenPose(u);
        RiftWardenArmor(u, elite, king);
        RiftWardenArms(u, elite, king);
        return u;
    }

    private static UnitBuild RiftWardenPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#2e5d96", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#d6c69c", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#e2b44c", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#e6be58", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1a3454")))
        .Style(MaterialSlot.Gunmetal, Dulled("#3a4858", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a101a")))
        .Style(MaterialSlot.Energy, Capped("#52f8e8"))
        .Style(MaterialSlot.Lava, Ember("#c8fff8"))
        .Glow(Rgb.FromHex("#52f8e8"))
        .Backdropped(Rgb.FromHex("#0e2438"));

    private static void RiftWardenPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.48f, -0.82f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.34f, -0.06f, 0.94f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.80f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.92f, -0.24f, 0.24f));
        Hands.Curl(u, "hand.L", 72f);
    }

    private static void RiftWardenArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
                Slit = MaterialSlot.Abyss, Tee = false, Ridge = true, VisorSweep = 104f,
            },
            Faces.ExpVisorEyes(new Vector3(0f, 1.711f, 0.132f), "#52f8e8", "#e8ffff"),
            new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                Width = elite ? 0.96f : 0.88f },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Top = 1.06f, Hem = 0.58f,
                Sweep = 52f, Belt = null },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.16f : elite ? 1.06f : 0.90f },
            new Gauntlets { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, ClosedCuff = true },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = elite, Sabatons = elite ? 1.18f : 1.04f });

        RiftWardenCrestAndUpgrades(u, elite, king);
    }

    private static void RiftWardenCrestAndUpgrades(UnitBuild u, bool elite, bool king)
    {
        // Hourglass brow motif above the visor on the helm's front crest.
        Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.815f, 0f));
        float h = king ? 0.15f : elite ? 0.125f : 0.095f;
        Vector2[] hourglass = [V(-0.042f, 0f), V(0.042f, 0f), V(0.014f, h * 0.5f),
            V(0.046f, h), V(-0.046f, h), V(-0.014f, h * 0.5f)];
        u.Rigid("head", Slab(MaterialSlot.Trim, 0.020f, 0.004f, hourglass), At(0f, 0f, 0.075f) * brow);

        if (elite)
        {
            u.With(
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
                new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                    Tabard = MaterialSlot.Cloth });
        }
        if (king)
        {
            u.With(
                new ClockHalo { Centre = new Vector3(0f, 1.78f, -0.20f), Radius = 0.28f,
                    Hands = null, Quarters = true },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                    Hem = 0.20f, Flare = 1.92f, BackOffset = 0.04f });
        }
    }

    private static void RiftWardenArms(UnitBuild u, bool elite, bool king)
    {
        u.With(new AegisGlaive
        {
            Hand = "hand.R", Aim = new Vector3(-0.18f, 0.98f, 0.08f),
            Length = king ? 0.62f : elite ? 0.56f : 0.48f, Butt = 0.96f,
            Reach = king ? 0.62f : elite ? 0.54f : 0.44f,
            Breadth = king ? 0.078f : elite ? 0.068f : 0.054f,
            Guard = king ? 0.092f : elite ? 0.080f : 0.068f,
            Blade = MaterialSlot.Plate, Shaft = MaterialSlot.Gunmetal,
            Trim = MaterialSlot.Trim, Edge = MaterialSlot.Energy,
        });

        // Floating temporal ring shield projected cleanly from a brass wrist emitter on forearm.L.
        Matrix4x4 shield = At(0f, 0f, 0.130f) * LimbFrame.Square(u, "forearm.L",
            new Vector3(0.72f, 1.44f, -0.04f), new Vector3(0.36f, 0f, 0.93f), Vector3.UnitY);
        float r = king ? 0.27f : elite ? 0.23f : 0.19f;
        u.Rigid("forearm.L", Cyl(MaterialSlot.Trim, 0.044f, 0.11f, 10), Rot(90f, 0f, 0f) * At(0f, 0f, -0.06f) * shield);
        u.Rigid("forearm.L", Slab(MaterialSlot.Energy, 0.022f, 0.004f, Polygons.Regular(20, r * 0.86f)), shield);
        u.Rigid("forearm.L", Torus.Of(MaterialSlot.Trim, r, 0.026f, 22, 8).Moved(Rot(90f)), shield);
        if (elite)
        {
            float eh = r * 0.48f, ew = r * 0.34f;
            u.Rigid("forearm.L", Slab(MaterialSlot.Armor, 0.028f, 0.004f,
                V(-ew, -eh), V(ew, -eh), V(ew * 0.34f, 0f), V(ew, eh), V(-ew, eh), V(-ew * 0.34f, 0f)),
                At(0f, 0f, 0.006f) * shield);
            for (int k = 0; k < 4; k++)
            {
                u.Rigid("forearm.L", Box(MaterialSlot.Trim, 0.048f, 0.072f, 0.026f, 0.005f),
                    At(0f, r + 0.016f, 0f) * Rot(0f, 0f, k * 90f) * shield);
            }
        }
        if (king)
        {
            u.Rigid("forearm.L", Torus.Of(MaterialSlot.Energy, r * 1.28f, 0.024f, 24, 6).Moved(Rot(90f)),
                At(0f, 0f, -0.012f) * shield);
        }
    }
}
