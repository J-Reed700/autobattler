using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Rot Alchemist (<c>ossuary_rot_alchemist</c>): an Ossuary Rare Medium hooded and bone-masked plague alchemist in
/// verdigris-and-bone vestments, slung with a leather bandolier of glowing emerald toxic vials, wielding a bone
/// blight staff in the right hand and swinging a toxic blight censer in the left. Elite reinforces the cowl with
/// verdigris plating, adds weathered shoulder domes and forearm guards, upgrades the staff to a closed blight ring
/// cradling a larger emerald spore orb, and adds a halo-ringed censer; Champion crowns the hood with a branching
/// bone-spore crown, adds dorsal spore chimneys venting emerald clouds, drapes a tattered plague cape, and lights
/// the censer with toxic emerald flame.
/// </summary>
public static partial class Designs
{
    private static UnitBuild OssuaryRotAlchemist(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = AlchemistPalette(new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.98f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.98f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.02f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.02f * tier.Size()));
        TokenStance.Square(u, knees: 16f, headOn: true);
        AlchemistPose(u);
        AlchemistHeadAndGarb(u, elite, king);
        AlchemistGear(u, tier, elite, king);
        return u;
    }

    private static UnitBuild AlchemistPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#4c7d6e", 0.12f))
        .Style(MaterialSlot.Plate, Dulled("#dfd5b8", 0.12f))
        .Style(MaterialSlot.Bone, Dulled("#e2d8bc", 0.12f))
        .Style(MaterialSlot.Trim, Dulled("#a89054", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2c3938")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#4e3c34")))
        .Style(MaterialSlot.Gunmetal, Dulled("#384240", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a100c")))
        .Style(MaterialSlot.Energy, Capped("#4eff6e"))
        .Style(MaterialSlot.Lava, Ember("#b8ff78"))
        .Glow(Rgb.FromHex("#4eff6e"))
        .Backdropped(Rgb.FromHex("#12241c"));

    private static void AlchemistPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.48f, -0.82f, 0.24f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.34f, -0.06f, 0.94f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.78f, 0.22f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.54f, 0.04f, 0.84f));
    }

    private static void AlchemistHeadAndGarb(UnitBuild u, bool elite, bool king)
    {
        const float EyeY = 1.698f;
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Trim, Hem = MaterialSlot.Armor,
                Plating = elite ? MaterialSlot.Armor : null, MantleSweep = 230f, Tail = 1f,
            },
            Faces.ExpCowlEyes(new Vector3(0f, EyeY, DeepCowl.EyeDepth(0f, EyeY)), "#4eff6e", "#e2ffe6"));

        // Lower bone plague-beak mask seated strictly below the eyes inside the cowl opening.
        Matrix4x4 mask = ViewerFrame.On(u, "head", new Vector3(0f, 1.625f, 0f));
        u.Rigid("head", Spike(MaterialSlot.Bone, 0.048f, 0.115f, 6),
            Rot(78f, 0f, 0f) * At(0f, 0f, 0.072f) * mask);
        u.Rigid("head", Box(MaterialSlot.Bone, 0.095f, 0.056f, 0.055f, 0.012f),
            At(0f, 0.008f, 0.068f) * mask);

        u.With(
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = MaterialSlot.Armor,
                Buckle = MaterialSlot.Trim, Top = 1.44f, Sleeves = Sides.None },
            new GrenadeBandolier
            {
                Strap = MaterialSlot.Hide, Shells = MaterialSlot.Energy, Caps = MaterialSlot.Trim,
                Count = elite ? 5 : 4, Radius = 0.038f, Girth = elite ? 1.12f : 1.04f,
            },
            new LimbPlate { Bone = "forearm.L", Span = new(0.14f, 0.86f), Radii = new(0.068f, 0.054f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Bone });
        AlchemistUpgrades(u, elite, king);
    }

    private static void AlchemistUpgrades(UnitBuild u, bool elite, bool king)
    {
        if (elite)
        {
            u.With(
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = king ? 1.24f : 1.12f },
                new HighCollar { Plate = MaterialSlot.Bone, Trim = MaterialSlot.Trim, Height = 1.54f,
                    Flare = 1.10f, Sweep = 140f });
        }
        if (king)
        {
            u.With(
                new CoralCrown { Coral = MaterialSlot.Bone, Band = MaterialSlot.Armor, Tip = MaterialSlot.Energy,
                    Height = 0.19f, Branched = true, BrowY = 1.79f },
                new SporeChimneys { Stalk = MaterialSlot.Bone, Gills = MaterialSlot.Armor,
                    Vent = MaterialSlot.Energy, Flesh = MaterialSlot.Cloth, Scale = 0.62f, Both = true },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Armor, Collar = false,
                    Torn = true, Hem = 0.22f, Flare = 1.95f });
        }
    }

    private static void AlchemistGear(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(
            new SunStaff
            {
                Hand = "hand.R", Aim = new Vector3(-0.14f, 0.98f, 0.08f), Grounded = true,
                Shaft = MaterialSlot.Bone, Gilt = MaterialSlot.Armor, Sun = MaterialSlot.Energy,
                Banded = true, Face = ScreenPlane.Toward(u),
                Head = tier == Tier.Standard ? StaffHead.Claw : StaffHead.Ring,
                RingSunRadius = king ? 0.095f : 0.078f, ArcRadius = king ? 0.16f : 0.135f,
                RingRays = king ? 10 : 6,
            },
            new SunCenser
            {
                Hand = "hand.L", Aim = new Vector3(0.58f, 0.65f, 0.45f), Hang = new Vector3(0.16f, -1f, 0.06f),
                Haft = 0.24f, Links = elite ? 3 : 2, Link = 0.072f,
                Bowl = king ? 0.135f : elite ? 0.115f : 0.095f,
                Metal = MaterialSlot.Armor, Chain = MaterialSlot.Gunmetal, Glow = MaterialSlot.Energy,
                Ring = elite, Flame = king,
            });
    }
}
