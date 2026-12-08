using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Aether Duelist (<c>neutral_aether_duelist</c>, Neutral Rare Arcane Fencer): a high-craft arcane fencer clad in
/// a tailored layered royal-violet armored coat and silver-steel cuirass with a contoured hooded fencer visor-mask,
/// luminous violet eyes, sweeping crystalline aether energy-wings, and escalating aether rapiers and parrying blades
/// in an asymmetric en-garde stance. Standard wears a sleek silver-and-violet duelist cuirass, 1-lame pauldrons,
/// gauntlets, coat-tail tassets, pointed greaves, pointed violet cowl-drape, and a silver basket-hilt aether rapier
/// paired with a main-gauche; Elite upgrades to gilded silver armor, 2-lame pauldrons, rerebraces, box tassets, high
/// collar, sweeping 3-pinion crystalline violet aether wings, gilded war-rapier, and aether parrying saber; Champion
/// ascends to a Sovereign Arch-Duelist with 3-lame gilded pauldrons, crowned winged fencer helm with an aether
/// crescent halo, billowing royal cloak, a monumental 6-pinion seraphic crystal wing array, and blazing sovereign
/// aether twinblades.
/// </summary>
public static partial class Designs
{
    private static float[] DuelistUpperAngles => [32f, 50f, 68f, 86f];

    private static float[] DuelistUpperLengths => [0.78f, 0.70f, 0.58f, 0.44f];

    private static float[] DuelistLowerAngles => [116f, 136f];

    private static float[] DuelistLowerLengths => [0.46f, 0.34f];

