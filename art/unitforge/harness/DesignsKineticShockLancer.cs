using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Shock Lancer (<c>kinetic_shock_lancer</c>): a Kinetic Rare Medium streamlined gunmetal-and-amber jet-boosted
/// lancer wearing a sleek swept visor helm, gunmetal-and-steel aero-plate with amber racing trim, a dorsal
/// fighter-jet thruster wing pack, and an escalating energized shock-lance held upright in the right fist. Standard
/// wears compact swept interceptor delta fins with twin thruster nozzles and wields a coil-ringed shock lance; Elite
/// expands into wide swept stealth-jet wings with canted wingtip winglets, glowing afterburners, capacitor chest
/// reactor, heavy pointed greaves, rerebraces, box tassets, taller crest, and a twin-pronged rail-lance; Champion
/// crowns the helm with a bold triple chevron crest, deploys supersonic twin-tail fighter-jet wings with blazing
/// afterburners, drapes a tactical commander cloak, and raises a massive overcharged Plasma-Rail Greatlance.
/// </summary>
public static partial class Designs
{
    private static UnitBuild KineticShockLancer(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.11f : 1f;
        var u = ShockLancerPalette(new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.02f * girth, 1.03f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, 1.08f, "shoulder.L", "shoulder.R")
            .Bones(1.04f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.08f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        ShockLancerPose(u);
        ShockLancerArmor(u, elite, king);
        ShockLancerPackAndLance(u, tier, elite, king);
        return u;
    }

    private static UnitBuild ShockLancerPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#464d5c", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#ccd2dc", 0.16f))
        .Style(MaterialSlot.Trim, Dulled("#f49c2e", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#282c38")))
        .Style(MaterialSlot.Hide, Dulled("#a43c38", 0.12f))
        .Style(MaterialSlot.Gunmetal, Dulled("#303440", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0c12")))
        .Style(MaterialSlot.Energy, Capped("#ff7824"))
        .Style(MaterialSlot.Lava, Ember("#ffe070"))
        .Glow(Rgb.FromHex("#ff7824"))
        .Backdropped(Rgb.FromHex("#261812"));

    private static void ShockLancerPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.20f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.42f, -0.06f, 0.90f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.78f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.46f, -0.22f, 0.86f));
        Hands.Curl(u, "hand.L", 72f);
    }

    private static void ShockLancerArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new GearCrestHelm { Metal = MaterialSlot.Armor, Crest = MaterialSlot.Trim, Visor = MaterialSlot.Abyss, CrestSize = 0f, VisorReach = 0.58f },
            Faces.ExpVisorBar(new Vector3(0f, 1.703f, 0.128f), "#ff8a2a", "#fff4b8"),
            king
                ? (IPart)new ChevronCrown { Metal = MaterialSlot.Trim, Accent = MaterialSlot.Lava, Centre = new Vector3(0f, 1.79f, 0f), Height = 0.25f, Blades = 3 }
                : new BladeCrest { Crown = new Vector3(0f, 1.84f, -0.02f), Metal = MaterialSlot.Trim, Height = elite ? 0.21f : 0.12f },
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Width = king ? 1.24f : elite ? 1.15f : 1.04f, BoldCollar = elite, Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.24f : elite ? 1.12f : 0.92f, Tip = 34f },
            new Gauntlets { Plate = MaterialSlot.Plate, Trim = elite ? MaterialSlot.Energy : MaterialSlot.Trim, ClosedCuff = true },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                Size = elite ? 0.98f : 0.86f, Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = elite, Sabatons = elite ? 1.26f : 1.08f });
        ShockLancerUpgrades(u, elite, king);
    }

    private static void ShockLancerUpgrades(UnitBuild u, bool elite, bool king)
    {
        if (elite)
        {
            // Glowing kinetic capacitor chest reactor.
            Matrix4x4 chest = Symmetry.ChestFrame(u, 1.32f, 0.19f, "spine.002");
            float cw = king ? 0.125f : 0.095f, ch = king ? 0.155f : 0.125f;
            u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.034f, 0.006f, Polygons.Regular(6, cw)), chest);
            u.Rigid("spine.002", Slab(king ? MaterialSlot.Lava : MaterialSlot.Energy, 0.044f, 0.005f,
                [V(0f, ch * 0.56f), V(cw * 0.62f, 0f), V(0f, -ch * 0.56f), V(-cw * 0.62f, 0f)]), chest);
            u.With(
                new Rerebraces { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim },
                new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Lames = king ? 3 : 2 });
        }
        if (king)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Torn = true, Hem = 0.22f, Flare = 2.05f, Panels = 2,
            });
        }
    }

    private static void ShockLancerPackAndLance(UnitBuild u, Tier tier, bool elite, bool king)
    {
        // Armored dorsal fighter-jet fuselage, compact under-fuselage turbine nozzles, and sharply swept delta wings.
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.44f, -0.21f, "spine.003");
        float fuseW = king ? 0.40f : elite ? 0.35f : 0.29f;
        float fuseH = king ? 0.30f : elite ? 0.25f : 0.20f;
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, fuseW, fuseH, 0.14f, 0.014f), back);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, fuseW * 0.80f, fuseH * 0.56f, 0.155f, 0.010f), At(0f, 0.02f, 0f) * back);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, fuseW * 0.72f, 0.036f, 0.162f, 0.006f), At(0f, fuseH * 0.36f, 0f) * back);

        // Twin cylindrical jet turbine exhaust nacelles tucked tightly beneath the center fuselage (no dangling side pods).
        float podR = king ? 0.056f : elite ? 0.048f : 0.042f;
        float podLen = king ? 0.22f : elite ? 0.18f : 0.14f;
        Matrix4x4 pod = Rot(0f, 0f, 5f) * At(king ? 0.18f : elite ? 0.17f : 0.15f, -0.11f, -0.02f);
        Symmetry.Pair(u, "spine.003", [
            Tube(MaterialSlot.Gunmetal, [new(0, 0.04f, 0), new(0, -podLen * 0.48f, 0), new(0, -podLen, 0)],
                [podR * 0.96f, podR * 0.84f, podR * 1.12f], 10).Moved(pod),
            Cyl(MaterialSlot.Armor, podR * 1.06f, 0.08f, 10).Moved(At(0f, -0.01f, 0f) * pod),
            Cyl(MaterialSlot.Energy, podR * 0.84f, 0.018f, 10).Moved(At(0f, -podLen - 0.005f, 0f) * pod),
        ], Id, back);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003",
                Cyl(MaterialSlot.Trim, podR * 1.12f, 0.024f, 10).Moved(At(0f, 0.03f, 0f) * pod), Id, back);
        }
        float flare = king ? 0.21f : elite ? 0.14f : 0.07f;
        Symmetry.Pair(u, "spine.003", Flame(MaterialSlot.Energy, new(0f, -podLen - 0.008f, 0f), new(0f, -1f, 0f),
            Vector3.UnitZ, flare, podR * 0.86f).Moved(pod), Id, back);

        ShockLancerFighterWings(u, back, elite, king);
        ShockLancerWeapon(u, tier);
    }

    private static void ShockLancerFighterWings(UnitBuild u, Matrix4x4 back, bool elite, bool king)
    {
        // Unmistakable ~28-degree swept-back supersonic fighter-jet delta wings with deep delta chord,
        // bright aerodynamic leading-edge trim, and sleek canted fighter wingtip stabilizers (zero butterfly).
        float span = king ? 0.96f : elite ? 0.80f : 0.64f;
        float rootTop = king ? 0.30f : elite ? 0.24f : 0.18f;
        float rootBot = king ? -0.16f : elite ? -0.12f : -0.07f;
        float tipLeadY = king ? -0.15f : elite ? -0.10f : -0.06f;
        float tipTrailY = king ? -0.32f : elite ? -0.25f : -0.18f;
        Vector2[] wing =
        [
            V(0.12f, rootBot), V(span, tipTrailY), V(span - 0.04f, tipLeadY), V(0.12f, rootTop),
        ];
        Vector2[] stripe =
        [
            V(0.16f, rootTop - 0.052f), V(span - 0.05f, tipLeadY - 0.042f),
            V(span - 0.04f, tipLeadY - 0.004f), V(0.16f, rootTop - 0.004f),
        ];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.028f, 0.005f, wing),
            Slab(MaterialSlot.Trim, 0.036f, 0.003f, stripe),
        ], Id, back);

        if (elite)
        {
            // Armored steel inner delta root strake + sleek compact canted fighter wingtip stabilizer fins.
            float midX = float.Lerp(0.12f, span, 0.48f);
            Vector2[] rootPlate =
            [
                V(0.14f, rootBot + 0.03f), V(midX, float.Lerp(rootBot, tipTrailY, 0.48f) + 0.03f),
                V(midX + 0.02f, float.Lerp(rootTop, tipLeadY, 0.50f) - 0.02f), V(0.14f, rootTop - 0.02f),
            ];
            float finH = king ? 0.13f : 0.09f;
            Vector2[] winglet =
            [
                V(span - 0.05f, tipTrailY - 0.01f), V(span + 0.01f, tipTrailY + 0.01f),
                V(span + 0.04f, tipLeadY + finH), V(span - 0.02f, tipLeadY + finH - 0.015f),
            ];
            Vector2[] wingletTrim =
            [
                V(span - 0.01f, tipTrailY + 0.02f), V(span + 0.018f, tipTrailY + 0.02f),
                V(span + 0.045f, tipLeadY + finH), V(span + 0.016f, tipLeadY + finH),
            ];
            Symmetry.Pair(u, "spine.003", [
                Slab(MaterialSlot.Plate, 0.036f, 0.004f, rootPlate),
                Slab(MaterialSlot.Armor, 0.030f, 0.004f, winglet),
                Slab(king ? MaterialSlot.Lava : MaterialSlot.Trim, 0.036f, 0.003f, wingletTrim),
            ], Id, back);
        }

        if (!king) return;
        // Champion twin canted F-22 vertical tail stabilizers rising cleanly from the backpack center.
        Vector2[] tailFin =
        [
            V(0.13f, 0.16f), V(0.30f, 0.18f), V(0.42f, 0.53f), V(0.29f, 0.55f), V(0.13f, 0.28f),
        ];
        Vector2[] tailStripe =
        [
            V(0.25f, 0.20f), V(0.30f, 0.20f), V(0.41f, 0.52f), V(0.35f, 0.53f),
        ];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.026f, 0.005f, tailFin),
            Slab(MaterialSlot.Trim, 0.032f, 0.003f, tailStripe),
        ], Id, back);
    }

    private static void ShockLancerWeapon(UnitBuild u, Tier tier)
    {
        if (tier == Tier.Standard)
        {
            u.With(new MagLance
            {
                Hand = "hand.R", Aim = new Vector3(-0.26f, 0.94f, 0.18f),
                Above = 0.80f, Below = 0.38f, HeadRadius = 0.078f, HeadLength = 0.28f, Coils = 1,
                TipGlow = MaterialSlot.Energy, Shaft = MaterialSlot.Gunmetal, Head = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
            });
            return;
        }
        Vector3 aim = tier == Tier.Champion ? new(-0.34f, 0.92f, 0.16f) : new(-0.28f, 0.94f, 0.18f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        if (tier == Tier.Elite) ShockRailLance(u, fist);
        else ShockPlasmaGreatlance(u, fist);
    }

    private static void ShockRailLance(UnitBuild u, Matrix4x4 fist)
    {
        // T2: Twin-Pronged Rail-Lance with armored cone hand-guard and glowing accelerator coils.
        const float Above = 0.96f, Below = 0.42f;
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal,
            [new(0, -Below, 0), new(0, -0.07f, 0), new(0, -0.05f, 0), new(0, 0.05f, 0), new(0, 0.07f, 0), new(0, Above - 0.32f, 0)],
            [0.028f, 0.028f, 0.015f, 0.015f, 0.032f, 0.038f], 8), fist);
        u.Rigid("hand.R", Tube(MaterialSlot.Armor, [new(0, 0.09f, 0), new(0, 0.28f, 0)], [0.095f, 0.048f], 10), fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.102f, 0.030f, 10), At(0f, 0.095f, 0f) * fist);
        foreach (float x in new[] { -0.044f, 0.044f })
        {
            u.Rigid("hand.R", Box(MaterialSlot.Plate, 0.026f, 0.44f, 0.034f, 0.005f), At(x, 0.56f, 0f) * fist);
        }
        foreach (float y in new[] { 0.42f, 0.56f }) u.Rigid("hand.R", Cyl(MaterialSlot.Energy, 0.064f, 0.032f, 10), At(0f, y, 0f) * fist);
        Vector2[] head = [V(-0.10f, 0.66f), V(0.10f, 0.66f), V(0.068f, 0.84f), V(0f, 1.06f), V(-0.068f, 0.84f)];
        Vector2[] glow = [V(-0.045f, 0.70f), V(0.045f, 0.70f), V(0f, 1.08f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.034f, 0.008f, head), fist);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.042f, 0.005f, glow), fist);
    }

    private static void ShockPlasmaGreatlance(UnitBuild u, Matrix4x4 fist)
    {
        // T3: MASSIVE Overcharged Plasma-Rail Greatlance with wide armored jousting cone-guard,
        // twin accelerator rails, 3 glowing coil rings, stabilizer fins, and blazing oversized energy spearhead.
        const float Below = 0.50f;
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal,
            [new(0, -Below, 0), new(0, -0.07f, 0), new(0, -0.05f, 0), new(0, 0.05f, 0), new(0, 0.08f, 0), new(0, 0.72f, 0)],
            [0.034f, 0.032f, 0.015f, 0.015f, 0.040f, 0.046f], 8), fist);
        u.Rigid("hand.R", Spike(MaterialSlot.Trim, 0.042f, 0.16f, 6).Moved(Rot(0, 0, 180)), At(0f, -Below, 0f) * fist);
        // Wide armored jousting hand-cone guard.
        u.Rigid("hand.R", Tube(MaterialSlot.Armor, [new(0, 0.09f, 0), new(0, 0.36f, 0)], [0.145f, 0.068f], 12), fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.154f, 0.036f, 12), At(0f, 0.10f, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.088f, 0.036f, 12), At(0f, 0.34f, 0f) * fist);
        // Twin steel rail barrels + blazing central plasma channel + 3 glowing coil rings.
        foreach (float x in new[] { -0.062f, 0.062f })
        {
            u.Rigid("hand.R", Box(MaterialSlot.Plate, 0.034f, 0.58f, 0.046f, 0.006f), At(x, 0.64f, 0f) * fist);
        }
        u.Rigid("hand.R", Box(MaterialSlot.Energy, 0.050f, 0.56f, 0.054f, 0.006f), At(0f, 0.64f, 0f) * fist);
        foreach (float y in new[] { 0.46f, 0.60f, 0.74f }) u.Rigid("hand.R", Cyl(MaterialSlot.Lava, 0.088f, 0.036f, 12), At(0f, y, 0f) * fist);
        // Swept side stabilizer fins + colossal blazing orange-white energy spearhead.
        Vector2[] fins = [V(-0.22f, 0.68f), V(-0.06f, 0.78f), V(0.06f, 0.78f), V(0.22f, 0.68f), V(0.14f, 0.90f), V(-0.14f, 0.90f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Trim, 0.028f, 0.006f, fins), fist);
        Vector2[] head = [V(-0.14f, 0.78f), V(0.14f, 0.78f), V(0.10f, 1.02f), V(0f, 1.32f), V(-0.10f, 1.02f)];
        Vector2[] core = [V(-0.075f, 0.82f), V(0.075f, 0.82f), V(0.052f, 1.05f), V(0f, 1.35f), V(-0.052f, 1.05f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.040f, 0.008f, head), fist);
        u.Rigid("hand.R", Slab(MaterialSlot.Lava, 0.050f, 0.005f, core), fist);
    }
}
