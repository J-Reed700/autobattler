using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Bastion Cleric (<c>aegis_bastion_cleric</c>): an Aegis Rare Medium radiant gold-and-azure armored combat cleric
/// wearing a crested white-and-gold helm with cyan eyes, azure plate cuirass and royal navy tabard, holding a
/// haloed golden healing staff-censer in the right hand and a compact hexagonal buckler strapped to the left forearm
/// beneath a radiant healing light orb. Elite broadens the cleric with layered gold-edged pauldrons, armored tassets,
/// rerebraces, winged helm temples, a larger buckler, and a closed halo-ring staff cradling a larger solar healing
/// orb; Champion crowns the helm with a radiant golden halo, drapes a flowing gold-trimmed navy cape, upgrades to
/// box tassets, and amplifies the staff's radiant rays and healing orb.
/// </summary>
public static partial class Designs
{
    private static UnitBuild AegisBastionCleric(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.09f : 1f;
        var u = ClericPalette(new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.02f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.04f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.02f * tier.Size()));
        TokenStance.Square(u, knees: 16f, headOn: true);
        ClericPose(u);
        ClericArmor(u, elite, king);
        ClericArms(u, tier, elite, king);
        return u;
    }

    private static UnitBuild ClericPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#4e7eb5", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#d4dee8", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#e4b448", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#e8be56", 0.16f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#243d6b")))
        .Style(MaterialSlot.Gunmetal, Dulled("#3d4758", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c101a")))
        .Style(MaterialSlot.Energy, Capped("#5ff2ff"))
        .Style(MaterialSlot.Lava, Ember("#ffe47a"))
        .Glow(Rgb.FromHex("#5ff2ff"))
        .Backdropped(Rgb.FromHex("#12243c"));

    private static void ClericPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.48f, -0.82f, 0.24f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.32f, -0.05f, 0.94f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.80f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.92f, -0.26f, 0.24f));
    }

    private static void ClericArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Armor,
                Slit = MaterialSlot.Abyss, Tee = false, Ridge = true, VisorSweep = 104f,
            },
            Faces.ExpVisorEyes(new Vector3(0f, 1.711f, 0.132f), "#5ff2ff", "#e8ffff"),
            new BladeCrest
            {
                Crown = new Vector3(0f, 1.84f, -0.01f), Metal = MaterialSlot.Trim,
                Height = king ? 0.19f : elite ? 0.16f : 0.13f,
            },
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Top = 1.06f, Hem = 0.58f,
                Sweep = 56f, Belt = null, Star = true },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.14f : elite ? 1.06f : 0.92f },
            new Gauntlets { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, ClosedCuff = true },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Sabatons = elite ? 1.18f : 1.04f });
        ClericUpgrades(u, elite, king);
    }

    private static void ClericUpgrades(UnitBuild u, bool elite, bool king)
    {
        if (elite)
        {
            u.With(
                new HelmWings { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Length = king ? 0.19f : 0.16f },
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
                new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                    Tabard = MaterialSlot.Cloth });
        }
        if (king)
        {
            u.With(
                new Halo { Material = MaterialSlot.Gold, Centre = new Vector3(0f, 1.78f, -0.18f),
                    Radius = 0.28f, Frontal = true },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                    Hem = 0.22f, Flare = 1.90f, BackOffset = 0.04f });
        }
    }

    private static void ClericArms(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(
            new SunStaff
            {
                Hand = "hand.R", Aim = new Vector3(-0.14f, 0.98f, 0.08f), Grounded = true,
                Shaft = MaterialSlot.Gunmetal, Gilt = MaterialSlot.Gold,
                Sun = MaterialSlot.Lava, Banded = true, Face = ScreenPlane.Toward(u),
                Head = tier == Tier.Standard ? StaffHead.Crescent : StaffHead.Ring,
                SunRadius = 0.072f, RingSunRadius = king ? 0.095f : 0.078f,
                ArcRadius = king ? 0.165f : 0.140f, Rays = 8, RingRays = king ? 12 : 8,
            },
            new HexTarge
            {
                Arm = "forearm.L", Mount = new Vector3(0.66f, 1.44f, -0.04f),
                Face = new Vector3(0.36f, 0f, 0.93f), Pointy = true,
                Radius = king ? 0.24f : elite ? 0.21f : 0.18f,
                Depth = elite ? 0.036f : 0.028f, Standoff = 0.085f,
                Board = MaterialSlot.Plate, Rim = MaterialSlot.Trim, RimWidth = 0.036f,
            });

        // Radiant healing light orb floating cleanly above the buckler shoulder on the left side.
        Matrix4x4 orbFrame = Symmetry.ChestFrame(u, 1.56f, 0.14f);
        float orbR = king ? 0.078f : elite ? 0.068f : 0.058f;
        u.Rigid("spine.003", Ball(MaterialSlot.Lava, orbR, 12), At(0.46f, 0.08f, 0.06f) * orbFrame);
        if (king)
        {
            u.Rigid("spine.003", Torus.Of(MaterialSlot.Energy, orbR * 1.42f, 0.014f, 16, 6).Moved(Rot(90f)),
                At(0.46f, 0.08f, 0.06f) * orbFrame);
        }
    }
}
