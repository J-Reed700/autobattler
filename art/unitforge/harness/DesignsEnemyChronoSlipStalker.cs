using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Chrono Slip Stalker (<c>enemy_chrono_slip_stalker</c>): a distinct Chrono-enemy lamellar skirmisher in layered
/// bronze-and-slate armor (<see cref="Lorica"/> with slate lamellar belly lames), an asymmetric bronze shoulder guard
/// on the leading left shoulder, armored greaves, and a sleek peaked visor-helm with a burning amber-teal visor slit,
/// poised in an agile asymmetric skirmisher guard with curved bronze-hilted chrono-sickles. Elite upgrades with twin
/// layered bronze shoulder guards, plated lamellar tassets, a swept helm fin-crest, and longer glowing-edged
/// chrono-sabres; Champion crowns the peaked helm with a dramatic swept bronze crescent crest, drapes a tattered
/// slate-and-bronze war-cloak, and unleashes oversized curved glowing chrono-war-sickles.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyChronoSlipStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.10f : elite ? 1.05f : 1f;
        var u = StyleSlipStalker(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.02f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.00f * girth, 0.94f, "shoulder.L", "shoulder.R")
            .Bones(1.02f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.24f, 1.20f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.02f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 20f, headOn: true);
        SlipStalkerPose(u);
        AttachSlipStalkerArmor(u, elite, king);
        AttachSlipStalkerHead(u, elite, king);
        AttachSlipStalkerSickles(u, tier);
        return u;
    }

    private static UnitBuild StyleSlipStalker(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1b2830")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#33424a")))
        .Style(MaterialSlot.Armor, Dulled("#9c7246", 0.14f))
        .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#5d707a")))
        .Style(MaterialSlot.Trim, Dulled("#d4a456", 0.12f))
        .Style(MaterialSlot.Gold, Dulled("#f0be58", 0.12f))
        .Style(MaterialSlot.Gunmetal, Dulled("#38444c", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a1014")))
        .Style(MaterialSlot.Energy, Capped("#52f2c8"))
        .Style(MaterialSlot.Lava, Ember("#ffb84d"))
        .Glow(Rgb.FromHex("#52f2c8"))
        .Backdropped(Rgb.FromHex("#122228"));

    private static void SlipStalkerPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.46f, -0.82f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.48f, 0.14f, 0.86f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.50f, -0.82f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.78f, -0.40f, 0.34f));
        Hands.Curl(u, "hand.L", 76f);
        Hands.Curl(u, "hand.R", 76f);
    }

    private static void AttachSlipStalkerArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Lorica { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Scarf = MaterialSlot.Cloth,
                Hoops = king ? 4 : 3, Waist = 0.98f },
            new Tassets { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Belt = MaterialSlot.Gunmetal,
                Size = king ? 1.02f : 0.92f, Tabard = MaterialSlot.Cloth },
            new LimbPlate { Bone = "forearm.L", Span = new(0.12f, 0.68f),
                Radii = new(elite ? 0.064f : 0.058f, elite ? 0.054f : 0.048f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim },
            new LimbPlate { Bone = "forearm.L", Span = new(0.64f, 0.71f),
                Radii = new(elite ? 0.058f : 0.052f, elite ? 0.060f : 0.054f),
                Plate = MaterialSlot.Trim },
            new Greaves { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Armor,
                Knee = elite ? MaterialSlot.Gold : MaterialSlot.Armor, Pointed = elite,
                Girth = king ? 1.10f : 1.04f, Sabatons = king ? 1.14f : 1.04f });
        AttachLamellarRibs(u, elite, king);
        AttachSlipStalkerShoulders(u, elite, king);
    }

    private static void AttachSlipStalkerShoulders(UnitBuild u, bool elite, bool king)
    {
        if (!elite)
        {
            AttachAsymmetricShoulderGuard(u);
            return;
        }
        u.With(
            new SegmentataShoulders { Plate = MaterialSlot.Armor, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Lames = king ? 4 : 3 },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim,
                Lames = king ? 2 : 1, Width = king ? 1.00f : 0.94f, Offset = 0.012f });
        if (king)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Armor, Collar = false, Torn = true,
                Hem = 0.24f, Flare = 1.85f, Panels = 2 });
        }
    }

    private static void AttachLamellarRibs(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.24f, 0.195f, "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Plate, 0.26f, 0.052f, 0.048f, 0.010f), At(0f, -0.09f, 0f) * chest);
        u.Rigid("spine.002", Box(MaterialSlot.Plate, 0.28f, 0.052f, 0.048f, 0.010f), At(0f, 0.01f, 0.006f) * chest);
        u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, 0.16f, 0.13f, 0.052f, 0.012f), At(0f, 0.12f, 0.008f) * chest);
        if (!elite) return;
        u.Rigid("spine.002", Box(MaterialSlot.Gold, 0.12f, 0.088f, 0.058f, 0.008f), At(0f, 0.12f, 0.012f) * chest);
        u.Rigid("spine.002", Ball(king ? MaterialSlot.Energy : MaterialSlot.Lava, 0.026f, 8),
            At(0f, 0.12f, 0.040f) * chest);
    }

    private static void AttachAsymmetricShoulderGuard(UnitBuild u)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.44f, 0.06f, "spine.003");
        u.Rigid("spine.003", Ball(MaterialSlot.Armor, 0.112f, 0.088f, 0.118f, 12, 7), At(0.215f, 0.015f, 0f) * sh);
        u.Rigid("spine.003", Box(MaterialSlot.Plate, 0.122f, 0.036f, 0.132f, 0.008f), At(0.232f, -0.032f, 0f) * sh);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.126f, 0.018f, 0.136f, 0.005f), At(0.238f, -0.055f, 0f) * sh);
    }

    private static void AttachSlipStalkerHead(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm { Metal = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Hem = MaterialSlot.Gunmetal,
                Dome = 0.96f, Drop = 0.92f, Flare = 0.10f, Ridge = true, Brow = 0.012f, Tee = false, Nasal = null,
                Slit = MaterialSlot.Abyss, Visor = 0.032f, VisorSweep = 108f, Recess = MaterialSlot.Abyss },
            Faces.ExpVisorBar(new Vector3(0f, 1.714f, 0.135f), "#ffb84d", "#e8fff6"));
        Matrix4x4 helm = ViewerFrame.On(u, "head", new Vector3(0f, 1.845f, 0f));
        u.Rigid("head", Spike(MaterialSlot.Armor, 0.072f, king ? 0.14f : 0.10f, 6), At(0f, -0.01f, 0f) * helm);
        Vector2[] peak = [V(-0.125f, -0.095f), V(0f, -0.132f), V(0.125f, -0.095f),
            V(0.105f, -0.075f), V(0f, -0.102f), V(-0.105f, -0.075f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.032f, 0.005f, peak), At(0f, 0f, 0.095f) * helm);
        if (elite && !king)
        {
            Vector2[] fin = [V(-0.024f, 0.02f), V(0.024f, 0.02f), V(0.018f, 0.15f), V(0f, 0.21f), V(-0.018f, 0.15f)];
            u.Rigid("head", Slab(MaterialSlot.Armor, 0.028f, 0.005f, fin), helm);
            u.Rigid("head", Box(MaterialSlot.Lava, 0.014f, 0.085f, 0.034f, 0.003f), At(0f, 0.11f, 0.004f) * helm);
        }
        if (!king) return;
        Vector3[] arc = [new(-0.26f, 0.20f, 0f), new(-0.18f, 0.07f, 0f), new(-0.08f, 0.02f, 0f),
            new(0f, 0.01f, 0f), new(0.08f, 0.02f, 0f), new(0.18f, 0.07f, 0f), new(0.26f, 0.20f, 0f)];
        u.Rigid("head", Tube(MaterialSlot.Gold, arc, [0.008f, 0.022f, 0.030f, 0.034f, 0.030f, 0.022f, 0.008f], 8),
            At(0f, 0.04f, 0.02f) * helm);
        u.Rigid("head", Stars.FourPoint(MaterialSlot.Energy, 0.064f, 0.030f, 0.36f), At(0f, 0.11f, 0.025f) * helm);
    }

    private static void AttachSlipStalkerSickles(UnitBuild u, Tier tier)
    {
        AttachCurvedChronoSickle(u, "hand.R", Vector3.Normalize(ScreenPlane.Mirrored(u, -1f, 0.64f, 0.77f)), tier);
        AttachCurvedChronoSickle(u, "hand.L", Vector3.Normalize(ScreenPlane.Mirrored(u, 1f, 0.68f, -0.73f)), tier);
    }

    private static void AttachCurvedChronoSickle(UnitBuild u, string hand, Vector3 aim, Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion, left = hand == "hand.L";
        float len = (king ? 0.66f : elite ? 0.54f : 0.42f) * (left ? 0.90f : 1f);
        float bend = (king ? 0.19f : elite ? 0.15f : 0.11f) * (left ? 0.92f : 1f);
        float wid = (king ? 0.082f : elite ? 0.070f : 0.058f) * (left ? 0.96f : 1f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, aim), ScreenPlane.Toward(u));
        // High-contrast charcoal-steel gloved fist + armored knuckle bar clearly wrapping the hilt between cuff and guard.
        u.Rigid(hand, Box(MaterialSlot.Gunmetal, 0.070f, 0.088f, 0.070f, 0.018f), At(0.004f, 0f, 0f) * fist);
        u.Rigid(hand, Box(MaterialSlot.Plate, 0.024f, 0.068f, 0.076f, 0.007f), At(-0.026f, 0f, 0f) * fist);
        u.Rigid(hand, Tube(MaterialSlot.Gunmetal, [new(0f, -0.115f, 0f), new(0f, 0.110f, 0f)], 0.017f, 7), fist);
        u.Rigid(hand, Ball(MaterialSlot.Gold, 0.026f, 8), At(0f, -0.125f, 0f) * fist);
        u.Rigid(hand, Box(MaterialSlot.Gold, wid * 1.55f, 0.026f, 0.036f, 0.005f), At(0f, 0.108f, 0f) * fist);
        // Outward (-X) convex glowing cutting edge and inward (+X) concave spine in TurnedToward grip space.
        Vector2[] blade = [
            V(-wid * 0.45f, 0.115f), V(wid * 0.38f, 0.115f),
            V((bend * 0.22f) + (wid * 0.34f), 0.115f + (len * 0.44f)),
            V((bend * 0.68f) + (wid * 0.22f), 0.115f + (len * 0.78f)),
            V(bend * 1.12f, 0.115f + len),
            V((bend * 0.56f) - (wid * 0.52f), 0.115f + (len * 0.80f)),
            V((bend * 0.12f) - (wid * 0.68f), 0.115f + (len * 0.45f)),
        ];
        u.Rigid(hand, Slab(MaterialSlot.Plate, 0.022f, 0.006f, blade), fist);
        Vector3[] edge = [
            new(-wid * 0.45f, 0.135f, 0f),
            new((bend * 0.12f) - (wid * 0.69f), 0.115f + (len * 0.45f), 0f),
            new((bend * 0.56f) - (wid * 0.53f), 0.115f + (len * 0.80f), 0f),
            new(bend * 1.12f, 0.115f + len, 0f),
        ];
        u.Rigid(hand, Tube(elite ? MaterialSlot.Energy : MaterialSlot.Lava, edge, king ? 0.022f : 0.017f, 6, 0.5f,
            Vector3.UnitZ), fist);
    }
}