    private static UnitBuild NeutralAetherDuelist(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float torsoW = champion ? 1.16f : elite ? 1.08f : 1.00f;
        float limbW = champion ? 1.12f : elite ? 1.05f : 0.99f;
        var u = AetherDuelistPalette(new UnitBuild(Ual, UnitFaction.Neutral))
            .Standing("Jump_Land", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, "neck")
            .Paint(MaterialSlot.Trim, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(torsoW, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(champion ? 1.12f : elite ? 1.08f : 1.02f, champion ? 1.24f : elite ? 1.16f : 1.06f,
                "shoulder.L", "shoulder.R")
            .Bones(limbW, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(limbW, 1.05f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.26f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Tilt("spine.001", -12f).Tilt("spine.002", -14f).Tilt("spine.003", -14f).Tilt("neck", -12f)
            .Scaled((champion ? 1.04f : elite ? 1.02f : 1.00f) * tier.Size());

        // Reset Jump_Land's crooked clavicle roll BEFORE ChestSquare.Level so the chest squares evenly across both shoulders.
        Posing.Set(u, "shoulder.L", "spine.003", Posing.Local(u, "shoulder.L", "spine.003", "-", 0f));
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 18f, headOn: true);
        AetherDuelistPose(u, elite, champion);
        AttachAetherDuelistKit(u, elite, champion);
        return u;
    }

    private static UnitBuild AetherDuelistPalette(UnitBuild u) => u
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#241c34")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#46286a")))
        .Style(MaterialSlot.Armor, TwoTone.Of("#7c869e", 0.09f, 0.05f))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#d2daea")))
        .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#eef2fa")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#b078e8")))
        .Style(MaterialSlot.Gold, Dulled("#eac464", 0.10f))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#383a4c")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0d0a16")))
        .Style(MaterialSlot.Energy, Capped("#d278ff"))
        .Glow(Rgb.FromHex("#d278ff"))
        .Backdropped(Rgb.FromHex("#1a102a"));

    private static FaceSet DuelistVisorEyes()
    {
        var ink = Stamp.Palette(('g', "#d278ff"), ('G', "#faefff"));
        Stamp eyes = Stamp.Mirrored(ink, 0, "gG.");
        return new FaceSet([new FaceMark(new Vector3(0f, 1.714f, 0.132f), Vector3.UnitZ, eyes, Small: eyes,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    private static void AetherDuelistPose(UnitBuild u, bool elite, bool champion)
    {
        float outR = champion ? 0.66f : elite ? 0.64f : 0.62f;
        float outL = champion ? 0.68f : elite ? 0.66f : 0.64f;
        // Clean open duelist guard with small Z so both forearms, wrists, and gloved fists are 100% readable!
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-outR, -0.75f, 0.10f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.84f, -0.18f, 0.28f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(outL, -0.75f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.84f, -0.44f, 0.22f));
        Hands.Curl(u, "hand.L", 75f);
        Hands.Curl(u, "hand.R", 75f);
    }

    private static void AttachAetherDuelistKit(UnitBuild u, bool elite, bool champion)
    {
        MaterialSlot metal = champion ? MaterialSlot.Plate : MaterialSlot.Armor;
        MaterialSlot trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim;
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Plate, Trim = trim, Hem = MaterialSlot.Cloth,
                Dome = 0.84f, Drop = 0.86f, Flare = 0.08f, Ridge = true,
                Brow = champion ? 0.024f : elite ? 0.018f : 0.012f,
                Tee = false, Nasal = elite ? MaterialSlot.Gold : null,
                Visor = 0.032f, VisorSweep = 104f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            },
            DuelistVisorEyes(),
            new Breastplate
            {
                Plate = metal, Trim = trim, Width = champion ? 1.16f : elite ? 1.08f : 1.00f,
                Keel = null, BoldCollar = false, Plackart = null, PlackartTrim = false,
            },
            // Clean forearm vambraces with generous radius (zero mesh bleed-through!) stopping before the wrist.
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.10f, 0.76f),
                Radii = new(champion ? 0.076f : elite ? 0.070f : 0.066f, champion ? 0.064f : elite ? 0.058f : 0.054f),
                Plate = metal, Rim = trim,
            });

        AttachDuelistLowerBody(u, metal, trim, elite, champion);
        AttachDuelistPauldrons(u, metal, trim, elite, champion);
        AttachDuelistHoodAndCoat(u, elite, champion);
        AttachDuelistCrystalWings(u, elite, champion);
        AttachDuelistRapier(u, elite, champion);
        AttachDuelistParryBlade(u, elite, champion);
    }

    private static void AttachDuelistLowerBody(
        UnitBuild u, MaterialSlot metal, MaterialSlot trim, bool elite, bool champion)
    {
        u.With(new Greaves
        {
            Plate = metal, Trim = trim, Knee = champion ? MaterialSlot.Energy : trim, Pointed = true,
            Girth = champion ? 1.08f : elite ? 1.04f : 1.00f,
            Sabatons = champion ? 1.22f : elite ? 1.14f : 1.02f,
        });
        float top = 0.985f, hem = champion ? 0.28f : elite ? 0.33f : 0.39f, drop = top - hem;
        float tw = champion ? 0.056f : elite ? 0.054f : 0.052f, bw = tw - 0.002f;
        Matrix4x4 drape = Rot(-5f) * At(0f, top, 0.172f);
        u.Rigid("hips", Slab(MaterialSlot.Cloth, 0.014f, 0.003f,
            V(-tw, 0f), V(tw, 0f), V(bw, -drop), V(-bw, -drop)), drape);
        u.Rigid("hips", Slab(trim, 0.018f, 0.003f,
            V(-(bw + 0.002f), -(drop - 0.036f)), V(bw + 0.002f, -(drop - 0.036f)),
            V(bw + 0.002f, -(drop + 0.004f)), V(-(bw + 0.002f), -(drop + 0.004f))), drape);
        if (elite) return;
        u.Rigid("hips", Shell(MaterialSlot.Gunmetal, [V(0.186f, 0.955f), V(0.184f, 1.01f)], 0.020f, 360f,
            new(1f, 0.80f), 90f, 18), Id);
        Matrix4x4 flap = Rot(-9f, 0f, -5f) * At(0.130f, 0.825f, 0.090f);
        u.Pair("thigh.L", Box(MaterialSlot.Cloth, 0.136f, 0.275f, 0.024f, 0.008f), flap);
        u.Pair("thigh.L", Box(MaterialSlot.Trim, 0.142f, 0.024f, 0.028f, 0.005f), At(0f, -0.125f, 0.002f) * flap);
    }

    private static void AttachDuelistPauldrons(
        UnitBuild u, MaterialSlot metal, MaterialSlot trim, bool elite, bool champion)
    {
        // Viewer-centered symmetric pauldrons shifted along the camera ray to each shoulder's true 3D depth so both
        // enclose their deltoids with zero poke-through while landing identically wide and level on screen.
        Matrix4x4 shoulders = Symmetry.ChestFrame(u, 1.48f, 0f, "spine.003");
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);
        float dzL = Vector3.Dot(Limbs.Head(u, "upper_arm.L") - mid, toward);
        float dzR = Vector3.Dot(Limbs.Head(u, "upper_arm.R") - mid, toward);
        Matrix4x4 frameL = At(0f, ScreenPlane.Lift(u, toward * dzL), dzL) * shoulders;
        Matrix4x4 frameR = At(0f, ScreenPlane.Lift(u, toward * dzR), dzR) * shoulders;

        float xOut = champion ? 0.285f : elite ? 0.258f : 0.232f;
        float size = champion ? 1.14f : elite ? 1.02f : 0.90f;
        int lames = champion ? 3 : elite ? 2 : 1;
        Vector2 capPlan = new(1f, 0.96f);
        Matrix4x4 grow = Matrix4x4.CreateScale(size, new Vector3(xOut, 0f, 0f));
        Matrix4x4 cap = Rot(0f, 0f, -32f) * At(xOut, 0f, 0f) * grow;
        PutShoulderPair(u, Dome(metal, 0.132f, 0.105f, seg: 18, ellipse: capPlan, lip: 0.025f), cap, frameL, frameR);
        PutShoulderPair(u, Shell(trim, [V(0.127f, -0.028f), V(0.134f, -0.020f), V(0.135f, -0.006f),
            V(0.129f, -0.002f)], 0.012f, 360f, capPlan, 90f, 18), cap, frameL, frameR);
        Matrix4x4 droop = Matrix4x4.CreateRotationZ(-34f * MathF.PI / 180f, new Vector3(xOut, 0f, 0f));
        for (int k = 0; k < lames; k++)
        {
            float r = 0.102f - (k * 0.005f);
            Matrix4x4 lame = Rot(0f, 0f, -90f) * At(xOut + 0.062f + (k * 0.048f), -0.030f, 0f) * droop * grow;
            PutShoulderPair(u, Shell(metal, [V(r, 0f), V(r + 0.012f, 0.056f)], 0.012f, 230f, null, 180f, 14),
                lame, frameL, frameR);
            if (k == lames - 1)
            {
                PutShoulderPair(u, Shell(trim, [V(r + 0.012f, 0.044f), V(r + 0.014f, 0.060f)], 0.013f, 230f,
                    null, 180f, 14), lame, frameL, frameR);
            }
        }
    }

    private static void PutShoulderPair(
        UnitBuild u, Shape shape, Matrix4x4 place, Matrix4x4 frameL, Matrix4x4 frameR)
    {
        u.Rigid("spine.003", shape, place * frameL);
        u.Rigid("spine.003", shape, place * Mirror * frameR);
    }

    private static void AttachDuelistHoodAndCoat(UnitBuild u, bool elite, bool champion)
    {
        // Sculpted pointed arcane fencer hood-drape behind the sleek visor mask (NO flat boxy DeepCowl!).
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0f));
        Vector2[] hoodFlank = [V(0.088f, -0.14f), V(0.142f, -0.02f), V(0.128f, 0.12f), V(0.02f, 0.21f), V(0.02f, 0.14f)];
        Symmetry.Pair(u, "head", Slab(MaterialSlot.Cloth, 0.056f, 0.012f, hoodFlank), At(0f, 0f, -0.048f), head);
        Vector3[] tail = [new(0f, 0.16f, -0.07f), new(0f, 0.11f, -0.15f), new(0f, -0.02f, -0.21f)];
        u.Rigid("head", Tube(MaterialSlot.Cloth, tail, [0.075f, 0.052f, 0.018f], 8), head);

