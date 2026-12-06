using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Starfire Behemoth (<c>forge_starfire_behemoth</c>): a Forge Heroic Mythic-Contender colossal star-iron juggernaut
/// with a broadened furnace torso, a blazing four-point star furnace chest core, escalating furnace exhaust stacks
/// behind the shoulders, massive anvil pauldrons, and a gigantic starfire war-maul in the right fist. Standard wields
/// a hefty starfire war-hammer with twin stacks; Elite widens the colossus with molten reactor ribs, doubled spiked
/// anvil pauldrons, box tassets, taller flaming twin stacks, and a huge twin-core magma maul; Champion crowns the helm
/// with a blazing horned Starfire Titan crown, erupts into quad roaring starfire plasma chimneys, drapes a crimson war
/// cape, and swings a gigantic rocket-boosted Starfire Colossus-Breaker Greathammer.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ForgeStarfireBehemoth(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = BehemothPalette(new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, "hips", "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(king ? 1.26f : elite ? 1.22f : 1.16f, king ? 1.14f : elite ? 1.10f : 1.06f, "spine.001")
            .Bones(king ? 1.42f : elite ? 1.34f : 1.24f, king ? 1.14f : elite ? 1.10f : 1.06f, "spine.002", "spine.003")
            .Bones(king ? 1.16f : elite ? 1.12f : 1.08f, king ? 1.30f : elite ? 1.22f : 1.14f, "shoulder.L", "shoulder.R")
            .Bones(king ? 1.34f : elite ? 1.26f : 1.18f, king ? 1.22f : elite ? 1.18f : 1.14f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.34f : elite ? 1.26f : 1.18f, king ? 1.18f : elite ? 1.14f : 1.08f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.20f, "hand.L", "hand.R")
            .Bones(1.42f, 1.18f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.29f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        BehemothPose(u);
        BehemothHeadAndArmor(u, elite, king);
        BehemothStacksAndWeapon(u, tier, elite, king);
        return u;
    }

    private static UnitBuild BehemothPalette(UnitBuild u) => u
        .Style(MaterialSlot.Plate, Dulled("#464854", 0.14f))
        .Style(MaterialSlot.Armor, Dulled("#9e623a", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#f4ba42", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#ecb23c", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#742018")))
        .Style(MaterialSlot.Gunmetal, Dulled("#2a2830", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0a0e")))
        .Style(MaterialSlot.Energy, Capped("#ff7c1c"))
        .Style(MaterialSlot.Lava, Ember("#ffd852"))
        .Glow(Rgb.FromHex("#ff7c1c"))
        .Backdropped(Rgb.FromHex("#2a120a"));

    private static void BehemothPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.68f, -0.72f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.70f, -0.10f, 0.70f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.62f, -0.76f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.46f, -0.80f, 0.38f));
        Hands.Curl(u, "hand.L", 72f);
    }

    private static void BehemothHeadAndArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Plate, Trim = MaterialSlot.Gold, Hem = MaterialSlot.Armor,
                Flat = true, Dome = king ? 0.54f : 1f, Tee = false, Ridge = !king,
                Slit = MaterialSlot.Abyss, Visor = 0.030f, VisorSweep = 96f, Recess = MaterialSlot.Abyss,
            },
            Faces.ExpVisorBar(new Vector3(0f, 1.712f, 0.134f), "#ff8a24", "#fff4b0"),
            new Breastplate
            {
                Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold, Keel = null,
                Width = king ? 1.22f : elite ? 1.16f : 1.08f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Armor : null, PlackartTrim = elite,
            },
            new RadialStarGrille
            {
                Centre = new Vector3(0f, 1.34f, king ? 0.248f : elite ? 0.232f : 0.214f),
                Radius = king ? 0.165f : elite ? 0.150f : 0.135f,
                Core = MaterialSlot.Lava, Halo = MaterialSlot.Energy,
                Grille = MaterialSlot.Plate, Bezel = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Doubled = elite,
            },
            new AnvilPauldrons
            {
                Plate = MaterialSlot.Plate, Horns = MaterialSlot.Gold,
                Size = king ? 1.16f : elite ? 1.06f : 0.94f, Double = elite,
                Offset = king ? new Vector3(0.068f, 0.024f, -0.01f) : elite ? new Vector3(0.054f, 0.018f, -0.01f) : new Vector3(0.038f, 0.012f, -0.01f),
            },
            new Gauntlets
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Size = king ? 1.24f : elite ? 1.18f : 1.12f,
                Banded = elite, Couter = elite ? MaterialSlot.Gold : null,
                ClosedCuff = false, HandPlate = false,
            },
            new Greaves
            {
                Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                Pointed = elite,
                Girth = king ? 1.18f : elite ? 1.14f : 1.08f,
                Sabatons = king ? 1.28f : elite ? 1.20f : 1.10f,
            });
        BehemothPowerFists(u, elite, king);
        BehemothUpgrades(u, elite, king);
    }

    private static void BehemothPowerFists(UnitBuild u, bool elite, bool king)
    {
        // Clean iron-and-gold armored titan power-fists scaled proportionally to his muscular arms.
        float fs = king ? 1.12f : elite ? 1.04f : 0.96f;
        Matrix4x4 fist = Matrix4x4.CreateScale(fs) * At(0.815f, 1.438f, -0.066f);
        u.Pair("hand.L", Box(MaterialSlot.Armor, 0.125f, 0.095f, 0.110f, 0.022f), fist);
        u.Pair("hand.L", Box(MaterialSlot.Plate, 0.110f, 0.040f, 0.116f, 0.010f), At(0.010f, 0.038f, 0f) * fist);
        u.Pair("hand.L", Box(MaterialSlot.Gold, 0.042f, 0.088f, 0.122f, 0.010f), At(0.048f, 0.004f, 0f) * fist);
        if (elite)
        {
            u.Pair("hand.L", Box(MaterialSlot.Lava, 0.044f, 0.028f, 0.080f, 0.006f), At(0.012f, 0.054f, 0f) * fist);
            u.Pair("hand.L", Spike(MaterialSlot.Gold, 0.022f, 0.058f, 4).Moved(Rot(0, 0, -90f)),
                At(0.066f, 0.020f, 0.028f) * fist);
            u.Pair("hand.L", Spike(MaterialSlot.Gold, 0.022f, 0.058f, 4).Moved(Rot(0, 0, -90f)),
                At(0.066f, 0.020f, -0.028f) * fist);
        }
    }

    private static void BehemothUpgrades(UnitBuild u, bool elite, bool king)
    {
        if (elite)
        {
            // Molten vents seated directly on the outer anvil pauldrons + heavy collar, rerebraces & tassets.
            Vector3 pJoint = new Vector3(0.245f, 1.515f, -0.055f)
                + (king ? new Vector3(0.068f, 0.024f, -0.01f) : new Vector3(0.054f, 0.018f, -0.01f));
            float pSize = king ? 1.16f : 1.06f;
            Matrix4x4 pSeat = Rot(0, 0, -20f) * At(pJoint) * Matrix4x4.CreateScale(pSize, pJoint);
            u.Pair("shoulder.L", Box(MaterialSlot.Lava, 0.145f, 0.038f, 0.195f, 0.008f), At(0.02f, 0.132f, 0f) * pSeat);
            u.With(
                new HighCollar
                {
                    Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold,
                    Height = king ? 1.58f : 1.55f, Flare = king ? 1.14f : 1.08f, Sweep = 142f,
                },
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
                new BoxTassets
                {
                    Plate = MaterialSlot.Plate, Edge = MaterialSlot.Gold,
                    Lames = king ? 2 : 1,
                    Width = king ? 1.04f : 0.98f,
                    Offset = 0.014f,
                });
        }
        if (king)
        {
            // Blazing horned Starfire Titan crown, flush pauldron war-spikes, war-tabard, and crimson war-cape.
            Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.76f, 0f));
            Vector3[] horn = new Curve(new(0.10f, 0.02f, 0f), new(0.24f, 0.09f, 0.01f),
                new(0.32f, 0.25f, 0.02f), new(0.24f, 0.36f, 0.02f)).Path(5);
            Symmetry.Pair(u, "head", Tube(MaterialSlot.Gold, horn, [0.042f, 0.038f, 0.030f, 0.020f, 0.010f], 8), Id, head);
            Vector3 pJoint = new Vector3(0.245f, 1.515f, -0.055f) + new Vector3(0.068f, 0.024f, -0.01f);
            Matrix4x4 pSeat = Rot(0, 0, -20f) * At(pJoint) * Matrix4x4.CreateScale(1.16f, pJoint);
            u.Pair("shoulder.L", Spike(MaterialSlot.Gold, 0.040f, 0.15f, 5).Moved(Rot(0, 0, -24f)), At(0.06f, 0.195f, 0f) * pSeat);
            u.Pair("shoulder.L", Spike(MaterialSlot.Armor, 0.034f, 0.12f, 5).Moved(Rot(0, 0, -52f)), At(0.14f, 0.145f, 0f) * pSeat);
            u.With(
                new Tabard
                {
                    Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold,
                    Top = 1.06f, Hem = 0.56f, Sweep = 48f, Belt = null, Star = true,
                },
                new StarCrown
                {
                    Seat = Seat.On("head").Resized(new(0, 1.76f, 0), 1.50f, new(0, 0.024f, 0)),
                    Tall = 0.155f, Gold = MaterialSlot.Trim,
                },
                new Cape
                {
                    Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                    Hem = 0.18f, Flare = 1.72f, BackOffset = 0.055f,
                });
        }
    }

    private static void BehemothStacksAndWeapon(UnitBuild u, Tier tier, bool elite, bool king)
    {
        // Escalating furnace exhaust chimneys: sturdy twin -> roaring twin -> quad angled blazing starfire chimneys.
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.52f, -0.22f, "spine.003");
        float h = king ? 0.44f : elite ? 0.40f : 0.32f;
        float r = king ? 0.056f : elite ? 0.052f : 0.046f;
        BehemothPipe(u, back, new(0.23f, 0.34f, h), r, elite ? (king ? 0.21f : 0.18f) : 0f);
        if (king) BehemothPipe(u, back, new(0.35f, 0.56f, 0.38f), 0.048f, 0.19f);

        if (tier != Tier.Champion)
        {
            u.With(new FoundryMaul
            {
                Hand = "hand.R", Aim = new Vector3(-0.30f, 0.94f, 0.16f), Strike = new Vector3(-1f, 0f, 0.16f),
                Haft = elite ? 0.74f : 0.68f, Head = elite ? 0.46f : 0.38f,
                Metal = MaterialSlot.Plate, Seams = MaterialSlot.Lava, Bands = MaterialSlot.Gold,
                Banded = elite, Molten = elite,
            });
            return;
        }
        BehemothColossusBreaker(u);
    }

    private static void BehemothPipe(UnitBuild u, Matrix4x4 back, Vector3 span, float r, float flameH)
    {
        float x0 = span.X, x1 = span.Y, h = span.Z;
        Vector3[] pipe = [new(x0, -0.08f, 0f), new((x0 + x1) * 0.5f, h * 0.52f, 0f), new(x1, h, 0f)];
        Symmetry.Pair(u, "spine.003", [
            Tube(MaterialSlot.Gunmetal, pipe, [r * 1.18f, r, r * 0.94f], 10),
            Cyl(MaterialSlot.Gold, r * 1.26f, 0.048f, 10).Moved(At(x1, h - 0.03f, 0f)),
            Cyl(MaterialSlot.Lava, r * 0.85f, 0.026f, 10).Moved(At(x1, h + 0.01f, 0f)),
        ], Id, back);
        if (flameH <= 0f) return;
        Vector3 dir = Vector3.Normalize(new Vector3(x1 - x0, h, 0f));
        Symmetry.Pair(u, "spine.003", [
            Flame(MaterialSlot.Energy, new(x1, h + 0.01f, 0f), dir, Vector3.UnitZ, flameH, r * 1.32f),
            Flame(MaterialSlot.Lava, new(x1, h + 0.02f, 0.01f), dir, Vector3.UnitZ, flameH * 0.65f, r * 0.75f),
        ], Id, back);
    }

    private static void BehemothColossusBreaker(UnitBuild u)
    {
        // T3: GIGANTIC Blazing Starfire Colossus-Breaker Greathammer with molten-white star-core chamber,
        // heavy steel anvil jaws, and plasma rocket thruster vents on the back of the head (compact haft so the
        // colossal behemoth body dominates the frame).
        const float Haft = 0.62f;
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", new(-0.36f, 0.91f, 0.16f)),
            ScreenPlane.Toward(u));
        Vector3[] shaft = [new(0, -0.30f, 0), new(0, -0.08f, 0), new(0, -0.055f, 0), new(0, 0.055f, 0), new(0, 0.09f, 0), new(0, Haft, 0)];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, shaft, [0.030f, 0.030f, 0.016f, 0.016f, 0.030f, 0.034f], 8), fist);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.042f, 0.14f, 6).Moved(Rot(0, 0, 180)), At(0f, -0.30f, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.050f, 0.052f, 10), At(0f, 0.13f, 0f) * fist);
        Matrix4x4 head = At(0f, Haft, 0f) * fist;
        // Main massive blackened steel anvil block + blazing star-core chamber.
        u.Rigid("hand.R", Box(MaterialSlot.Plate, 0.62f, 0.38f, 0.32f, 0.028f), head);
        u.Rigid("hand.R", Box(MaterialSlot.Energy, 0.36f, 0.24f, 0.345f, 0.014f), head);
        u.Rigid("hand.R", Stars.FourPoint(MaterialSlot.Lava, 0.155f, 0.36f, 0.36f), head);
        // Heavy gilded collar straps and jagged striking ram face on -X (enemy-facing).
        u.Rigid("hand.R", Box(MaterialSlot.Gold, 0.075f, 0.43f, 0.36f, 0.016f), At(-0.24f, 0f, 0f) * head);
        u.Rigid("hand.R", Box(MaterialSlot.Gold, 0.075f, 0.41f, 0.35f, 0.016f), At(0.24f, 0f, 0f) * head);
        u.Rigid("hand.R", Spike(MaterialSlot.Armor, 0.075f, 0.16f, 6).Moved(Rot(0, 0, 90)), At(-0.31f, 0f, 0f) * head);
        // Blazing rocket-thruster nozzles & plasma flames on the rear (+X) face of the hammer head!
        foreach (float y in new[] { -0.09f, 0.09f })
        {
            u.Rigid("hand.R", Cyl(MaterialSlot.Gunmetal, 0.062f, 0.10f, 10).Moved(Rot(0, 0, -90)), At(0.32f, y, 0f) * head);
            u.Rigid("hand.R", Flame(MaterialSlot.Lava, new(0.37f, y, 0f), Vector3.UnitX, Vector3.UnitZ, 0.22f, 0.065f), head);
        }
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.062f, 0.24f, 6), At(0f, 0.19f, 0f) * head);
    }
}
