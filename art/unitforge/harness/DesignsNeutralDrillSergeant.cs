using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Drill Sergeant (<c>neutral_drill_sergeant</c>, Neutral Rare Bulwark/Officer): a commanding veteran mercenary
/// officer standing square in slate tunic and steel breastplate with brass officer trim and a gold chest chevron,
/// wearing a visored steel officer war-helm with glowing amber optics, raising a crisp bright steel cavalry saber in
/// the right hand while aiming a braced brass-trimmed officer pistol in the left hand, with a back-mounted command
/// pennant rising behind the shoulder. Elite promotes to a Battle Captain with broader plackart plate, double gold
/// chevrons, bigger brass-trimmed 2-lame pauldrons, armored rerebraces and gauntlets, a crimson-plumed brass-crested
/// officer helm, a crimson officer's tabard flanked by tassets, armored greaves, a noticeably longer broader
/// brass-hilted War-Saber with gilded fuller, a heavy captain's revolver-carbine, and a wider crimson-and-gold
/// command banner; Champion ascends to a towering Grand Marshal in wide gilded heroic plate, grand gilded
/// pauldrons, a high armored collar, a towering plumed Marshal War-Helm with sweeping crimson plume, a dramatic
/// crimson-and-gold commander's cape, ornate 3-lame box tassets and pointed gold-trimmed greaves, a monumental
/// blazing gilded Marshal's Great-Saber with ornate winged basket-guard, an oversized gilded hand-cannon, and a royal
/// crimson-and-gold battle standard.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NeutralDrillSergeant(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float waist = champion ? 1.22f : elite ? 1.18f : 1.12f;
        float chest = champion ? 1.38f : elite ? 1.30f : 1.20f;
        float spineLen = champion ? 1.26f : elite ? 1.19f : 1.09f;
        float arm = champion ? 1.30f : elite ? 1.24f : 1.16f;
        float leg = champion ? 1.32f : elite ? 1.24f : 1.16f;
        float legLen = champion ? 1.32f : elite ? 1.24f : 1.14f;
        float hand = champion ? 1.18f : elite ? 1.14f : 1.08f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(waist, spineLen, "spine.001")
            .Bones(chest, spineLen, "spine.002", "spine.003")
            .Bones(champion ? 1.14f : elite ? 1.10f : 1.06f, champion ? 1.28f : elite ? 1.22f : 1.14f,
                "shoulder.L", "shoulder.R")
            .Bones(arm, champion ? 1.22f : elite ? 1.18f : 1.14f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(leg, legLen, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(hand, hand, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2c384a")))
            // MaterialSlot.Lava carries deep imperial crimson cloth for officer plume, sash/tabard, banner & cape.
            .Style(MaterialSlot.Lava, SurfaceStyle.Matte(Rgb.FromHex("#9c1e2a")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#647284", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#a8b4c4")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#e4eaf2")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#d8a446")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Satin(Rgb.FromHex("#f4c85a")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#363c46")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#4e382a")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e1218")))
            .Style(MaterialSlot.Energy, Capped("#ffb83a"))
            .Glow(Rgb.FromHex("#ffb43a"))
            .Backdropped(Rgb.FromHex("#181e26"))
            .Scaled((champion ? 1.44f : elite ? 1.36f : 1.22f) * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        DrillSergeantPose(u, elite, champion);
        AttachDrillSergeantKit(u, elite, champion);
        return u;
    }

    private static void DrillSergeantPose(UnitBuild u, bool elite, bool champion)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        float outR = champion ? 0.60f : elite ? 0.58f : 0.56f;
        float outL = champion ? 0.62f : elite ? 0.60f : 0.58f;
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-outR, -0.76f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.68f, -0.06f, 0.72f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(outL, -0.76f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.62f, 0.06f, 0.78f));
    }

    private static void AttachDrillSergeantKit(UnitBuild u, bool elite, bool champion)
    {
        AttachOfficerHelmAndArmor(u, elite, champion);
        AttachOfficerSaberAndBanner(u, elite, champion);
        AttachOfficerSidearm(u, elite, champion);
        if (elite)
        {
            u.With(
                new PlatePauldrons
                {
                    Seat = Seat.On("shoulder.L"),
                    Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor,
                    Trim = MaterialSlot.Gold,
                    Lames = champion ? 3 : 2,
                    Size = champion ? 1.18f : 1.06f,
                    Tip = 28f,
                    Droop = champion ? 30f : 26f,
                    Offset = champion ? new(0.044f, -0.012f, 0f) : new(0.032f, -0.010f, 0f),
                },
                new Rerebraces { Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor, Trim = MaterialSlot.Gold },
                new Gauntlets
                {
                    Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor,
                    Trim = MaterialSlot.Gold,
                    Size = champion ? 1.20f : 1.12f,
                    Couter = champion ? MaterialSlot.Gold : null,
                    Banded = champion, ClosedCuff = true,
                },
                new Greaves
                {
                    Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor,
                    Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                    Pointed = champion,
                    Sabatons = champion ? 1.30f : 1.20f,
                    Girth = champion ? 1.18f : 1.14f,
                });
            if (champion)
            {
                u.With(
                    new BoxTassets
                    {
                        Plate = MaterialSlot.Plate, Edge = MaterialSlot.Gold, Belt = MaterialSlot.Gunmetal,
                        Lames = 3, Width = 1.04f, Offset = 0.016f,
                    },
                    new Tabard
                    {
                        Top = 1.00f, Hem = 0.28f, Sweep = 52f, Depth = 0.94f,
                        Cloth = MaterialSlot.Lava, Trim = MaterialSlot.Gold, Belt = null,
                    },
                    new HighCollar
                    {
                        Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold,
                        Height = 1.58f, Flare = 1.18f, Width = 1.14f,
                    },
                    new Cape
                    {
                        Cloth = MaterialSlot.Lava, Trim = MaterialSlot.Gold,
                        Hem = 0.14f, HemHeight = 0.056f, Flare = 1.90f, BackOffset = 0.04f,
                    });
            }
            else
            {
                u.With(
                    new Tassets
                    {
                        Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                        Tabard = MaterialSlot.Lava, Size = 1.02f,
                    },
                    new Cape
                    {
                        Cloth = MaterialSlot.Lava, Trim = MaterialSlot.Gold,
                        Hem = 0.34f, HemHeight = 0.038f, Flare = 1.58f, BackOffset = 0.04f,
                    });
            }
        }
        else
        {
            u.With(
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = 0.94f },
                new LimbPlate
                {
                    Span = new(0.45f, 1.02f), Radii = new(0.076f, 0.068f),
                    Plate = MaterialSlot.Hide, Rim = MaterialSlot.Trim,
                });
        }
    }

    private static void AttachOfficerHelmAndArmor(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = champion ? MaterialSlot.Plate : MaterialSlot.Armor,
                Trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim,
                Hem = MaterialSlot.Gunmetal,
                Dome = champion ? 0.92f : 0.88f, Drop = 0.90f, Flare = champion ? 0.16f : 0.09f, Ridge = true,
                Brow = champion ? 0.032f : elite ? 0.024f : 0.016f,
                Tee = false, Nasal = elite ? MaterialSlot.Gold : null,
                Visor = 0.032f, VisorSweep = 108f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            },
            Faces.MercenaryVisor(1.714f, "#ffb43a", "#fff2cc"),
            new Breastplate
            {
                Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor,
                Trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim,
                Width = champion ? 1.20f : elite ? 1.15f : 1.06f,
                BoldCollar = elite, Keel = null,
                Plackart = elite ? (champion ? MaterialSlot.Armor : MaterialSlot.Plate) : null,
                PlackartTrim = elite,
            });
        AttachOfficerInsigniaAndCrest(u, elite, champion);
    }

    private static Matrix4x4 CenteredOfficerChestFrame(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward);
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.50f, 0f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static void AttachOfficerInsigniaAndCrest(UnitBuild u, bool elite, bool champion)
    {
        // Clean, high-contrast symmetric chest emblem dead-center directly beneath the helmet visor,
        // framed cleanly between the collar trim above and the plackart trim below across all three tiers.
        Matrix4x4 chest = CenteredOfficerChestFrame(u, champion ? 1.345f : elite ? 1.345f : 1.335f,
            champion ? 0.264f : elite ? 0.250f : 0.234f);
        if (!elite)
        {
            Vector2[] shield =
            [
                V(0f, 0.068f), V(0.076f, 0.024f), V(0.060f, -0.048f),
                V(0f, -0.072f), V(-0.060f, -0.048f), V(-0.076f, 0.024f),
            ];
            Vector2[] chevron =
            [
                V(0f, -0.042f), V(0.062f, 0.010f), V(0.052f, 0.038f),
                V(0f, -0.008f), V(-0.052f, 0.038f), V(-0.062f, 0.010f),
            ];
            u.Rigid("spine.003", Slab(MaterialSlot.Abyss, 0.026f, 0.004f, shield), chest);
            u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.032f, 0.004f, chevron), At(0f, 0f, 0.006f) * chest);
        }
        else if (!champion)
        {
            u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.032f, 0.005f,
                V(0f, 0.088f), V(0.094f, 0f), V(0f, -0.084f), V(-0.094f, 0f)), chest);
            u.Rigid("spine.003", Slab(MaterialSlot.Abyss, 0.038f, 0.004f,
                V(0f, 0.058f), V(0.062f, 0f), V(0f, -0.056f), V(-0.062f, 0f)), At(0f, 0f, 0.005f) * chest);
            u.Rigid("spine.003", Ball(MaterialSlot.Energy, 0.036f, 10), At(0f, 0f, 0.018f) * chest);
        }
        else
        {
            u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.034f, 0.005f, Polygons.Regular(8, 0.100f)), chest);
            u.Rigid("spine.003", Slab(MaterialSlot.Abyss, 0.040f, 0.004f, Polygons.Regular(8, 0.070f)), At(0f, 0f, 0.005f) * chest);
            u.Rigid("spine.003", Stars.FourPoint(MaterialSlot.Gold, 0.074f, 0.036f, 0.34f), At(0f, 0f, 0.014f) * chest);
            u.Rigid("spine.003", Ball(MaterialSlot.Energy, 0.038f, 12), At(0f, 0f, 0.024f) * chest);
        }
        if (elite)
        {
            u.With(new BladeCrest
            {
                Crown = new(0f, 1.845f, 0.003f),
                Metal = MaterialSlot.Gold,
                Height = champion ? 0.24f : 0.16f,
            });
            // Sweeping crimson horsehair officer plume rising dramatically from the helm crest!
            Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.86f, -0.02f));
            float ps = champion ? 1.12f : 1.00f;
            Vector3[] plume =
            [
                new(0f, 0.02f, 0f), new(0f, 0.16f * ps, -0.04f),
                new(0f, 0.25f * ps, -0.12f), new(0f, 0.14f * ps, -0.22f),
            ];
            u.Rigid("head", Tube(MaterialSlot.Lava, plume,
                [0.038f * ps, 0.058f * ps, 0.050f * ps, 0.024f * ps], 8), head);
        }
    }

    private static void AttachOfficerSaberAndBanner(UnitBuild u, bool elite, bool champion)
    {
        // Dramatic saber size & grandeur escalation across T1 -> T2 -> T3, angled cleanly outward so all tiers fill the frame!
        Vector3 saberAim = champion ? new(-0.38f, 0.91f, 0.16f) : elite ? new(-0.40f, 0.90f, 0.18f) : new(-0.38f, 0.91f, 0.18f);
        Vector3 poleMount = new(champion ? 0.36f : elite ? 0.26f : 0.22f, champion ? 1.24f : 1.40f, champion ? -0.24f : -0.18f);
        Vector3 poleLean = new(champion ? 0.08f : 0.10f, 1f, 0f);
        float poleLen = champion ? 0.88f : elite ? 0.74f : 0.64f;
        u.With(
            new CrescentSabre
            {
                Hand = "hand.R", Aim = saberAim, EdgeOut = true,
                Length = champion ? 0.88f : elite ? 0.80f : 0.68f,
                Bend = champion ? 0.21f : elite ? 0.17f : 0.12f,
                Width = champion ? 0.160f : elite ? 0.098f : 0.056f,
                Blade = MaterialSlot.Bone, Grip = MaterialSlot.Hide, Fittings = MaterialSlot.Gold,
                Edge = champion ? MaterialSlot.Energy : null,
                Fuller = elite ? MaterialSlot.Gold : null,
            },
            new BackPole
            {
                Mount = poleMount, Lean = poleLean,
                Length = poleLen,
                Pole = MaterialSlot.Gunmetal, Fittings = MaterialSlot.Gold,
                Banner = new PoleBanner
                {
                    Width = champion ? 0.32f : elite ? 0.30f : 0.22f,
                    Height = champion ? 0.44f : elite ? 0.40f : 0.32f,
                    Cloth = elite ? MaterialSlot.Lava : MaterialSlot.Cloth,
                    Bar = MaterialSlot.Gold,
                    Charge = champion ? MaterialSlot.Energy : MaterialSlot.Gold,
                },
            });

        // Reinforced banner-mast sleeve so the standard pole reads solidly at all zoom levels (zero thin bridge).
        Matrix4x4 poleFrame = LimbFrame.Square(u, "spine.003", poleMount, Vector3.UnitZ, poleLean);
        u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal, [new(0f, -0.04f, 0f), new(0f, poleLen - 0.02f, 0f)],
            champion ? 0.030f : 0.032f, 8), poleFrame);
        if (champion)
        {
            // Short concealed back bracket tucked behind the left pauldron & cape, anchoring the pole cleanly outside the wing.
            u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal,
                [new(0.16f, 1.24f, -0.20f), poleMount], 0.028f, 8), Id);
            // Golden imperial finial spearhead crowning the Grand Marshal's War-Banner!
            u.Rigid("spine.003", Spike(MaterialSlot.Gold, 0.046f, 0.13f, 6), At(0f, poleLen, 0f) * poleFrame);
        }

        // Ornate gilded winged basket-guard & Marshal hilt upgrades across tiers!
        Matrix4x4 fist = Hands.Grip(u, "hand.R", saberAim);
        float gw = champion ? 0.28f : elite ? 0.17f : 0.10f;
        Vector2[] wingGuard =
        [
            V(-gw, 0.15f), V(-gw * 0.45f, 0.08f), V(gw * 0.45f, 0.08f), V(gw, 0.17f),
            V(gw * 0.85f, 0.05f), V(0f, 0.04f), V(-gw * 0.85f, 0.05f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, champion ? 0.048f : 0.036f, 0.006f, wingGuard), fist);
        if (elite)
        {
            Vector3[] knuckleBow = [new(-gw * 0.74f, 0.08f, 0f), new(-gw * 0.64f, -0.02f, 0f), new(0f, -0.13f, 0f)];
            u.Rigid("hand.R", Tube(MaterialSlot.Gold, knuckleBow, champion ? 0.020f : 0.016f, 6), fist);
        }
        if (champion)
        {
            u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.056f, 10), At(0f, 0.12f, 0.026f) * fist);
            u.Rigid("hand.R", Ball(MaterialSlot.Gold, 0.052f, 8), At(0f, -0.14f, 0f) * fist);
        }
    }

    private static void AttachOfficerSidearm(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.L",
            Hands.Grip(u, "hand.L", new Vector3(0.18f, 0.96f, 0.14f)), ScreenPlane.Across(u));
        float barrelLen = champion ? 0.46f : elite ? 0.34f : 0.26f;
        float h = champion ? 0.150f : elite ? 0.114f : 0.088f;
        float w = champion ? 0.104f : elite ? 0.078f : 0.062f;
        u.Rigid("hand.L", Tube(MaterialSlot.Hide, [new(0f, -0.10f, 0f), new(0f, 0.08f, 0f)], 0.019f, 7), grip);
        u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, w, h, barrelLen, 0.012f),
            At(0f, 0.10f, (barrelLen * 0.46f) - 0.02f) * grip);
        u.Rigid("hand.L", Box(MaterialSlot.Gold, w + 0.012f, h * 0.42f, barrelLen * 0.84f, 0.008f),
            At(0f, 0.15f, (barrelLen * 0.42f) - 0.02f) * grip);
        if (elite)
        {
            u.Rigid("hand.L", Box(MaterialSlot.Plate, w + 0.016f, h * 0.48f, barrelLen * 0.62f, 0.008f),
                At(0f, 0.068f, (barrelLen * 0.52f) - 0.02f) * grip);
            u.Rigid("hand.L", Cyl(MaterialSlot.Gold, 0.048f, 0.055f, 8).Moved(Rot(90f)),
                At(0f, 0.10f, barrelLen - 0.01f) * grip);
        }
        if (champion)
        {
            // Twin-barrel gilded Marshal's Hand-Cannon: stacked heavy barrels + blazing flared muzzle + energy rail!
            u.Rigid("hand.L", Cyl(MaterialSlot.Gunmetal, 0.048f, barrelLen * 0.92f, 10).Moved(Rot(90f)),
                At(0f, 0.145f, (barrelLen * 0.48f) - 0.02f) * grip);
            u.Rigid("hand.L", Cyl(MaterialSlot.Gunmetal, 0.048f, barrelLen * 0.92f, 10).Moved(Rot(90f)),
                At(0f, 0.058f, (barrelLen * 0.48f) - 0.02f) * grip);
            u.Rigid("hand.L", Cyl(MaterialSlot.Gold, 0.062f, 0.065f, 10).Moved(Rot(90f)),
                At(0f, 0.145f, barrelLen - 0.02f) * grip);
            u.Rigid("hand.L", Cyl(MaterialSlot.Gold, 0.062f, 0.065f, 10).Moved(Rot(90f)),
                At(0f, 0.058f, barrelLen - 0.02f) * grip);
            u.Rigid("hand.L", Cyl(MaterialSlot.Energy, 0.044f, 0.070f, 8).Moved(Rot(90f)),
                At(0f, 0.145f, barrelLen + 0.01f) * grip);
            u.Rigid("hand.L", Cyl(MaterialSlot.Energy, 0.044f, 0.070f, 8).Moved(Rot(90f)),
                At(0f, 0.058f, barrelLen + 0.01f) * grip);
            u.Rigid("hand.L", Box(MaterialSlot.Energy, 0.042f, 0.034f, barrelLen * 0.56f, 0.006f),
                At(0f, 0.205f, (barrelLen * 0.48f) - 0.02f) * grip);
        }
    }
}
