using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Recoil Gunner (`kinetic_recoil_gunner`): a stocky Kinetic slug-gunner standing wide and symmetrical under a
/// crimson ear-defender visor helm with a burning orange-white visor bar, bracing a stubby fat gunmetal hand-cannon
/// with a crimson drum magazine and a vented gunmetal-and-trim muzzle brake glowing orange-red across his chest/waist
/// in both bright steel fists (with contrasting dark slate upper arms and gunmetal forearms), anchored by a
/// hydraulic recoil spike planted behind his trailing heel. The elite adds an armoured drum and barrel shroud, a
/// fourth baffle, a steel plackart, heavy shoulder pauldrons and gunmetal forearm vambraces; the champion flies an
/// orange-on-slate Kinetic chevron pennant from a pole mounted over his trailing shoulder and enlarges the muzzle
/// brake.
/// </summary>
public static partial class Designs
{
    private static UnitBuild RecoilGunner(Tier tier)
    {
        float girth = tier >= Tier.Elite ? 1.14f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(1.24f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.18f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f * girth, 0.96f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.14f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#a8423e")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#ee9a3a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a3c48")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#484c58")))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff6a3a"))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        AttachGunnerKit(u, tier, AimCannon(u));
        return u;
    }

    private static void AttachGunnerKit(UnitBuild u, Tier tier, Vector3 aim)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.Paint(MaterialSlot.Cloth, "upper_arm.L", "upper_arm.R");
        u.Paint(MaterialSlot.Gunmetal, ["neck", "head", "forearm.L", "forearm.R",
            "foot.L", "foot.R", "toe.L", "toe.R"]);
        u.Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.With(
            GunnerHelm,
            new Breastplate { Keel = null, Trim = MaterialSlot.Trim, Plackart = elite ? MaterialSlot.Plate : null },
            new DomePauldrons { Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0f, -0.02f, 0f)),
                Plate = MaterialSlot.Armor, Size = elite ? 1.32f : 1.12f },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal, Knee = MaterialSlot.Plate,
                Sabatons = elite ? 1.25f : 1f },
            new RecoilSpike(),
            new RecoilCannon
            {
                Aim = aim, Hand = "hand.L", Fore = "hand.R", Baffles = elite ? 4 : 3,
                BrakeScale = champion ? 1.24f : elite ? 1.1f : 1f,
                DrumArmour = elite ? MaterialSlot.Plate : null,
            });
        AttachEarDefenders(u);
        if (elite)
        {
            u.With(new LimbPlate { Bone = "forearm.L", Span = new(0.10f, 0.90f),
                Radii = new(0.070f, 0.056f), Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Trim });
        }
        if (champion) u.With(GunnerBanner);
    }

    private static void AttachEarDefenders(UnitBuild u)
    {
        u.Pair("head", Cyl(MaterialSlot.Gunmetal, 0.056f, 0.048f, 10).Moved(Rot(0f, 0f, 90f)),
            At(0.118f, 1.69f, 0.003f));
        u.Pair("head", Cyl(MaterialSlot.Trim, 0.034f, 0.056f, 10).Moved(Rot(0f, 0f, 90f)),
            At(0.126f, 1.69f, 0.003f));
    }

    private static Vector3 AimCannon(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 rear = chest + ScreenPlane.Mirrored(u, 1f, 0.10f, -0.24f) + (ScreenPlane.Toward(u) * 0.42f);
        Vector3 front = chest + ScreenPlane.Mirrored(u, -1f, 0.28f, -0.29f) + (ScreenPlane.Toward(u) * 0.46f);
        Limbs.Reach(u, ".L", rear, ScreenPlane.Mirrored(u, 1f, 0.76f, -0.18f));
        Limbs.Reach(u, ".R", front, ScreenPlane.Mirrored(u, -1f, 0.76f, -0.18f));
        return Vector3.Normalize(front - rear);
    }

    private static Greathelm GunnerHelm => new()
    {
        Metal = MaterialSlot.Armor, Trim = MaterialSlot.Armor, Flat = true, Dome = 0.78f, Drop = 0.96f, Ridge = false,
        Brow = 0.006f, Tee = false, Flare = 0.08f, Visor = 0.032f, VisorSweep = 92f,
        Slit = MaterialSlot.Energy, Recess = MaterialSlot.Abyss, Hem = MaterialSlot.Gunmetal,
    };

    private static BackPole GunnerBanner => new()
    {
        Mount = new Vector3(0.14f, 1.36f, -0.22f), Lean = new Vector3(0.16f, 1f, 0f), Length = 0.64f,
        Banner = new PoleBanner
        {
            Width = 0.2f, Height = 0.28f, Cloth = MaterialSlot.Cloth,
            Charge = MaterialSlot.Trim, Chevron = true,
        },
    };
}
