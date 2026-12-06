using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Plasma Marksman (Breach Legion enemy): a poncho-wrapped sniper in slate fatigues, dark boots and steel-grey
/// gauntlets, wearing a steel-grey monoeye helmet with a single large pale-blue lens and a power-cell belt at the
/// hips. Both elbows stand clearly out from the torso as both hands grip the vertical pistol grip and foregrip of a
/// levelled plasma rifle ringed near the muzzle by a khaki heat-sink collar, with a glowing coolant core and
/// superheated orange muzzle. Elite adds a khaki ballistic chest plate over the poncho, steel-grey shoulder
/// pauldrons, shin guards, an armored helmet ridge, and a heavier rifle shroud with a second heat-sink ring; champion
/// keeps all elite gear, adds brass rifle accents, and flies a Breach Legion war banner from a back antenna.
/// </summary>
public static partial class Designs
{
    private static UnitBuild PlasmaMarksman(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.1f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Pistol_Aim_Neutral", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, ["thigh.L", "thigh.R", "shin.L", "shin.R",
                "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R"])
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, ["foot.L", "foot.R", "toe.L", "toe.R"])
            .Bones(1.02f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.1f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.1f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8892a2")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#b0aca0")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#5c6678")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#383e48")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#2d323d")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#d0a048"))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#12151c")))
            .Style(MaterialSlot.Crystal, MutedStyles.Capped("#5eb8ff"))
            .Style(MaterialSlot.Energy, Kit.Ember("#7ac8ff"))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#7ac8ff"))
            .Backdropped(Rgb.FromHex("#161a22"))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        AttachMarksmanGear(u, tier, elite, girth, AimPlasmaRifle(u));
        return u;
    }

    private static void AttachMarksmanGear(UnitBuild u, Tier tier, bool elite, float girth, Vector3 aim)
    {
        u.With(
            new RespiratorHelm { Filters = false, Monoeye = true, Ridge = elite },
            Faces.LegionMonoeye(),
            new Poncho
            {
                Girth = girth, Hem = MaterialSlot.Hide,
                Armor = elite ? MaterialSlot.Plate : null, Cells = MaterialSlot.Trim,
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, HandPlate = false },
            new LimbPlate { Span = new(0.5f, 1.02f), Radii = new(0.066f, 0.06f),
                Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Gunmetal },
            MarksmanRifle(tier, aim));
        if (elite)
        {
            u.With(
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 1.08f },
                new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                    Knees = MaterialSlot.Armor, Sweep = 210f, Girth = 1.12f });
        }
        if (tier == Tier.Champion) u.With(MarksmanBanner());
    }

    private static BackPole MarksmanBanner() => new()
    {
        Mount = new Vector3(0.18f, 1.32f, -0.22f),
        Lean = new Vector3(0.08f, 1f, 0f),
        Length = 0.88f,
        Banner = new PoleBanner
        {
            Width = 0.22f, Height = 0.36f, Cloth = MaterialSlot.Cloth,
            Bar = MaterialSlot.Trim, Charge = MaterialSlot.Trim,
        },
    };

    private static PlasmaRifle MarksmanRifle(Tier tier, Vector3 aim) => tier switch
    {
        Tier.Champion => new PlasmaRifle
        {
            Aim = aim, Length = 1.18f, Rings = 2,
            Shroud = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
        },
        Tier.Elite => new PlasmaRifle
        {
            Aim = aim, Length = 1.12f, Rings = 2, Shroud = MaterialSlot.Armor,
        },
        _ => new PlasmaRifle { Aim = aim, Length = 1.06f, Rings = 1 },
    };

    private static Vector3 AimPlasmaRifle(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.76f, -0.58f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.20f, 0.08f, 0.84f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.72f, 0.25f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.42f, 0.14f, 0.78f));
        return Vector3.Normalize(new Vector3(-1f, 0.04f, 0.08f));
    }
}
