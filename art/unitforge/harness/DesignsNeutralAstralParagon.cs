using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Astral Paragon (<c>neutral_astral_paragon</c>, Neutral Heroic Mythic-Contender): an iconic neutral champion in
/// burnished platinum plate, star-cobalt tabard and cape, gold star trim, and a smooth platinum knight greathelm
/// with a radiant starlight visor line. The right fist plants a star-cut greatsword beside the right leg while the
/// left forearm bears a glowing energy aegis buckler. Elite adds three-lame platinum-and-gold pauldrons,
/// rerebraces, box tassets, plated tabard, a wider starlight greatsword, a larger sunburst energy aegis shield,
/// and a fuller star-cobalt cape; Champion flattens the helm dome beneath a bright gold star crown, fans a
/// radiant starlight ray-crest behind the shoulders leaving 12 o'clock clear for the crown, ignites blazing
/// starlight edges along the greatsword, and drapes a grand star-cobalt cape to the ground.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NeutralAstralParagon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.14f : elite ? 1.07f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Bones(1.08f * girth, 1.03f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f, 1.32f, "shoulder.L", "shoulder.R")
            .Bones(1.12f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.10f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, TwoTone.Of("#b8c2d0", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#d6dce6")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#243e7c")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#e8be58")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Satin(Rgb.FromHex("#f2ca64")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3e4656")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#38445c")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c1220")))
            .Style(MaterialSlot.Energy, Capped("#7ee8ff"))
            .Style(MaterialSlot.Crystal, Capped("#46b8ff"))
            .Glow(Rgb.FromHex("#7ee8ff"))
            .Backdropped(Rgb.FromHex("#121a30"))
            .Scaled(1.08f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        AstralParagonPose(u);
        AttachAstralParagonKit(u, elite, champion);
        return u;
    }

    private static void AstralParagonPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.48f, -0.86f, 0.10f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.36f, -0.82f, 0.28f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.80f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.46f, -0.10f, 0.88f));
    }

    private static void AttachAstralParagonKit(UnitBuild u, bool elite, bool champion)
    {
        AttachParagonArmor(u, elite, champion);
        AttachParagonSwordAndCape(u, elite, champion);
        AttachEnergyAegisBuckler(u, elite, champion);
        if (elite)
        {
            u.With(
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
                new BoxTassets { Plate = MaterialSlot.Plate, Edge = MaterialSlot.Gold, Belt = MaterialSlot.Cloth, Lames = champion ? 2 : 1 });
        }
        if (champion)
        {
            u.With(
                new StarCrown { Seat = Seat.On("head").Resized(new(0f, 1.76f, 0f), 1.42f, new(0f, 0.024f, 0f)),
                    Tall = 0.12f, Gold = MaterialSlot.Gold },
                new RayCrest
                {
                    Gold = MaterialSlot.Gold, Glow = MaterialSlot.Energy,
                    Inner = 0.40f, Long = 0.76f, Short = 0.62f, SkipCentre = true,
                });
        }
    }

    private static void AttachParagonArmor(UnitBuild u, bool elite, bool champion) => u.With(
        new Greathelm
        {
            Metal = MaterialSlot.Plate, Trim = MaterialSlot.Gold, Hem = MaterialSlot.Gunmetal,
            Dome = champion ? 0.50f : 0.96f, Brow = 0.008f, Ridge = !champion, Tee = false,
            Slit = MaterialSlot.Abyss, Visor = 0.030f, VisorSweep = 92f, Recess = MaterialSlot.Abyss,
        },
        Faces.AstralParagonVisor(),
        new Breastplate
        {
            Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold, Width = 1.08f, Keel = null,
            Plackart = elite ? MaterialSlot.Armor : null, PlackartTrim = false,
        },
        new Tabard
        {
            Top = 1.08f, Hem = 0.62f, Sweep = 58f, Depth = 0.94f, Cloth = MaterialSlot.Cloth,
            Trim = MaterialSlot.Gold, Belt = null, Star = true, Plated = elite ? MaterialSlot.Armor : null,
        },
        new PlatePauldrons
        {
            Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold,
            Lames = elite ? 3 : 2, Size = champion ? 1.14f : elite ? 1.04f : 0.92f,
        },
        new Gauntlets { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold, ClosedCuff = true, HandPlate = false },
        new Greaves
        {
            Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
            Pointed = true, Sabatons = elite ? 1.24f : 1.06f,
        });

    private static void AttachParagonSwordAndCape(UnitBuild u, bool elite, bool champion) => u.With(
        new StarGreatsword
        {
            Hand = "hand.R", Aim = new(-0.20f, -0.97f, 0.08f), Facing = ScreenPlane.Toward(u),
            Blade = MaterialSlot.Plate, Edge = MaterialSlot.Energy, Guard = MaterialSlot.Gold,
            Haft = MaterialSlot.Cloth,
            Length = champion ? 0.86f : elite ? 0.80f : 0.74f,
            Width = champion ? 0.068f : elite ? 0.058f : 0.048f,
            Quillons = champion ? 0.22f : elite ? 0.18f : 0.14f,
            StarsCount = champion ? 3 : 2, BlazingEdge = champion, Mitt = MaterialSlot.Plate,
        },
        new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold,
            Hem = champion ? 0.22f : elite ? 0.34f : 0.48f,
            Flare = champion ? 2.25f : elite ? 1.65f : 1.25f,
        });

    private static void AttachEnergyAegisBuckler(UnitBuild u, bool elite, bool champion)
    {
        Hands.Curl(u, "hand.L", 75f);
        float r = champion ? 0.36f : elite ? 0.30f : 0.24f;
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.L", Hands.Grip(u, "hand.L", Vector3.UnitY),
            new Vector3(0.32f, 0f, 1f));
        Matrix4x4 face = At(0.05f, 0.02f, 0.08f) * grip;
        Vector2[] hex =
        [
            V(0f, r * 1.15f), V(r * 0.92f, r * 0.52f), V(r * 0.92f, -r * 0.52f),
            V(0f, -r * 1.15f), V(-r * 0.92f, -r * 0.52f), V(-r * 0.92f, r * 0.52f),
        ];
        Vector2[] inner = [.. hex.Select(p => p * 0.78f)];
        u.Rigid("hand.L", Slab(champion ? MaterialSlot.Gold : MaterialSlot.Plate, 0.040f, 0.010f, hex), face);
        u.Rigid("hand.L", Slab(MaterialSlot.Energy, 0.032f, 0.008f, inner), At(0f, 0f, 0.014f) * face);
        u.Rigid("hand.L", Stars.FourPoint(MaterialSlot.Gold, r * 0.62f, 0.024f, 0.36f), At(0f, 0f, 0.028f) * face);
        if (elite)
        {
            u.Rigid("hand.L", Ball(MaterialSlot.Crystal, r * 0.24f, r * 0.24f, 0.032f, 10, 6),
                At(0f, 0f, 0.036f) * face);
        }
    }
}