        // Crisp, dead-centered gold-and-amethyst chest diamond standing cleanly proud on the smooth breastplate.
        Matrix4x4 chest = CenteredDuelistChest(u, 1.275f, champion ? 0.244f : elite ? 0.228f : 0.212f);
        float cw = champion ? 0.080f : elite ? 0.072f : 0.064f;
        u.Rigid("spine.002", Slab(MaterialSlot.Gold, 0.030f, 0.005f,
            [V(0f, cw * 1.18f), V(cw, 0f), V(0f, -cw * 1.18f), V(-cw, 0f)]), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.032f, 0.004f,
            [V(0f, cw * 0.78f), V(cw * 0.64f, 0f), V(0f, -cw * 0.78f), V(-cw * 0.64f, 0f)]),
            At(0f, 0f, 0.008f) * chest);
        if (elite)
        {
            u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.034f, 0.003f,
                [V(0f, cw * 0.44f), V(cw * 0.36f, 0f), V(0f, -cw * 0.44f), V(-cw * 0.36f, 0f)]),
                At(0f, 0f, 0.014f) * chest);
        }

        // Billowing duelist cape behind the legs.
        u.With(
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim, Collar = false,
                Torn = !champion, Hem = champion ? 0.16f : elite ? 0.24f : 0.36f,
                Flare = champion ? 2.00f : elite ? 1.78f : 1.50f, Panels = 2, BackOffset = 0.04f,
            });
        AttachDuelistTierUpgrades(u, head, elite, champion);
    }

    private static Matrix4x4 CenteredDuelistChest(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, "spine.002");
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.714f, 0.132f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        return At(Vector3.Dot(headAt - mid, ScreenPlane.Across(u)), 0f, 0f) * chest;
    }

    private static void AttachDuelistTierUpgrades(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        if (!elite) return;
        // Swept arcane fencer temple wing-plumes framing the pointed hood.
        float hw = champion ? 0.26f : 0.19f, hh = champion ? 0.20f : 0.14f;
        Vector2[] plume = [V(0.095f, -0.01f), V(hw, hh * 0.56f), V(hw + 0.02f, hh), V(0.092f, 0.07f)];
        Symmetry.Pair(u, "head", Slab(MaterialSlot.Gold, 0.024f, 0.004f, plume), Id, head);
        u.With(
            new HighCollar
            {
                Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Height = champion ? 1.60f : 1.54f, Flare = champion ? 1.18f : 1.10f, Width = champion ? 1.12f : 1.06f,
            },
            new Rerebraces { Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor, Trim = MaterialSlot.Gold },
            new BoxTassets
            {
                Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor, Edge = MaterialSlot.Gold,
                Lames = champion ? 2 : 1, Width = champion ? 0.84f : 0.80f, Offset = 0.028f,
            });
        if (!champion) return;
        // Champion Sovereign Arch-Duelist central crystal spire crest + sleek gilded crescent halo behind the helm!
        u.With(new VectorCrest
        {
            Crown = new(0f, 1.835f, 0f), Metal = MaterialSlot.Gold, Edge = MaterialSlot.Energy, Height = 0.22f,
        });
        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.82f, 0f), behind: 0.24f);
        Vector3[] arc = [.. Enumerable.Range(0, 17).Select(k =>
        {
            float a = MathF.PI * (-0.08f + (1.16f * k / 16f));
            return new Vector3(0.35f * MathF.Cos(a), 0.34f * MathF.Sin(a), 0f);
        })];
        u.Rigid("head", Tube(MaterialSlot.Gold, arc, 0.022f, 8), halo);
    }

    private static void AttachDuelistCrystalWings(UnitBuild u, bool elite, bool champion)
    {
        if (!elite) return;
        // Sweeping faceted crystalline aether energy-wings in ViewerFrame.On (level & mirror-symmetric!).
        Matrix4x4 frame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.44f, 0f), behind: 0.22f);
        u.Rigid("spine.003", Box(MaterialSlot.Gold, champion ? 0.34f : 0.26f, 0.18f, 0.07f, 0.012f), frame);

        // Ornate filigree gilded wing-arms launching the crystalline aether pinions.
        float armW = champion ? 0.34f : 0.26f;
        Vector2[] arm = [V(0.08f, -0.04f), V(armW, 0.08f), V(armW - 0.05f, 0.24f), V(0.08f, 0.10f)];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Gold, 0.044f, 0.007f, arm), At(0f, 0f, -0.01f), frame);

        int upperCount = champion ? 4 : 3;
        float scale = champion ? 1.04f : 0.80f;
        float rootX = champion ? 0.22f : 0.18f;
        DuelistCrystalFan(u, frame, upperCount, scale, rootX, false, champion);
        DuelistCrystalFan(u, frame, champion ? 2 : 1, champion ? 1.04f : 0.78f, rootX + 0.03f, true, champion);
    }

    private static void DuelistCrystalFan(
        UnitBuild u, Matrix4x4 frame, int count, float scale, float rootX, bool lower, bool champion)
    {
        float[] angles = lower ? DuelistLowerAngles : DuelistUpperAngles;
        float[] lengths = lower ? DuelistLowerLengths : DuelistUpperLengths;
        float yBase = lower ? -0.08f : 0.08f;
        for (int k = 0; k < count; k++)
        {
            float len = lengths[k] * scale;
            float w = (lower ? 0.046f : 0.056f) - (k * 0.004f);
            float zOff = (lower ? -0.046f : -0.020f) - (k * 0.012f);
            Matrix4x4 pose = Rot(0f, 0f, -angles[k]) * At(rootX, yBase - (k * 0.020f), zOff);
            Vector2[] crystal =
            [
                V(-w * 0.65f, 0f), V(w * 0.65f, 0f), V(w * 1.15f, len * 0.68f),
                V(0f, len), V(-w * 1.15f, len * 0.68f),
            ];
            MaterialSlot slot = (lower, k) switch
            {
                (false, 0) => MaterialSlot.Energy,
                (false, 1) => champion ? MaterialSlot.Bone : MaterialSlot.Plate,
                (false, 2) => MaterialSlot.Energy,
                (false, _) => MaterialSlot.Gold,
                (true, 0) => MaterialSlot.Energy,
                _ => MaterialSlot.Plate,
            };
            Symmetry.Pair(u, "spine.003", Slab(slot, 0.038f, 0.006f, crystal), pose, frame);
            if (!lower && k == 0)
            {
                Vector2[] rib = [V(-w * 0.25f, 0.02f), V(w * 0.25f, 0.02f), V(0f, len * 0.72f)];
                Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Gold, 0.044f, 0.004f, rib), pose, frame);
            }
        }
    }

    private static void AttachDuelistRapier(UnitBuild u, bool elite, bool champion)
    {
        // Escalating swept basket-hilt Aether Rapier -> Gilded War-Rapier -> Sovereign Blazing Aether Great-Rapier!
        Vector3 aim = new(-0.40f, 0.90f, 0.14f);
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.Normalize(aim)),
            ScreenPlane.Toward(u));
        float len = champion ? 1.00f : elite ? 0.88f : 0.76f;
        float w = champion ? 0.066f : elite ? 0.052f : 0.042f;
        float gw = champion ? 0.23f : elite ? 0.17f : 0.13f;
        MaterialSlot hilt = MaterialSlot.Gold;

        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [new(0f, -0.15f, 0f), new(0f, 0.10f, 0f)], 0.017f, 8), grip);
        u.Rigid("hand.R", Ball(champion ? MaterialSlot.Energy : hilt, champion ? 0.042f : 0.032f, 8), At(0f, -0.16f, 0f) * grip);

        Vector2[] guard = [V(-gw, 0.18f), V(-gw * 0.42f, 0.09f), V(gw * 0.42f, 0.09f), V(gw, 0.18f),
            V(gw * 0.76f, 0.06f), V(0f, 0.05f), V(-gw * 0.76f, 0.06f)];
        u.Rigid("hand.R", Slab(hilt, champion ? 0.038f : 0.030f, 0.005f, guard), grip);
        u.Rigid("hand.R", Tube(hilt, [new(-gw * 0.68f, 0.08f, 0f), new(-gw * 0.60f, -0.04f, 0f), new(0f, -0.15f, 0f)],
            0.015f, 6), grip);

        Vector2[] blade = [V(-w, 0.105f), V(w, 0.105f), V(w * 0.72f, 0.105f + (len * 0.78f)),
            V(0f, 0.105f + len), V(-w * 0.72f, 0.105f + (len * 0.78f))];
        u.Rigid("hand.R", Shape.BladeSlab(champion ? MaterialSlot.Energy : MaterialSlot.Bone, blade, 0.018f), grip);
        Vector2[] fuller = [V(-w * 0.44f, 0.145f), V(w * 0.44f, 0.145f), V(w * 0.28f, 0.105f + (len * 0.72f)),
            V(0f, 0.105f + (len * 0.88f)), V(-w * 0.28f, 0.105f + (len * 0.72f))];
        u.Rigid("hand.R", Shape.Inlay(champion ? MaterialSlot.Bone : MaterialSlot.Energy, fuller, 0.022f), grip);
        if (!champion) return;
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.044f, 10), At(0f, 0.115f, 0.022f) * grip);
    }

    private static void AttachDuelistParryBlade(UnitBuild u, bool elite, bool champion)
    {
        // Off-hand Aether Main-Gauche -> Parrying Saber -> Blazing Off-Hand Aether Saber, angled cleanly off forearm.L!
        Vector2[] parry = [V(0.45f, 0f), V(0.82f, 0.48f), V(0.54f, 0.82f), V(0f, 1f), V(-0.66f, 0.76f), V(-0.45f, 0f)];
        u.With(new LongKnife
        {
            Hand = "hand.L",
            Point = ScreenPlane.Mirrored(u, 1f, 0.34f, -0.94f) + (ScreenPlane.Toward(u) * 0.08f),
            Face = ScreenPlane.Toward(u),
            Blade = champion ? new(0.64f, 0.132f) : elite ? new(0.50f, 0.106f) : new(0.40f, 0.086f),
            Outline = parry,
            Thickness = champion ? 0.022f : 0.018f,
            Steel = champion ? MaterialSlot.Energy : MaterialSlot.Bone,
            Fuller = champion ? MaterialSlot.Bone : MaterialSlot.Energy,
            Fittings = MaterialSlot.Gold,
            Guard = champion ? 0.135f : elite ? 0.110f : 0.092f,
            Grip = MaterialSlot.Gunmetal,
            Cup = 0f,
        });
    }
}
