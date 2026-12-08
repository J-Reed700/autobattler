using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Orbital Vanguard (<c>kinetic_orbital_vanguard</c>): a Kinetic Heroic drop-trooper assault exo-frame powered by an
/// escalating dorsal jump-jet thruster harness built in <see cref="ViewerFrame"/>, an armored hydraulic pile-bunker
/// piston fist on the left arm, and an escalating superheated orbital greatsword in the right fist. Standard wears
/// sleek armored drop-trooper plate with a bright amber-gold gorget collar, raised dark-steel domed visor helm with
/// silver brow/cheek framing and glowing orange visor, compact twin dorsal thruster pods, and a kinetic power-sword; Elite escalates
/// into a heavy orbital assault rig with chunky armored twin jump-jet turbines, broad 2-lame pauldrons, armored
/// shoulder intake cowls, crimson plackart, 2-lame box tassets, reinforced V-fin crested visor helm, and a longer
/// heated greatsword; Champion ascends into an Apex Orbital Vanguard Champion with massive twin orbital thruster
/// turbines and roaring superheated vents, a glowing dorsal orbital arc-rail halo ring behind a crowned assault helm,
/// a sweeping dark-and-orange orbital cloak, 3-lame dreadnought pauldrons, heavy glowing piston fist, and a colossal
/// blazing superheated orbital greatsword.
/// </summary>
public static partial class Designs
{
    private static UnitBuild KineticOrbitalVanguard(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float scale = king ? 1.42f : elite ? 1.32f : 1.22f;
        var u = OrbitalVanguardPalette(new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.R")])
            .Bones(king ? 1.24f : elite ? 1.18f : 1.10f, king ? 1.24f : elite ? 1.16f : 1.08f, "spine.001")
            .Bones(king ? 1.40f : elite ? 1.28f : 1.16f, king ? 1.24f : elite ? 1.16f : 1.08f, "spine.002", "spine.003")
            .Bones(king ? 1.16f : elite ? 1.10f : 1.04f, king ? 1.36f : elite ? 1.24f : 1.14f, "shoulder.R", "shoulder.L")
            .Bones(king ? 1.28f : elite ? 1.20f : 1.12f, king ? 1.24f : elite ? 1.18f : 1.12f,
                "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.28f : elite ? 1.20f : 1.12f, king ? 1.30f : elite ? 1.22f : 1.14f,
                "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(scale * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        OrbitalVanguardPose(u);
        OrbitalVanguardArmor(u, tier, elite, king);
        OrbitalVanguardJumpJetRig(u, elite, king);
        OrbitalVanguardWeaponAndFist(u, elite, king);
        return u;
    }

    private static UnitBuild OrbitalVanguardPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#3c4352", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#dce2ec", 0.15f))
        .Style(MaterialSlot.Trim, Dulled("#f49e30", 0.14f))
        .Style(MaterialSlot.Hide, Dulled("#a83834", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#222530")))
        .Style(MaterialSlot.Gunmetal, Dulled("#282c38", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0c12")))
        .Style(MaterialSlot.Energy, Capped("#ff7a24"))
        .Style(MaterialSlot.Lava, Ember("#fff09c"))
        .Glow(Rgb.FromHex("#ff7a24"))
        .Backdropped(Rgb.FromHex("#261612"));

    private static void OrbitalVanguardPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.64f, -0.74f, 0.20f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.64f, -0.14f, 0.75f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.70f, -0.68f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.62f, -0.22f, 0.74f));
        Hands.Curl(u, "hand.L", 75f);
    }

    private static void OrbitalVanguardArmor(UnitBuild u, Tier tier, bool elite, bool king)
    {
        OrbitalVanguardHelm(u, tier, elite, king);
        u.With(
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Width = king ? 1.22f : elite ? 1.16f : 1.06f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Hide : null,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.16f : elite ? 1.06f : 0.80f,
                Tip = 32f,
                Offset = king ? new Vector3(0.042f, 0.010f, -0.010f) : elite ? new Vector3(0.030f, 0.006f, -0.008f) : new Vector3(0.026f, -0.034f, 0f),
            });
        if (!elite) OrbitalVanguardStandardCollar(u);
        OrbitalVanguardLimbs(u, elite, king);
        OrbitalVanguardCoreAndUpgrades(u, elite, king);
    }

    private static void OrbitalVanguardStandardCollar(UnitBuild u)
    {
        // Clean amber/gold gorget collar ring marking torso top + shadowed dark neck gap below the lifted T1 helm.
        Matrix4x4 gorget = CenteredOrbitalChest(u, 1.528f, 0.008f);
        u.Rigid("spine.003", Torus.Of(MaterialSlot.Trim, 0.118f, 0.028f, 22, 8), gorget);
        u.Rigid("head", Cyl(MaterialSlot.Abyss, 0.072f, 0.118f, 14), At(0f, 1.610f, 0.002f));
    }

    private static void OrbitalVanguardLimbs(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Gauntlets
            {
                Sides = Sides.Right, Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
                Size = king ? 1.20f : elite ? 1.12f : 1.04f, ClosedCuff = true,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = king ? 1.28f : elite ? 1.20f : 1.10f,
                Girth = king ? 1.16f : elite ? 1.10f : 1.04f,
            });
    }

    private static void OrbitalVanguardHelm(UnitBuild u, Tier tier, bool elite, bool king)
    {
        Seat headSeat = elite
            ? Seat.On("head")
            : Seat.On("head").Resized(new Vector3(0f, 1.62f, 0f), 1.18f, new Vector3(0f, 0.078f, 0f));
        Vector3 visorAt = Vector3.Transform(new Vector3(0f, elite ? 1.712f : 1.724f, 0.134f), headSeat.Move);
        Greathelm helm = elite
            ? new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Plate,
                Flat = true, Dome = king ? 0.76f : 0.88f, Tee = false, Ridge = !king,
                Flare = king ? 0.15f : 0.09f, Brow = king ? 0.014f : 0.010f,
                Slit = MaterialSlot.Abyss, Visor = 0.030f, VisorSweep = 96f, Recess = MaterialSlot.Abyss,
            }
            : new Greathelm
            {
                Seat = headSeat, Metal = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Hem = MaterialSlot.Plate,
                Flat = false, Dome = 0.94f, Drop = 0.80f, Tee = false, Ridge = true,
                Flare = 0.08f, Brow = 0.015f,
                Slit = MaterialSlot.Energy, Visor = 0.042f, VisorSweep = 88f, Recess = MaterialSlot.Abyss,
            };
        u.With(helm, Faces.ExpVisorBar(visorAt, "#ff8a2a", "#fff6c0",
            skin: elite ? MaterialSlot.Abyss : MaterialSlot.Energy));
        OrbitalVanguardHelmCrest(u, tier, king, headSeat);
    }

