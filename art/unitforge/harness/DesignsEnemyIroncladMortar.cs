using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Ironclad Mortar (<c>enemy_ironclad_mortar</c>, Ironclad Crucible Anchor): a heavy armored siege artillery
/// juggernaut in dark forged iron and molten orange-gold trim with a flat furnace helm and glowing amber visor,
/// carrying a thick wide-bore shoulder-mounted Siege Mortar Cannon with glowing ember muzzle while bracing a solid
/// iron tower shield on the right forearm and wielding a heavy forged siege war-hammer in the left hand. Elite bulks
/// up into a heavily plated siege bruiser with a wide bolted furnace chest-grille, massive 3-lame spiked furnace
/// pauldrons, armored rerebraces and banded gauntlets, a high iron blast collar, wide 2-lame box tassets, heavier
/// greaves, a larger banded Heavy Siege Cannon, a taller spiked Bulwark Shield, and a banded siege maul; Champion
/// ascends into a walking siege bunker titan with colossal bolted fortress pauldrons, a blazing dual-vent furnace
/// chest reactor, towering gold-rimmed blast collar, massive 3-lame tassets and heavy sabatons, a spiked iron
/// siege-crown helm, a sweeping gold-trimmed war-cape, a Twin-Barrel Magma Siege Artillery Battery, a blazing molten
/// siege maul, and a jagged Fortress Shield.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyIroncladMortar(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float waist = champion ? 1.24f : elite ? 1.20f : 1.16f;
        float chest = champion ? 1.42f : elite ? 1.36f : 1.26f;
        float spineLen = champion ? 1.22f : elite ? 1.16f : 1.10f;
        float arm = champion ? 1.36f : elite ? 1.28f : 1.20f;
        float armLen = champion ? 1.24f : elite ? 1.20f : 1.16f;
        float leg = champion ? 1.36f : elite ? 1.28f : 1.20f;
        float legLen = champion ? 1.24f : elite ? 1.18f : 1.12f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(waist, spineLen, "spine.001")
            .Bones(chest, spineLen, "spine.002", "spine.003")
            .Bones(champion ? 1.18f : elite ? 1.14f : 1.08f, champion ? 1.32f : elite ? 1.24f : 1.14f,
                "shoulder.L", "shoulder.R")
            .Bones(arm, armLen, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(leg, legLen, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.30f, 1.26f, "hand.L", "hand.R")
            .Bones(1.58f, 1.28f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#242024")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#484c56", 0.08f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#9298a8", 0.08f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#2c2e36", 0.08f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#e29834", 0.08f, 0.04f))
            .Style(MaterialSlot.Gold, TwoTone.Of("#f6ba48", 0.08f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0c10")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Energy, Capped("#ff9e32"))
            .Glow(Rgb.FromHex("#ff8822"))
            .Backdropped(Rgb.FromHex("#28140c"))
            .Scaled((champion ? 1.48f : elite ? 1.34f : 1.16f) * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        PoseIroncladMortar(u);
        AttachIroncladMortarArmor(u, elite, champion);
        AttachIroncladShoulderMortar(u, elite, champion);
        AttachIroncladSiegeMaul(u, elite, champion);
        AttachIroncladBlastShield(u, elite, champion);
        return u;
    }

    private static void PoseIroncladMortar(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        // Clear outward maul arm so shoulder -> upper arm -> vambrace -> gold cuff -> steel hand all read distinctly.
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.64f, -0.74f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.76f, 0.14f, 0.62f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.50f, -0.84f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.26f, -0.06f, 0.96f));
        Hands.Curl(u, "hand.L", 78f);
        Hands.Curl(u, "hand.R", 76f);
    }

    private static void AttachIroncladMortarArmor(UnitBuild u, bool elite, bool champion)
    {
        MaterialSlot trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim;
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = trim, Hem = MaterialSlot.Gunmetal,
                Flat = true, Dome = 0.72f, Drop = 0.94f,
                Flare = champion ? 0.18f : elite ? 0.15f : 0.12f,
                Ridge = elite, Brow = champion ? 0.028f : elite ? 0.022f : 0.016f,
                Tee = false, Visor = 0.034f, VisorSweep = 104f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            },
            Faces.CrucibleVisor(),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = trim,
                Width = champion ? 1.22f : elite ? 1.16f : 1.08f,
                BoldCollar = elite, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = elite,
            },
            new PlatePauldrons
            {
                Seat = Seat.On("shoulder.L"),
                Offset = champion ? new(0.048f, 0.028f, 0f) : elite ? new(0.034f, 0.018f, 0f) : new(0.018f, 0.008f, 0f),
                Plate = MaterialSlot.Armor, Trim = trim,
                Lames = 1,
                Size = champion ? 1.12f : elite ? 1.04f : 0.92f,
                Tip = 34f, Droop = 10f,
            },
            new Gauntlets
            {
                Sides = Sides.Both,
                Plate = MaterialSlot.Armor, Trim = trim,
                Size = champion ? 1.22f : elite ? 1.16f : 1.06f,
                Couter = champion ? MaterialSlot.Gold : elite ? MaterialSlot.Trim : null,
                Banded = elite, ClosedCuff = true, HandPlate = false,
            },
            new BoxTassets
            {
                Plate = MaterialSlot.Armor, Edge = trim,
                Lames = champion ? 3 : elite ? 2 : 1,
                Width = champion ? 1.06f : elite ? 1.00f : 0.94f,
                Offset = champion ? 0.012f : elite ? 0.008f : 0.004f,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = trim,
                Knee = champion ? MaterialSlot.Gold : MaterialSlot.Plate,
                Pointed = champion,
                Sabatons = champion ? 1.26f : elite ? 1.18f : 1.08f,
                Girth = champion ? 1.20f : elite ? 1.16f : 1.08f,
            });
        if (elite)
        {
            u.With(
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = trim },
                new HighCollar
                {
                    Plate = MaterialSlot.Armor, Trim = trim,
                    Height = champion ? 1.60f : 1.56f,
                    Flare = champion ? 1.10f : 1.06f,
                    Width = champion ? 1.16f : 1.10f,
                });
        }
        AttachMortarChestAndCrown(u, elite, champion);
    }

    private static Matrix4x4 CenteredMortarChestFrame(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward);
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.712f, 0.134f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static void AttachMortarChestAndCrown(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 chest = CenteredMortarChestFrame(u, 1.33f, champion ? 0.276f : elite ? 0.260f : 0.236f);
        float cw = champion ? 0.22f : elite ? 0.19f : 0.16f;
        float ch = champion ? 0.130f : elite ? 0.112f : 0.090f;
        u.Rigid("spine.003", Box(champion ? MaterialSlot.Gold : MaterialSlot.Trim, cw, ch, 0.052f, 0.008f), chest);
        u.Rigid("spine.003", Box(MaterialSlot.Lava, cw * 0.82f, ch * 0.68f, 0.060f, 0.006f), At(0f, 0f, 0.008f) * chest);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.028f, ch * 0.80f, 0.068f, 0.004f), At(0f, 0f, 0.012f) * chest);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Gunmetal, 0.022f, ch * 0.76f, 0.068f, 0.004f),
                At(cw * 0.24f, 0f, 0.012f), chest);
            Matrix4x4 sh = Symmetry.ChestFrame(u, 1.55f, 0.02f);
            float sx = champion ? 0.34f : 0.30f;
            Symmetry.Pair(u, "spine.003", Spike(champion ? MaterialSlot.Gold : MaterialSlot.Trim,
                champion ? 0.042f : 0.036f, champion ? 0.20f : 0.14f, 6).Moved(Rot(0f, 0f, -24f)),
                At(sx, 0.08f, 0f), sh);
            if (!champion)
            {
                u.With(new Cape
                {
                    Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                    Hem = 0.36f, HemHeight = 0.040f, Flare = 1.62f, BackOffset = 0.05f,
                });
            }
        }
        if (champion)
        {
            // Secondary lower molten furnace vent + crested horned Ironclad Siege War-Helm + sweeping cape.
            u.Rigid("spine.003", Box(MaterialSlot.Gold, 0.17f, 0.058f, 0.048f, 0.008f), At(0f, -0.125f, -0.006f) * chest);
            u.Rigid("spine.003", Box(MaterialSlot.Lava, 0.135f, 0.034f, 0.056f, 0.005f), At(0f, -0.125f, 0.004f) * chest);

            Matrix4x4 crown = ViewerFrame.On(u, "head", new Vector3(0f, 1.79f, 0f));
            u.With(new BladeCrest { Metal = MaterialSlot.Gold, Height = 0.22f });
            Vector3[] horn =
            [
                new(0.088f, 0.00f, 0f), new(0.18f, 0.04f, 0.02f),
                new(0.24f, 0.13f, 0.04f), new(0.20f, 0.24f, 0.02f),
            ];
            Symmetry.Pair(u, "head", Tube(MaterialSlot.Plate, horn, [0.036f, 0.030f, 0.020f, 0.008f], 8), Id, crown);
            Symmetry.Pair(u, "head", Cyl(MaterialSlot.Gold, 0.038f, 0.040f, 8).Moved(Rot(0f, 0f, -45f)),
                At(0.16f, 0.03f, 0.02f), crown);
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold,
                Hem = 0.16f, HemHeight = 0.055f, Flare = 2.05f, BackOffset = 0.05f,
            });
        }
    }

    private static void AttachIroncladShoulderMortar(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.42f, -0.18f);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.32f, 0.34f, 0.22f, 0.018f), At(0.03f, -0.02f, -0.04f) * back);
        u.Rigid("spine.003", Cyl(MaterialSlot.Armor, 0.105f, 0.20f, 10).Moved(Rot(0f, 0f, 90f)),
            At(-0.20f, -0.02f, -0.05f) * back);
        u.Rigid("spine.003", Box(MaterialSlot.Lava, 0.088f, 0.13f, 0.14f, 0.010f), At(-0.24f, 0.06f, -0.03f) * back);
        if (elite)
        {
            float exX = champion ? -0.32f : -0.27f;
            u.Rigid("spine.003", Cyl(MaterialSlot.Gunmetal, 0.068f, 0.36f, 10).Moved(Rot(14f, 0f, 22f)),
                At(exX, 0.28f, -0.04f) * back);
            u.Rigid("spine.003", Cyl(MaterialSlot.Lava, 0.062f, 0.040f, 10).Moved(Rot(14f, 0f, 22f)),
                At(exX - 0.06f, 0.44f, -0.01f) * back);
        }
        float[] offsets = champion ? [0.13f, 0.31f] : [0.17f];
        foreach (float ox in offsets)
        {
            AttachIroncladMortarTube(u, At(ox, 0.02f, -0.02f) * back, elite, champion);
        }
    }

    private static void AttachIroncladMortarTube(UnitBuild u, Matrix4x4 mount, bool elite, bool champion)
    {
        float len = champion ? 0.72f : elite ? 0.68f : 0.64f;
        float rad = champion ? 0.102f : elite ? 0.096f : 0.088f;
        Matrix4x4 aim = Rot(24f, 0f, -20f) * mount;
        u.Rigid("spine.003", Cyl(champion ? MaterialSlot.Gold : MaterialSlot.Trim, rad * 1.35f, 0.085f, 10), aim);
        u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal,
            [new(0f, 0f, 0f), new(0f, len * 0.72f, 0f), new(0f, len, 0f)],
            [rad, rad * 0.96f, rad * 1.34f], 12), aim);
        u.Rigid("spine.003", Cyl(MaterialSlot.Trim, rad * 1.18f, 0.055f, 12), At(0f, len * 0.34f, 0f) * aim);
        if (elite)
        {
            u.Rigid("spine.003", Cyl(MaterialSlot.Lava, rad * 1.14f, 0.044f, 12), At(0f, len * 0.48f, 0f) * aim);
            u.Rigid("spine.003", Cyl(MaterialSlot.Plate, rad * 1.30f, len * 0.24f, 12), At(0f, len * 0.66f, 0f) * aim);
        }
        if (champion)
        {
            u.Rigid("spine.003", Cyl(MaterialSlot.Gold, rad * 1.38f, 0.052f, 12), At(0f, len * 0.90f, 0f) * aim);
        }
        u.Rigid("spine.003", Cyl(MaterialSlot.Lava, rad * 1.26f, 0.052f, 12), At(0f, len + 0.02f, 0f) * aim);
    }

    private static void AttachIroncladSiegeMaul(UnitBuild u, bool elite, bool champion)
    {
        u.With(new FoundryMaul
        {
            Hand = "hand.L",
            Aim = new(0.48f, 0.86f, 0.16f),
            Strike = new(0.86f, -0.48f, 0f),
            Haft = champion ? 0.68f : elite ? 0.60f : 0.54f,
            Head = champion ? 0.39f : elite ? 0.34f : 0.27f,
            Metal = MaterialSlot.Gunmetal,
            Seams = MaterialSlot.Lava,
            Bands = champion ? MaterialSlot.Gold : MaterialSlot.Trim,
            Banded = elite,
            Molten = champion,
        });
    }

    private static void AttachIroncladBlastShield(UnitBuild u, bool elite, bool champion)
    {
        float h = champion ? 0.94f : elite ? 0.84f : 0.72f;
        float w = champion ? 0.48f : elite ? 0.43f : 0.38f;
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.UnitY),
            new Vector3(-0.38f, 0f, 1f));
        Matrix4x4 board = At(-0.02f, -0.04f, 0.10f) * grip;
        Vector2[] slab =
        [
            V(-w * 0.44f, -h * 0.48f), V(w * 0.44f, -h * 0.48f), V(w * 0.50f, -h * 0.08f),
            V(w * 0.46f, h * 0.44f), V(0f, h * 0.54f), V(-w * 0.46f, h * 0.44f), V(-w * 0.50f, -h * 0.08f),
        ];
        u.Rigid("hand.R", Slab(champion ? MaterialSlot.Gold : MaterialSlot.Trim, 0.060f, 0.012f, slab), board);
        u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.052f, 0.010f, [.. slab.Select(p => p * 0.85f)]), At(0f, 0f, 0.014f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Plate, w * 0.88f, 0.12f, 0.064f, 0.010f), At(0f, h * 0.26f, 0.012f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Lava, w * 0.68f, 0.070f, 0.070f, 0.008f), At(0f, 0.02f, 0.016f) * board);
        if (elite)
        {
            u.Rigid("hand.R", Box(MaterialSlot.Plate, w * 0.88f, 0.12f, 0.064f, 0.010f), At(0f, -h * 0.28f, 0.012f) * board);
            u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.060f, 0.18f, 6), At(0f, h * 0.54f, 0f) * board);
        }
        if (champion)
        {
            u.Rigid("hand.R", Box(MaterialSlot.Lava, 0.066f, h * 0.58f, 0.070f, 0.008f), At(0f, 0.02f, 0.016f) * board);
            foreach (float sx in new[] { -1f, 1f })
            {
                u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.054f, 0.18f, 6),
                    Rot(0f, 0f, sx * -30f) * At(sx * w * 0.44f, h * 0.44f, 0f) * board);
                u.Rigid("hand.R", Ball(MaterialSlot.Gold, 0.044f, 8), At(sx * w * 0.34f, h * 0.26f, 0.036f) * board);
                u.Rigid("hand.R", Ball(MaterialSlot.Gold, 0.044f, 8), At(sx * w * 0.34f, -h * 0.28f, 0.036f) * board);
            }
        }
    }
}
