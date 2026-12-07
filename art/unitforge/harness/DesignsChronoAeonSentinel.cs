using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Aeon Sentinel (<c>chrono_aeon_sentinel</c>): a Chrono Heroic Mythic-Contender regally armored Aeon titan with
/// twin orbiting brass clockwork rings anchored behind the shoulders, a luminous cyan chronometric hourglass chest
/// core, a champagne-and-gold clockwork helm, and an escalating chronal polearm in the right fist. Standard wields a
/// sleek double-ended chrono-spear; Elite upgrades with gilded astrolabe shoulder-wings, heavy box tassets and
/// rerebraces, larger gear-spired dorsal rings, a grander chest core, and a bladed chrono-halberd; Champion crowns
/// the helm with a grand multi-ringed Celestial Chronometer Halo and spires, drapes a flowing astral-teal and gold
/// split cloak, adds winged gilded pauldrons, and raises a towering Chronal Great-Halberd with a massive glowing cyan
/// crescent energy blade and golden clockwork astrolabe head.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ChronoAeonSentinel(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = AeonPalette(new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "hips", "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(king ? 1.26f : elite ? 1.22f : 1.16f, king ? 1.14f : elite ? 1.10f : 1.06f, "spine.001")
            .Bones(king ? 1.36f : elite ? 1.30f : 1.22f, king ? 1.14f : elite ? 1.10f : 1.06f, "spine.002", "spine.003")
            .Bones(king ? 1.14f : elite ? 1.10f : 1.06f, king ? 1.28f : elite ? 1.22f : 1.14f, "shoulder.L", "shoulder.R")
            .Bones(king ? 1.28f : elite ? 1.22f : 1.16f, king ? 1.22f : elite ? 1.18f : 1.14f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.32f : elite ? 1.24f : 1.16f, king ? 1.18f : elite ? 1.14f : 1.10f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.08f, 1.08f, "hand.L", "hand.R")
            .Bones(1.24f, 1.08f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.24f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        AeonPose(u);
        AeonArmorAndCore(u, elite, king);
        AeonRingsAndWeapon(u, tier, elite, king);
        return u;
    }

    private static UnitBuild AeonPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#266b76", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#e2d4aa", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#ebb946", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#f2ca62", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#143540")))
        .Style(MaterialSlot.Gunmetal, Dulled("#34444e", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a1216")))
        .Style(MaterialSlot.Energy, Capped("#52faff"))
        .Style(MaterialSlot.Lava, Ember("#d8ffff"))
        .Glow(Rgb.FromHex("#52faff"))
        .Backdropped(Rgb.FromHex("#0c242b"));

    private static void AeonPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.76f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.74f, -0.12f, 0.66f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.82f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.32f, -0.86f, 0.38f));
        Hands.Curl(u, "hand.L", 78f);
    }

    private static void AeonArmorAndCore(UnitBuild u, bool elite, bool king)
    {
        float vTop = king ? 0.084f : elite ? 0.078f : 0.072f;
        float vWrist = king ? 0.066f : elite ? 0.061f : 0.056f;
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Hem = MaterialSlot.Gunmetal,
                Dome = king ? 0.56f : 1f, Flare = 0.14f, Brow = 0.008f,
                Ridge = !king, Tee = false, Nasal = MaterialSlot.Gold,
                Slit = MaterialSlot.Abyss, Visor = 0.032f, VisorSweep = 98f, Recess = MaterialSlot.Abyss,
            },
            Faces.ExpVisorBar(new Vector3(0f, 1.714f, 0.136f), "#4cf8ff", "#e8ffff"),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Width = king ? 1.20f : elite ? 1.14f : 1.06f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Gunmetal : null, PlackartTrim = true,
            },
            new Tabard
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Top = elite ? 1.06f : 1.00f, Hem = 0.56f,
                Sweep = 50f, Belt = null, Star = elite,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Lames = king ? 3 : elite ? 2 : 1,
                Size = king ? 1.18f : elite ? 1.08f : 0.96f,
                Tip = 34f,
                Offset = king ? new Vector3(0.056f, 0.024f, -0.01f) : elite ? new Vector3(0.044f, 0.018f, -0.01f) : new Vector3(0.030f, 0.012f, -0.01f),
            },
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.12f, 0.88f),
                Radii = new(vTop, vWrist), Plate = MaterialSlot.Armor, Rim = MaterialSlot.Gold,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Gold,
                Pointed = true,
                Girth = king ? 1.16f : elite ? 1.12f : 1.06f,
                Sabatons = king ? 1.24f : elite ? 1.16f : 1.08f,
            });
        // Crisp dark-armored back-of-hand plate and sleek gold knuckle strip on the curled gauntleted hands.
        u.Pair("hand.L", Box(MaterialSlot.Armor, 0.072f, 0.018f, 0.062f, 0.006f), At(0.798f, 1.464f, -0.066f));
        u.Pair("hand.L", Box(MaterialSlot.Gold, 0.018f, 0.022f, 0.064f, 0.004f), At(0.834f, 1.464f, -0.066f));
        AeonCoreAndUpgrades(u, elite, king);
    }

    private static void AeonCoreAndUpgrades(UnitBuild u, bool elite, bool king)
    {
        // Luminous cyan chronometric hourglass core recessed cleanly on the viewer-aligned midline.
        Matrix4x4 core = Symmetry.ChestFrame(u, 1.34f, king ? 0.242f : elite ? 0.228f : 0.212f, "spine.002");
        float cw = king ? 0.120f : elite ? 0.106f : 0.090f;
        float ch = king ? 0.175f : elite ? 0.155f : 0.135f;
        Vector2[] diamond = [V(0f, ch), V(cw, 0f), V(0f, -ch), V(-cw, 0f)];
        u.Rigid("spine.002", Slab(MaterialSlot.Gold, 0.040f, 0.008f, diamond), core);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.048f, 0.004f,
            [V(0f, ch * 0.78f), V(cw * 0.74f, 0f), V(0f, -ch * 0.78f), V(-cw * 0.74f, 0f)]), core);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.056f, 0.004f,
            [V(0f, ch * 0.64f), V(cw * 0.48f, 0f), V(0f, -ch * 0.64f), V(-cw * 0.48f, 0f)]), core);
        if (!king)
        {
            // Clean vertical golden clockwork helm fin-crest on Standard -> taller on Elite.
            Matrix4x4 helm = ViewerFrame.On(u, "head", new Vector3(0f, 1.855f, 0f));
            float fh = elite ? 0.155f : 0.105f;
            u.Rigid("head", Slab(MaterialSlot.Gold, 0.036f, 0.006f,
                [V(-0.028f, -0.02f), V(0.028f, -0.02f), V(0.018f, fh * 0.72f), V(0f, fh), V(-0.018f, fh * 0.72f)]), helm);
        }
        if (elite)
        {
            u.Rigid("spine.002", Torus.Of(MaterialSlot.Gold, cw * 1.15f, 0.020f, 22, 8).Moved(Rot(90f)),
                At(0f, 0f, 0.014f) * core);
            u.With(
                new HighCollar
                {
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                    Height = king ? 1.56f : 1.53f, Flare = king ? 1.12f : 1.06f, Sweep = 140f,
                },
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
                new BoxTassets
                {
                    Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold,
                    Lames = king ? 2 : 1,
                    Width = king ? 1.02f : 0.96f,
                    Offset = 0.014f,
                });
        }
        if (king) AeonChampionCrown(u);
    }

    private static void AeonChampionCrown(UnitBuild u)
    {
        u.With(
            new StarCrown
            {
                Seat = Seat.On("head").Resized(new(0, 1.76f, 0), 1.44f, new(0, 0.022f, 0)),
                Tall = 0.145f, Gold = MaterialSlot.Gold,
            },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                Hem = 0.18f, Flare = 1.72f, Panels = 2, BackOffset = 0.055f,
            });
        // One monumental, thick, camera-plane solid metallic Chronometer Halo Ring behind the crown so every pixel
        // holds a continuous crisp outline with zero overlap against the helmet.
        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.88f, 0f), 0.28f);
        const float HaloR = 0.37f;
        u.Rigid("head", Torus.Of(MaterialSlot.Gold, HaloR, 0.034f, 32, 10).Moved(Rot(90f)), halo);
        for (int k = 0; k < 4; k++)
        {
            Matrix4x4 card = Rot(0f, 0f, k * 90f) * halo;
            u.Rigid("head", Box(MaterialSlot.Gold, 0.060f, 0.105f, 0.042f, 0.008f), At(0f, HaloR + 0.032f, 0f) * card);
            u.Rigid("head", Box(MaterialSlot.Energy, 0.028f, 0.048f, 0.048f, 0.004f), At(0f, HaloR + 0.032f, 0.004f) * card);
        }
        for (int k = 0; k < 4; k++)
        {
            u.Rigid("head", Spike(MaterialSlot.Trim, 0.036f, 0.115f, 5),
                At(0f, HaloR + 0.015f, 0f) * Rot(0f, 0f, (k * 90f) + 45f) * halo);
        }
    }

    private static void AeonRingsAndWeapon(UnitBuild u, Tier tier, bool elite, bool king)
    {
        // Thick camera-plane solid metallic clockwork astrolabe rings cleanly flanking the athletic shoulders so
        // every ring holds a continuous dark outline and never crowds or clips the helmet.
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.50f, -0.22f, "spine.003");
        float ringR = king ? 0.30f : elite ? 0.26f : 0.21f;
        float tubeR = king ? 0.034f : elite ? 0.030f : 0.026f;
        float spread = king ? 0.36f : elite ? 0.32f : 0.28f;
        float liftY = king ? 0.06f : elite ? 0.05f : 0.04f;
        Matrix4x4 ringPose = At(spread, liftY, 0f);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, spread * 1.75f, 0.14f, 0.09f, 0.014f), back);
        Symmetry.Pair(u, "spine.003", Torus.Of(MaterialSlot.Trim, ringR, tubeR, 28, 10).Moved(Rot(90f)), ringPose, back);
        if (elite)
        {
            // Solid gilded astrolabe compass lugs on the shoulder rings and sweeping armored wing-buttresses.
            Vector2[] wing = king
                ? [V(0.20f, 0.02f), V(0.58f, 0.24f), V(0.49f, 0.34f), V(0.18f, 0.15f)]
                : [V(0.18f, 0.02f), V(0.48f, 0.18f), V(0.40f, 0.26f), V(0.16f, 0.13f)];
            Symmetry.Pair(u, "spine.003", [
                Slab(MaterialSlot.Gold, 0.040f, 0.008f, wing),
                Box(MaterialSlot.Gold, 0.056f, 0.096f, 0.044f, 0.008f).Moved(At(0f, ringR + 0.018f, 0f) * ringPose),
                Box(MaterialSlot.Gold, 0.096f, 0.056f, 0.044f, 0.008f).Moved(At(ringR + 0.018f, 0f, 0f) * ringPose),
            ], Id, back);
        }
        if (king)
        {
            // Solid armored cyan-inlaid wing crests cleanly framed inside the gold wing-buttresses on Champion.
            Vector2[] wingInlay = [V(0.26f, 0.08f), V(0.52f, 0.25f), V(0.46f, 0.30f), V(0.23f, 0.14f)];
            Symmetry.Pair(u, "spine.003", [
                Slab(MaterialSlot.Energy, 0.046f, 0.004f, wingInlay),
                Box(MaterialSlot.Energy, 0.028f, 0.048f, 0.048f, 0.004f).Moved(At(0f, ringR + 0.018f, 0.004f) * ringPose),
                Box(MaterialSlot.Energy, 0.048f, 0.028f, 0.048f, 0.004f).Moved(At(ringR + 0.018f, 0f, 0.004f) * ringPose),
            ], Id, back);
        }
        AeonWeapon(u, tier);
    }

    private static void AeonWeapon(UnitBuild u, Tier tier)
    {
        if (tier == Tier.Standard)
        {
            u.With(new DoubleGlaive
            {
                Hand = "hand.R", Aim = new Vector3(-0.32f, 0.93f, 0.18f), Swing = new Vector3(-0.96f, 0f, 0.28f),
                Above = 0.48f, Below = 0.44f, BladeSize = new Vector2(0.34f, 0.11f),
                Shaft = MaterialSlot.Gunmetal, Fittings = MaterialSlot.Trim,
                Blade = MaterialSlot.Plate, Glow = MaterialSlot.Energy,
            });
            return;
        }
        Vector3 aim = tier == Tier.Champion ? new(-0.28f, 0.94f, 0.16f) : new(-0.32f, 0.93f, 0.18f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        if (tier == Tier.Elite) AeonChronoHalberd(u, fist);
        else AeonGreatAstrolabeGlaive(u, fist);
    }

    private static void AeonChronoHalberd(UnitBuild u, Matrix4x4 fist)
    {
        // T2: Bladed Chrono-Halberd with curved cyan-edged crescent head and clockwork hub.
        const float Above = 0.68f, Below = 0.56f;
        AeonShaft(u, fist, Below, Above);
        Matrix4x4 head = At(0f, Above, 0f) * fist;
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, 0.085f, 0.022f, 18, 7).Moved(Rot(90f)), head);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.042f, 10), head);
        Vector2[] blade = [V(-0.04f, -0.14f), V(-0.24f, -0.26f), V(-0.30f, 0.02f), V(-0.22f, 0.28f), V(-0.04f, 0.12f)];
        Vector2[] edge = [V(-0.19f, -0.23f), V(-0.26f, -0.28f), V(-0.33f, 0.02f), V(-0.24f, 0.30f), V(-0.18f, 0.24f), V(-0.24f, 0.02f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.024f, 0.006f, blade), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.030f, 0.004f, edge), head);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.034f, 0.15f, 4).Moved(Rot(0, 0, -90)), At(0.08f, 0f, 0f) * head);
        u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.040f, 0.28f, 6), At(0f, 0.08f, 0f) * head);
    }

    private static void AeonGreatAstrolabeGlaive(UnitBuild u, Matrix4x4 fist)
    {
        // T3: TOWERING Chronal Great-Halberd / Astrolabe War-Glaive with massive glowing cyan crescent blade,
        // golden clockwork astrolabe ring head, and blazing apex spire (compact haft so the body stays huge in frame).
        const float Above = 0.68f, Below = 0.60f;
        AeonShaft(u, fist, Below, Above);
        Matrix4x4 head = At(0f, Above, 0f) * fist;
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, 0.135f, 0.032f, 22, 8).Moved(Rot(90f)), head);
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Energy, 0.095f, 0.018f, 18, 6).Moved(Rot(90f)), head);
        u.Rigid("hand.R", Stars.FourPoint(MaterialSlot.Lava, 0.075f, 0.042f, 0.36f), head);
        Vector2[] blade =
        [
            V(-0.08f, -0.20f), V(-0.34f, -0.38f), V(-0.44f, -0.06f),
            V(-0.42f, 0.20f), V(-0.28f, 0.44f), V(-0.08f, 0.18f),
        ];
        Vector2[] glow =
        [
            V(-0.28f, -0.34f), V(-0.38f, -0.40f), V(-0.48f, -0.06f),
            V(-0.46f, 0.22f), V(-0.31f, 0.46f), V(-0.24f, 0.38f), V(-0.36f, 0.04f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.030f, 0.007f, blade), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.038f, 0.004f, glow), head);
        Vector2[] backFin = [V(0.10f, -0.10f), V(0.28f, -0.18f), V(0.32f, 0f), V(0.28f, 0.18f), V(0.10f, 0.10f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.028f, 0.006f, backFin), head);
        Vector2[] spire = [V(-0.075f, 0.12f), V(0.075f, 0.12f), V(0.045f, 0.30f), V(0f, 0.44f), V(-0.045f, 0.30f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.030f, 0.006f, spire), head);
        u.Rigid("hand.R", Clockwork.Needle(MaterialSlot.Energy, 0.34f, 0.042f, 0.036f), At(0f, 0.12f, 0f) * head);
    }

    private static void AeonShaft(UnitBuild u, Matrix4x4 fist, float below, float above)
    {
        Vector3[] pts =
        [
            new(0, -below, 0), new(0, -0.075f, 0), new(0, -0.055f, 0),
            new(0, 0.055f, 0), new(0, 0.075f, 0), new(0, above, 0),
        ];
        float[] rs = [0.024f, 0.024f, 0.016f, 0.016f, 0.024f, 0.028f];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, pts, rs, 8), fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.040f, 0.042f, 10), At(0f, 0.14f, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.044f, 0.046f, 10), At(0f, above - 0.18f, 0f) * fist);
        u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.036f, 0.22f, 6).Moved(Rot(0, 0, 180)), At(0f, -below, 0f) * fist);
    }
}