    private static void OrbitalVanguardHelmCrest(UnitBuild u, Tier tier, bool king, Seat headSeat)
    {
        if (tier == Tier.Standard)
        {
            u.With(new BladeCrest { Seat = headSeat, Metal = MaterialSlot.Trim, Height = 0.12f, Crown = new(0f, 1.855f, 0f) });
            return;
        }
        // Aggressive aerospace Commander V-Fin brow crest built cleanly in ViewerFrame.
        Matrix4x4 hv = ViewerFrame.On(u, "head", new Vector3(0f, 1.79f, 0f));
        float vw = king ? 0.28f : 0.20f, vh = king ? 0.17f : 0.11f;
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2[] vFin = [V(0f, -0.01f), V(s * vw, vh), V(s * (vw - 0.045f), vh + 0.045f), V(0f, 0.04f)];
            if (s < 0f) Array.Reverse(vFin);
            u.Rigid("head", Slab(MaterialSlot.Trim, 0.034f, 0.006f, vFin), At(0f, 0f, 0.07f) * hv);
            if (king)
            {
                Vector2[] upperV = [V(s * 0.02f, 0.03f), V(s * 0.22f, 0.26f), V(s * 0.16f, 0.29f), V(0f, 0.08f)];
                if (s < 0f) Array.Reverse(upperV);
                u.Rigid("head", Slab(MaterialSlot.Plate, 0.030f, 0.005f, upperV), At(0f, 0f, 0.05f) * hv);
            }
        }
        u.Rigid("head", Slab(king ? MaterialSlot.Lava : MaterialSlot.Trim, 0.038f, 0.005f,
            V(-0.044f, 0.02f), V(0.044f, 0.02f), V(0f, king ? 0.28f : 0.19f)), At(0f, 0f, 0.075f) * hv);
    }

    private static void OrbitalVanguardCoreAndUpgrades(UnitBuild u, bool elite, bool king)
    {
        // Centered kinetic orbital arc reactor core directly under the visor centerline.
        Matrix4x4 chest = CenteredOrbitalChest(u, 1.33f, king ? 0.244f : elite ? 0.232f : 0.218f);
        float cr = king ? 0.118f : elite ? 0.104f : 0.088f;
        u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.040f, 0.007f, Polygons.Regular(8, cr)), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.048f, 0.004f, Polygons.Regular(8, cr * 0.74f)), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Lava, 0.056f, 0.004f, Polygons.Regular(6, cr * 0.56f)), chest);
        if (!elite) return;

        // Angled aerospace shoulder intake shields bolted symmetrically above both pauldrons.
        Matrix4x4 sh = Symmetry.ChestFrame(u, king ? 1.62f : 1.58f, 0.03f, "spine.003");
        float sx = king ? 0.34f : 0.30f, sw = king ? 0.15f : 0.12f, sheight = king ? 0.092f : 0.074f;
        Symmetry.Pair(u, "spine.003", [
            Box(MaterialSlot.Plate, sw, sheight, 0.13f, 0.012f).Moved(Rot(0f, 0f, -14f) * At(sx, 0.02f, 0f)),
            Box(MaterialSlot.Trim, sw * 1.04f, 0.024f, 0.14f, 0.005f).Moved(Rot(0f, 0f, -14f) * At(sx, 0.02f + (sheight * 0.44f), 0.004f)),
        ], Id, sh);
        u.With(
            new Rerebraces { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim },
            new BoxTassets
            {
                Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Lames = king ? 3 : 2,
                Width = king ? 1.04f : 0.96f, Offset = king ? 0.016f : 0.012f,
            });
        if (!king) return;

        Matrix4x4 collar = Symmetry.ChestFrame(u, 1.55f, -0.05f, "spine.003");
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.34f, 0.15f, 0.075f, 0.010f), collar);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.36f, 0.030f, 0.082f, 0.005f), At(0f, 0.070f, 0f) * collar);
        u.Pair("shin.L", Box(MaterialSlot.Plate, 0.054f, 0.22f, 0.092f, 0.009f), At(0.158f, 0.30f, -0.01f));
        u.Pair("shin.L", Box(MaterialSlot.Trim, 0.060f, 0.032f, 0.098f, 0.005f), At(0.158f, 0.39f, -0.01f));
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Energy, Collar = false,
            Torn = true, Hem = 0.16f, Flare = 1.94f, Panels = 2, BackOffset = 0.06f,
        });
    }

    private static Matrix4x4 CenteredOrbitalChest(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, "spine.002");
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.712f, 0.134f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static void OrbitalVanguardJumpJetRig(UnitBuild u, bool elite, bool king)
    {
        // Escalating orbital drop-pod jump-jet thruster harness (bulky cylindrical turbines, ZERO flat wings).
        Matrix4x4 frame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.44f, 0f), behind: 0.22f);
        float fw = king ? 0.38f : elite ? 0.32f : 0.24f;
        float fh = king ? 0.30f : elite ? 0.24f : 0.18f;
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, fw, fh, 0.13f, 0.014f), frame);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, fw * 0.88f, fh * 0.56f, 0.145f, 0.010f), At(0f, fh * 0.16f, 0f) * frame);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, fw * 0.92f, 0.040f, 0.155f, 0.006f), At(0f, fh * 0.42f, 0f) * frame);

        OrbitalTurbinePods(u, frame, elite, king);
        if (king) OrbitalArcHalo(u, frame);
    }

    private static void OrbitalTurbinePods(UnitBuild u, Matrix4x4 frame, bool elite, bool king)
    {
        // Heavy twin orbital jump-jet turbines rising over the shoulders with flared nozzles and superheated vents.
        float podX = king ? 0.34f : elite ? 0.29f : 0.23f;
        float podY = king ? 0.14f : elite ? 0.11f : -0.095f;
        float r = king ? 0.084f : elite ? 0.068f : 0.046f;
        float topH = king ? 0.28f : elite ? 0.22f : 0.072f;
        float botH = king ? 0.28f : elite ? 0.22f : 0.14f;
        float flare = king ? 0.38f : elite ? 0.25f : 0.13f;
        Matrix4x4 pod = Rot(0f, 0f, king ? 9f : elite ? 11f : 13f) * At(podX, podY, -0.02f);

        Symmetry.Pair(u, "spine.003", [
            Tube(MaterialSlot.Gunmetal, [new(0, topH, 0), new(0, 0f, 0), new(0, -botH * 0.55f, 0), new(0, -botH, 0)],
                [r * 1.08f, r * 0.96f, r * 0.86f, r * 1.18f], 12).Moved(pod),
            Cyl(MaterialSlot.Armor, r * 1.14f, topH * 0.72f, 12).Moved(At(0f, topH * 0.44f, 0f) * pod),
            Cyl(MaterialSlot.Trim, r * 1.22f, 0.032f, 12).Moved(At(0f, topH * 0.84f, 0f) * pod),
            Cyl(MaterialSlot.Trim, r * 1.20f, 0.030f, 12).Moved(At(0f, -botH * 0.12f, 0f) * pod),
            Cyl(elite ? MaterialSlot.Energy : MaterialSlot.Lava, r * 0.82f, 0.024f, 10).Moved(At(0f, topH + 0.012f, 0f) * pod),
            Cyl(MaterialSlot.Lava, r * 0.90f, 0.024f, 10).Moved(At(0f, -botH - 0.006f, 0f) * pod),
            Flame(MaterialSlot.Energy, new(0f, -botH - 0.01f, 0f), new(0f, -1f, 0f),
                Vector3.UnitZ, flare, r * 0.98f).Moved(pod),
        ], Id, frame);

        if (!king) return;
        // Champion inner superheated core jets + heavy top turbine heat-vents.
        Symmetry.Pair(u, "spine.003", [
            Flame(MaterialSlot.Lava, new(0f, -botH - 0.01f, 0.01f), new(0f, -1f, 0f),
                Vector3.UnitZ, flare * 0.62f, r * 0.58f).Moved(pod),
            Box(MaterialSlot.Plate, r * 1.55f, 0.085f, r * 1.55f, 0.012f).Moved(At(0f, topH * 0.98f, 0f) * pod),
            Box(MaterialSlot.Energy, r * 1.05f, 0.036f, r * 1.65f, 0.005f).Moved(At(0f, topH * 0.98f, 0f) * pod),
        ], Id, frame);
    }

    private static void OrbitalArcHalo(UnitBuild u, Matrix4x4 frame)
    {
        // Epic Champion dorsal orbital arc-rail / kinetic halo ring framing the crowned helm cleanly.
        Matrix4x4 halo = At(0f, 0.36f, -0.04f) * frame;
        float radius = 0.46f;
        var arcPts = new Vector3[21];
        for (int i = 0; i < arcPts.Length; i++)
        {
            float a = (-15f + (210f * i / (arcPts.Length - 1))) * MathF.PI / 180f;
            arcPts[i] = new Vector3(radius * MathF.Cos(a), radius * MathF.Sin(a), 0f);
        }
        u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal, arcPts, 0.036f, 8), At(0f, 0f, -0.016f) * halo);
        u.Rigid("spine.003", Tube(MaterialSlot.Trim, arcPts, 0.028f, 8), At(0f, 0f, -0.004f) * halo);
        u.Rigid("spine.003", Tube(MaterialSlot.Energy, arcPts, 0.022f, 8), At(0f, 0f, 0.012f) * halo);
        u.Rigid("spine.003", Tube(MaterialSlot.Lava, arcPts, 0.012f, 6), At(0f, 0f, 0.022f) * halo);

        foreach (float deg in new[] { 12f, 90f, 168f })
        {
            float a = deg * MathF.PI / 180f;
            Vector3 p = new(radius * MathF.Cos(a), radius * MathF.Sin(a), 0.006f);
            u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.076f, 0.068f, 0.056f, 0.008f), Rot(0f, 0f, deg - 90f) * At(p) * halo);
            u.Rigid("spine.003", Ball(MaterialSlot.Lava, 0.034f, 8), At(p + new Vector3(0f, 0f, 0.024f)) * halo);
        }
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
        // Kinetic Power-Sword (T1) -> Plasma Greatsword (T2) -> Colossal Thruster-Vented Orbital Buster-Blade (T3).
        Vector3 aim = king ? new(-0.48f, 0.86f, 0.16f) : elite ? new(-0.42f, 0.89f, 0.16f) : new(-0.36f, 0.91f, 0.16f);
        Matrix4x4 grip = At(0f, -0.010f, -0.016f)
            * StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        float len = king ? 1.04f : elite ? 0.88f : 0.72f;
        float w = king ? 0.230f : elite ? 0.168f : 0.108f;
        OrbitalBusterHilt(u, grip, w, elite, king);
        const float Root = 0.18f;
        float top = Root + len, bevel = Root + (len * 0.80f);
        Vector2[] blade = [V(-w * 0.70f, Root), V(w * 0.52f, Root), V(w * 0.62f, bevel), V(w * 0.18f, top), V(-w, bevel)];
        Vector2[] spine = [V(w * 0.14f, Root), V(w * 0.56f, Root), V(w * 0.66f, bevel), V(w * 0.24f, top - 0.04f), V(w * 0.20f, bevel)];
        Vector2[] edge =
        [
            V(-w * 0.76f, Root + 0.04f), V(-w * 0.56f, Root + 0.04f), V(-w * 0.78f, bevel),
            V(w * 0.08f, top - 0.02f), V(w * 0.22f, top + 0.02f), V(-w * 1.08f, bevel),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.026f, 0.006f, blade), grip);
        u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.032f, 0.005f, spine), grip);
        u.Rigid("hand.R", Slab(king ? MaterialSlot.Lava : MaterialSlot.Energy, 0.034f, 0.004f, edge), grip);
        if (elite)
        {
            foreach (float f in new[] { 0.30f, 0.60f })
                u.Rigid("hand.R", Box(MaterialSlot.Trim, w * 1.32f, 0.040f, 0.040f, 0.006f), At(-w * 0.08f, Root + (len * f), 0f) * grip);
        }
        if (!king) return;
        // Glowing superheated central fuller core + triple spine thruster-vents roaring with orange flame.
        u.Rigid("hand.R", Box(MaterialSlot.Energy, 0.038f, len * 0.72f, 0.036f, 0.004f), At(-w * 0.04f, Root + (len * 0.44f), 0f) * grip);
        foreach (float f in new[] { 0.22f, 0.46f, 0.70f })
        {
            float y = Root + (len * f);
            u.Rigid("hand.R", Box(MaterialSlot.Gunmetal, 0.086f, 0.088f, 0.056f, 0.008f), At(w * 0.62f, y, 0f) * grip);
            u.Rigid("hand.R", Flame(MaterialSlot.Energy, new(w * 0.74f, y, 0f), new(1f, 0.25f, 0f),
                Vector3.UnitZ, 0.18f, 0.038f), grip);
        }
    }

    private static void OrbitalBusterHilt(UnitBuild u, Matrix4x4 grip, float w, bool elite, bool king)
    {
        float gw = w * (king ? 1.42f : elite ? 1.30f : 1.20f);
        Vector2[] guard = [V(-gw, 0.14f), V(gw, 0.14f), V(gw * 0.82f, 0.23f), V(-gw * 0.82f, 0.23f)];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [new(0, -0.22f, 0), new(0, 0.17f, 0)], 0.016f, 8), grip);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, 0.070f, 0.048f, 0.052f, 0.008f), At(0f, -0.23f, 0f) * grip);
        u.Rigid("hand.R", Slab(MaterialSlot.Hide, 0.044f, 0.008f, guard), grip);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, gw * 1.18f, 0.036f, 0.058f, 0.005f), At(0f, 0.18f, 0f) * grip);
    }
}
