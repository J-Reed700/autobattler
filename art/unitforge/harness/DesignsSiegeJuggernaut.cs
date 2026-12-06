using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Siege Juggernaut (`kinetic_impact_warden`): a squat, heavily bulked Kinetic juggernaut in crimson slab armour and
/// a steel visor helm with a burning orange-white visor bar sunk between broad shoulders, braced wide on short legs
/// backed by symmetric twin hydraulic heel spikes, with layered mechanical knuckle-ram gauntlets planted cleanly
/// inside a level vented shockwave ring floating round the chest on twin shoulder struts. Upper arms angle clearly
/// outward over a dark gunmetal undersuit for crisp arm-torso separation. The elite adds triple box tassets, a steel
/// plackart, heavier shoulder plates, armoured vent cowls on a thicker shockwave ring and heavier knuckle-ram
/// gauntlets; the champion crowns the helm with a centred sculpted vector crest and adds a glowing outer shockwave
/// rail.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SiegeJuggernaut(Tier tier)
    {
        float girth = tier >= Tier.Elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(1.36f * girth, 0.96f, "spine.001", "spine.002", "spine.003")
            .Bones(1.32f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.34f * girth, 0.88f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.28f, 1.28f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("neck", 1.15f, 0.45f)
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#a8423e")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#ee9a3a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a3c48")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#484c58")))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff6a3a"))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Scaled(tier.Size() * 1.35f);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 42f, headOn: true);
        JuggernautStance(u);
        AttachJuggernautKit(u, tier);
        return u;
    }

    private static void AttachJuggernautKit(UnitBuild u, Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R"), "neck", "head"]);
        u.Paint(MaterialSlot.Gunmetal, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R");
        u.With(
            JuggernautHelm,
            new Breastplate { Keel = null, Trim = MaterialSlot.Trim, Plackart = elite ? MaterialSlot.Plate : null },
            new DomePauldrons { Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0f, -0.02f, 0f)),
                Plate = MaterialSlot.Armor, Size = elite ? 1.34f : 1.22f },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Belt = MaterialSlot.Armor,
                Lames = elite ? 3 : 2 },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal, Knee = MaterialSlot.Plate,
                Sabatons = elite ? 1.25f : 1.05f },
            new RecoilSpike { Bone = "shin.L", Plant = new(0.24f, -0.22f) },
            new RecoilSpike { Bone = "shin.R", Mount = new(-0.089f, 0.26f, -0.04f), Plant = new(-0.24f, -0.22f) },
            new ShockwaveRing
            {
                Centre = new Vector3(0f, 1.46f, -0.04f),
                Radius = champion ? 0.80f : 0.72f, TubeRadius = elite ? 0.050f : 0.048f,
                Tilt = 18f, Cowls = elite ? MaterialSlot.Armor : null,
                OuterRail = champion ? MaterialSlot.Energy : null,
            });
        AttachImpactFists(u, elite);
        if (champion) u.With(new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = 0.21f });
    }

    private static void JuggernautStance(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, shoulder - chest);
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.24f, -0.6f + lift)
                + (ScreenPlane.Toward(u) * 0.24f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.48f, -0.18f));
            Hands.Curl(u, "hand" + arm, 80f);
        }
    }

    private static void AttachImpactFists(UnitBuild u, bool elite)
    {
        float s = elite ? 1.15f : 1f;
        Matrix4x4 at = At(0.76f, 1.44f, -0.06f);
        u.With(new Gauntlets { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gunmetal,
            Couter = elite ? MaterialSlot.Gunmetal : null, Size = elite ? 1.15f : 1.04f });
        u.Pair("hand.L", Box(MaterialSlot.Gunmetal, 0.12f * s, 0.16f * s, 0.12f * s, 0.016f), at);
        u.Pair("hand.L", Box(MaterialSlot.Plate, 0.138f * s, 0.11f * s, 0.14f * s, 0.014f),
            At(0f, 0.02f * s, 0f) * at);
        u.Pair("hand.L", Box(MaterialSlot.Gunmetal, 0.146f * s, 0.075f * s, 0.148f * s, 0.014f),
            At(0f, -0.055f * s, 0.01f * s) * at);
        u.Pair("hand.L", Box(MaterialSlot.Trim, 0.15f * s, 0.03f * s, 0.152f * s, 0.006f),
            At(0f, -0.01f * s, 0f) * at);
    }

    private static Greathelm JuggernautHelm => new()
    {
        Metal = MaterialSlot.Plate, Trim = MaterialSlot.Plate, Flat = true, Dome = 0.72f, Drop = 0.94f, Ridge = false,
        Brow = 0.006f, Tee = false, Flare = 0.08f, Visor = 0.032f, VisorSweep = 92f,
        Slit = MaterialSlot.Energy, Recess = MaterialSlot.Abyss, Hem = MaterialSlot.Gunmetal,
    };
}
