using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Orbital Vanguard (<c>kinetic_orbital_vanguard</c>): a Kinetic Heroic Mythic-Contender heavy high-velocity
/// exo-frame shock vanguard with angular swept fighter-jet delta wings and turbine afterburner pods anchored to an
/// armored dorsal jet fuselage, a heavy hydraulic pile-bunker piston gauntlet on the left arm, and an escalating
/// thruster-boosted kinetic buster-sword in the right fist. Standard wears heavy exo-plate with compact swept
/// fighter-jet delta wings, twin under-wing thruster pods, and a heavy kinetic power-sword; Elite bulks up into a
/// wide reinforced orbital exosuit with layered intake pauldrons, box tassets, rerebraces, wider swept stealth-jet
/// wings with canted wingtip stabilizers and flaring twin turbine afterburners, and a broad plasma cleaver-sword;
/// Champion transforms into a massive fortress orbital juggernaut with towering triple chevron commander crown,
/// colossal multi-layered aerospace pauldrons, twin-tail supersonic interceptor jet wings with quad afterburner
/// nacelles, a torn tactical cloak, and a colossal thruster-boosted Orbital Great-Cleaver Buster-Blade.
/// </summary>
public static partial class Designs
{
    private static UnitBuild KineticOrbitalVanguard(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float scale = king ? 1.44f : elite ? 1.36f : 1.24f;
        var u = OrbitalVanguardPalette(new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.R")])
            .Bones(king ? 1.24f : elite ? 1.20f : 1.12f, king ? 1.24f : elite ? 1.18f : 1.10f,
                "spine.001")
            .Bones(king ? 1.40f : elite ? 1.32f : 1.22f, king ? 1.24f : elite ? 1.18f : 1.10f,
                "spine.002", "spine.003")
            .Bones(king ? 1.16f : elite ? 1.12f : 1.06f, king ? 1.34f : elite ? 1.26f : 1.16f, "shoulder.R")
            .Bones(king ? 1.16f : elite ? 1.12f : 1.06f, king ? 1.36f : elite ? 1.28f : 1.18f, "shoulder.L")
            .Bones(king ? 1.30f : elite ? 1.24f : 1.16f, king ? 1.24f : elite ? 1.20f : 1.16f,
                "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.32f : elite ? 1.24f : 1.16f, king ? 1.30f : elite ? 1.22f : 1.14f,
                "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.18f, 1.18f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(scale * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        OrbitalVanguardPose(u);
        OrbitalVanguardArmor(u, elite, king);
        OrbitalVanguardJetPackAndArms(u, elite, king);
        return u;
    }

    private static UnitBuild OrbitalVanguardPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#404654", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#d4dae4", 0.16f))
        .Style(MaterialSlot.Trim, Dulled("#f49e30", 0.14f))
        .Style(MaterialSlot.Hide, Dulled("#a83a36", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#242732")))
        .Style(MaterialSlot.Gunmetal, Dulled("#2a2e3a", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0c12")))
        .Style(MaterialSlot.Energy, Capped("#ff7a24"))
        .Style(MaterialSlot.Lava, Ember("#fff2aa"))
        .Glow(Rgb.FromHex("#ff7a24"))
        .Backdropped(Rgb.FromHex("#261612"));

    private static void OrbitalVanguardPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.64f, -0.74f, 0.20f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.64f, -0.16f, 0.75f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.70f, -0.68f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.62f, -0.24f, 0.74f));
        Hands.Curl(u, "hand.L", 75f);
    }

    private static void OrbitalVanguardArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Plate,
                Flat = true, Dome = king ? 0.62f : 1f, Tee = false, Ridge = !king,
                Flare = king ? 0.14f : elite ? 0.08f : 0.03f, Brow = king ? 0.012f : elite ? 0.008f : 0.005f,
                Slit = MaterialSlot.Abyss, Visor = 0.030f, VisorSweep = 96f, Recess = MaterialSlot.Abyss,
            },
            Faces.ExpVisorBar(new Vector3(0f, 1.712f, 0.134f), "#ff8a2a", "#fff6c0"),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Width = king ? 1.22f : elite ? 1.16f : 1.08f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Hide : null,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.18f : elite ? 1.08f : 0.94f,
                Tip = 32f,
                Offset = king ? new Vector3(0.042f, 0.012f, -0.010f) : elite ? new Vector3(0.030f, 0.008f, -0.008f) : new Vector3(0.018f, 0.004f, 0f),
            },
            new Gauntlets
            {
                Sides = Sides.Right, Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
                Size = king ? 1.22f : elite ? 1.14f : 1.04f, ClosedCuff = true,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = king ? 1.30f : elite ? 1.22f : 1.10f,
                Girth = king ? 1.18f : elite ? 1.12f : 1.06f,
            });
        OrbitalVanguardCoreAndUpgrades(u, elite, king);
    }

    private static void OrbitalVanguardCoreAndUpgrades(UnitBuild u, bool elite, bool king)
    {
        // Heavy armored kinetic arc reactor and escalating orbital exo-chest armor blocks.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.32f, king ? 0.244f : elite ? 0.232f : 0.218f, "spine.002");
        float cr = king ? 0.118f : elite ? 0.104f : 0.088f;
        u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.040f, 0.007f, Polygons.Regular(8, cr)), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.048f, 0.004f, Polygons.Regular(8, cr * 0.74f)), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Lava, 0.056f, 0.004f, Polygons.Regular(6, cr * 0.56f)), chest);
        if (elite && !king)
        {
            u.With(new BladeCrest { Crown = new Vector3(0f, 1.84f, -0.02f), Metal = MaterialSlot.Trim, Height = 0.22f });
        }
        if (elite)
        {
            // Angular armored pectoral shoulder-intakes & reinforced pauldron top-shields.
            Matrix4x4 pec = Symmetry.ChestFrame(u, 1.46f, king ? 0.176f : 0.162f, "spine.003");
            float pw = king ? 0.094f : 0.082f, ph = king ? 0.092f : 0.080f;
            Symmetry.Pair(u, "spine.003", [
                Box(MaterialSlot.Plate, pw, ph, 0.075f, 0.010f).Moved(At(king ? 0.184f : 0.166f, -0.01f, 0f)),
                Box(MaterialSlot.Trim, pw * 0.92f, 0.024f, 0.082f, 0.005f).Moved(At(king ? 0.184f : 0.166f, 0.03f, 0.005f)),
            ], Id, pec);
            // Symmetric armored pauldron intake shields anchored cleanly above both shoulders.
            Matrix4x4 shShield = Symmetry.ChestFrame(u, king ? 1.63f : 1.59f, 0.04f, "spine.003");
            float sx = king ? 0.34f : 0.30f, sw = king ? 0.152f : 0.124f, sh = king ? 0.094f : 0.076f;
            Symmetry.Pair(u, "spine.003", [
                Box(MaterialSlot.Armor, sw, sh, 0.14f, 0.012f).Moved(Rot(0f, 0f, -12f) * At(sx, 0.02f, 0f)),
                Box(MaterialSlot.Trim, sw * 1.04f, 0.026f, 0.15f, 0.005f).Moved(Rot(0f, 0f, -12f) * At(sx, 0.02f + (sh * 0.44f), 0.005f)),
                Box(king ? MaterialSlot.Lava : MaterialSlot.Energy, sw * 0.54f, 0.022f, 0.155f, 0.004f).Moved(Rot(0f, 0f, -12f) * At(sx, 0.01f, 0.008f)),
            ], Id, shShield);
            u.With(
                new Rerebraces { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim },
                new BoxTassets
                {
                    Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Lames = king ? 3 : 2,
                    Width = king ? 1.04f : 0.98f, Offset = king ? 0.016f : 0.012f,
                });
        }
        if (king)
        {
            // High armored commander collar shield + heavy shin thruster vents.
            Matrix4x4 collar = Symmetry.ChestFrame(u, 1.55f, -0.05f, "spine.003");
            u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.32f, 0.15f, 0.075f, 0.010f), collar);
            u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.34f, 0.030f, 0.082f, 0.005f), At(0f, 0.070f, 0f) * collar);
            u.Pair("shin.L", Box(MaterialSlot.Plate, 0.052f, 0.22f, 0.092f, 0.009f), At(0.158f, 0.30f, -0.01f));
            u.Pair("shin.L", Box(MaterialSlot.Trim, 0.058f, 0.032f, 0.098f, 0.005f), At(0.158f, 0.39f, -0.01f));
            u.With(
                new ChevronCrown
                {
                    Metal = MaterialSlot.Trim, Accent = MaterialSlot.Lava,
                    Centre = new Vector3(0f, 1.80f, 0f), Height = 0.26f, Blades = 3,
                },
                new Cape
                {
                    Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                    Torn = true, Hem = 0.18f, Flare = 1.72f, Panels = 2, BackOffset = 0.06f,
                });
        }
    }

    private static void OrbitalVanguardJetPackAndArms(UnitBuild u, bool elite, bool king)
    {
        // Armored dorsal fighter-jet fuselage and twin/quad afterburner turbine pods.
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.44f, -0.20f, "spine.003");
        float fuseW = king ? 0.34f : elite ? 0.30f : 0.26f;
        float fuseH = king ? 0.28f : elite ? 0.24f : 0.20f;
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, fuseW, fuseH, 0.14f, 0.014f), back);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, fuseW * 0.82f, fuseH * 0.56f, 0.155f, 0.010f), At(0f, 0.02f, 0f) * back);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, fuseW * 0.72f, 0.038f, 0.162f, 0.006f), At(0f, fuseH * 0.34f, 0f) * back);
        // Primary under-wing cylindrical jet turbine nacelles with dark intakes and glowing afterburner nozzles.
        OrbitalJetPod(u, back, x: king ? 0.24f : elite ? 0.22f : 0.20f, y: -0.10f, r: king ? 0.058f : elite ? 0.052f : 0.044f,
            len: king ? 0.28f : elite ? 0.22f : 0.17f, flare: king ? 0.30f : elite ? 0.18f : 0.08f, cant: 12f);
        if (king)
        {
            // Outer twin afterburner turbine nacelles slung cleanly beneath the supersonic delta wings (quad-jet!).
            OrbitalJetPod(u, back, x: 0.46f, y: -0.02f, r: 0.048f, len: 0.24f, flare: 0.24f, cant: 10f);
        }
        OrbitalFighterJetWings(u, back, elite, king);
        OrbitalVanguardWeaponAndFist(u, elite, king);
    }

    private static void OrbitalJetPod(UnitBuild u, Matrix4x4 back, float x, float y, float r, float len, float flare, float cant)
    {
        Matrix4x4 pod = Rot(0f, 0f, cant) * At(x, y, -0.02f);
        Symmetry.Pair(u, "spine.003", [
            Tube(MaterialSlot.Gunmetal, [new(0, 0.09f, 0), new(0, -len * 0.45f, 0), new(0, -len, 0)],
                [r * 0.96f, r * 0.84f, r * 1.12f], 10).Moved(pod),
            Cyl(MaterialSlot.Armor, r * 1.06f, 0.11f, 10).Moved(At(0f, 0.01f, 0f) * pod),
            Cyl(MaterialSlot.Trim, r * 1.12f, 0.028f, 10).Moved(At(0f, 0.07f, 0f) * pod),
            Cyl(MaterialSlot.Abyss, r * 0.78f, 0.016f, 10).Moved(At(0f, 0.095f, 0f) * pod),
            Cyl(MaterialSlot.Lava, r * 0.86f, 0.020f, 10).Moved(At(0f, -len - 0.006f, 0f) * pod),
        ], Id, back);
        if (flare > 0f)
        {
            Symmetry.Pair(u, "spine.003", Flame(MaterialSlot.Energy, new(0f, -len - 0.01f, 0f), new(0f, -1f, 0f),
                Vector3.UnitZ, flare, r * 0.95f).Moved(pod), Id, back);
        }
    }

    private static void OrbitalFighterJetWings(UnitBuild u, Matrix4x4 back, bool elite, bool king)
    {
        // Razor-sharp swept-back fighter-jet delta airfoils (F-22 / F-15 / Strike Freedom silhouette — zero butterfly, zero airliner winglet).
        float span = king ? 0.80f : elite ? 0.72f : 0.62f;
        float rootTop = king ? 0.18f : elite ? 0.14f : 0.11f;
        float rootBot = king ? -0.22f : elite ? -0.18f : -0.14f;
        float tipLeadY = king ? 0.12f : elite ? 0.08f : 0.04f;
        float tipTrailY = king ? -0.04f : elite ? -0.05f : -0.07f;
        // Bold clipped-delta fighter-jet wing: high root tapering cleanly into an aggressive supersonic swept leading edge & clipped tip.
        Vector2[] wing =
        [
            V(0.14f, rootBot), V(span * 0.52f, rootBot + 0.04f), V(span, tipTrailY),
            V(span - 0.05f, tipLeadY), V(0.14f, rootTop),
        ];
        // Armored inner delta wing-root strake / intake housing bolted cleanly into the fuselage.
        Vector2[] rootArmor =
        [
            V(0.14f, rootBot + 0.03f), V(span * 0.44f, rootBot + 0.06f),
            V(span * 0.48f, float.Lerp(rootTop, tipLeadY, 0.46f) - 0.01f), V(0.14f, rootTop - 0.01f),
        ];
        // Crisp orange aerospace leading-edge stripe running straight from root to tip.
        Vector2[] stripe =
        [
            V(0.16f, rootTop - 0.054f), V(span - 0.06f, tipLeadY - 0.048f),
            V(span - 0.05f, tipLeadY - 0.006f), V(0.16f, rootTop - 0.006f),
        ];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.028f, 0.005f, wing),
            Slab(MaterialSlot.Plate, 0.036f, 0.004f, rootArmor),
            Slab(MaterialSlot.Trim, 0.034f, 0.003f, stripe),
        ], Id, back);

        if (elite)
        {
            // Supersonic fighter-jet wingtip ordnance/stabilizer rail pod (horizontal & sleek, NOT an airliner winglet) + glowing tip strip.
            Symmetry.Pair(u, "spine.003", [
                Box(MaterialSlot.Plate, 0.065f, tipLeadY - tipTrailY + 0.04f, 0.044f, 0.006f)
                    .Moved(At(span - 0.02f, (tipLeadY + tipTrailY) * 0.5f, 0f)),
                Box(king ? MaterialSlot.Lava : MaterialSlot.Energy, 0.032f, tipLeadY - tipTrailY + 0.06f, 0.034f, 0.004f)
                    .Moved(At(span + 0.015f, (tipLeadY + tipTrailY) * 0.5f, 0f)),
            ], Id, back);
        }

        if (!king) return;
        // Champion twin canted F-22/F-15 vertical fighter-jet tail fins rising boldly behind the shoulders + trailing plasma strip.
        Vector2[] tailFin =
        [
            V(0.16f, 0.10f), V(0.35f, 0.12f), V(0.46f, 0.42f), V(0.34f, 0.44f), V(0.16f, 0.22f),
        ];
        Vector2[] tailStripe =
        [
            V(0.30f, 0.14f), V(0.35f, 0.14f), V(0.45f, 0.41f), V(0.40f, 0.42f),
        ];
        Vector2[] plasmaTrim =
        [
            V(0.36f, rootBot + 0.05f), V(span - 0.04f, tipTrailY + 0.005f),
            V(span - 0.04f, tipTrailY + 0.036f), V(0.36f, rootBot + 0.088f),
        ];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.026f, 0.005f, tailFin),
            Slab(MaterialSlot.Trim, 0.032f, 0.003f, tailStripe),
            Slab(MaterialSlot.Energy, 0.032f, 0.003f, plasmaTrim),
        ], Id, back);
    }

    private static void OrbitalVanguardWeaponAndFist(UnitBuild u, bool elite, bool king)
    {
        OrbitalBusterBlade(u, elite, king);
        u.With(new PistonFist
        {
            Side = ".L", Size = king ? 1.24f : elite ? 1.12f : 1.00f,
            Fist = MaterialSlot.Plate, Piston = MaterialSlot.Gunmetal,
            Casing = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
            Coils = elite ? MaterialSlot.Lava : null, HeavyGauntlet = king,
        });
    }

    private static void OrbitalBusterBlade(UnitBuild u, bool elite, bool king)
    {
        // Escalating Kinetic Power-Sword (T1) -> Plasma Cleaver-Sword (T2) -> Colossal Thruster Buster-Blade (T3).
        Vector3 aim = king ? new(-0.50f, 0.85f, 0.16f) : elite ? new(-0.44f, 0.88f, 0.16f) : new(-0.36f, 0.91f, 0.16f);
        Matrix4x4 grip = At(0f, -0.010f, -0.016f)
            * StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        float len = king ? 1.00f : elite ? 0.88f : 0.80f;
        float w = king ? 0.215f : elite ? 0.162f : 0.115f;
        OrbitalBusterHilt(u, grip, w);
        const float Root = 0.18f;
        float top = Root + len, bevel = Root + (len * 0.80f);
        Vector2[] blade = [V(-w * 0.70f, Root), V(w * 0.52f, Root), V(w * 0.62f, bevel), V(w * 0.18f, top), V(-w, bevel)];
        Vector2[] spine = [V(w * 0.14f, Root), V(w * 0.56f, Root), V(w * 0.66f, bevel), V(w * 0.24f, top - 0.04f), V(w * 0.20f, bevel)];
        Vector2[] edge =
        [
            V(-w * 0.76f, Root + 0.04f), V(-w * 0.56f, Root + 0.04f), V(-w * 0.78f, bevel),
            V(w * 0.08f, top - 0.02f), V(w * 0.22f, top + 0.02f), V(-w * 1.08f, bevel),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.024f, 0.006f, blade), grip);
        u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.030f, 0.005f, spine), grip);
        u.Rigid("hand.R", Slab(king ? MaterialSlot.Lava : MaterialSlot.Energy, 0.030f, 0.004f, edge), grip);
        if (elite)
        {
            foreach (float f in new[] { 0.30f, 0.60f })
                u.Rigid("hand.R", Box(MaterialSlot.Trim, w * 1.32f, 0.040f, 0.038f, 0.006f), At(-w * 0.08f, Root + (len * f), 0f) * grip);
        }
        if (!king) return;
        foreach (float f in new[] { 0.22f, 0.46f, 0.70f })
        {
            float y = Root + (len * f);
            u.Rigid("hand.R", Box(MaterialSlot.Gunmetal, 0.082f, 0.085f, 0.056f, 0.008f), At(w * 0.62f, y, 0f) * grip);
            u.Rigid("hand.R", Box(MaterialSlot.Energy, 0.050f, 0.052f, 0.064f, 0.006f), At(w * 0.66f, y, 0f) * grip);
        }
    }

    private static void OrbitalBusterHilt(UnitBuild u, Matrix4x4 grip, float w)
    {
        float gw = w * 1.28f;
        Vector2[] guard = [V(-gw, 0.14f), V(gw, 0.14f), V(gw * 0.82f, 0.22f), V(-gw * 0.82f, 0.22f)];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [new(0, -0.22f, 0), new(0, 0.17f, 0)], 0.016f, 8), grip);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, 0.070f, 0.048f, 0.052f, 0.008f), At(0f, -0.23f, 0f) * grip);
        u.Rigid("hand.R", Slab(MaterialSlot.Hide, 0.044f, 0.008f, guard), grip);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, gw * 1.18f, 0.036f, 0.058f, 0.005f), At(0f, 0.18f, 0f) * grip);
    }
}
