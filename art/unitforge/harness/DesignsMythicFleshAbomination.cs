using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Flesh Abomination (<c>mythic_flesh_abomination</c>): a towering hulking stitched Ossuary butcher-brute on
/// <c>Ual</c>. Built with a massive muscular corpse-hide torso wrapped in exposed curved bone ribs, iron surgical
/// staples and chains, brutal asymmetrical bone-and-iron butcher pauldrons, a ragged dark butcher shroud over heavy
/// dark-iron greaves, a jagged dark-iron butcher cleaver in the right fist, and a spiked shackle gauntlet / rib-shield
/// on the left. Its face escalates visibly in horror across tiers: Standard wears a dark stitched necrotic corpse head
/// with sunken abyssal eye hollows, dim sickly pinprick eyes, metal cheek staples, and a stitched slash-mouth; Elite
/// tears back raw crimson flayed flesh over a protruding jagged dark-bone brow ridge, fierce angled toxic-green slit
/// eyes, a wide snarling fang-packed black maw, and curved serrated dark-bone ram horns; Champion ascends into a deeply
/// shadowed charred demon-horror head with an overhanging serrated brow-crest, blazing diagonal predator slit eyes,
/// gaunt cheekbone ridges, raw flayed sinew, a huge gaping furnace-lit fanged chasm maw, and massive iron-ringed war
/// horns beneath a dorsal iron-and-bone gallows rack.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicFleshAbomination(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = AbominationPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Skin), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Gunmetal, ["forearm.L", "thigh.L", "thigh.R", .. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.36f * girth, 1.00f, "spine.001", "spine.002", "spine.003", "hips")
            .Bones(1.16f, 1.50f, "shoulder.L", "shoulder.R")
            .Bones(1.34f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.26f, 1.26f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.36f * girth, 1.00f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Tilt("spine.002", 8f).Tilt("spine.003", 10f)
            .Scaled(1.24f * tier.Size());

        TokenStance.Square(u, knees: 24f, headOn: true);
        PoseAbominationBrute(u);
        AttachAbominationTorsoAndArmor(u, elite, champion);
        AttachAbominationHorrorHead(u, elite, champion);
        AttachAbominationWeapons(u, elite, champion);
        return u;
    }

    private static UnitBuild AbominationPalette(UnitBuild u)
    {
        var blightRamp = new RampStyle(4, 0.26f, 0.05f, 8f, 1.25f);
        return u
            .Style(MaterialSlot.Skin, TwoTone.Of("#5d6854", 0.12f, 0.05f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#3b2832", 0.11f, 0.04f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#201828")))
            .Style(MaterialSlot.Gunmetal, Dulled("#3a3e46", 0.12f))
            .Style(MaterialSlot.Armor, Dulled("#565a62", 0.12f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#2c3138", 0.13f, 0.05f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#7a7266", 0.12f, 0.05f))
            .Style(MaterialSlot.Lava, TwoTone.Of("#7c1e2c", 0.12f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2d8be", 0.11f, 0.05f))
            .Style(MaterialSlot.Trim, Dulled("#8a6644", 0.14f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a080e")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#54ff56"), blightRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#54ff56"))
            .Backdropped(Rgb.FromHex("#121a1c"));
    }

    private static void PoseAbominationBrute(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.58f, -0.74f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.36f, 0.14f, 0.90f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.54f, -0.76f, 0.22f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.32f, 0.06f, 0.92f));
        Hands.Curl(u, "hand.L", 75f);
    }

    private static void AttachAbominationTorsoAndArmor(UnitBuild u, bool elite, bool champion)
    {
        // Hulking scarred brute torso with exposed curved bone ribs, dark stitched gut cavity & iron chains.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.24f, 0.06f);
        float w = elite ? 1.12f : 1f;
        u.Rigid("spine.003", Ball(MaterialSlot.Skin, 0.28f * w, 0.30f, 0.24f, 12, 7), chest);
        u.Rigid("spine.003", Box(MaterialSlot.Abyss, 0.21f, 0.26f, 0.08f, 0.014f), At(0f, 0.01f, 0.19f) * chest);
        if (elite)
        {
            u.Rigid("spine.003", Box(MaterialSlot.Energy, champion ? 0.054f : 0.036f, 0.16f, 0.04f, 0.01f),
                At(-0.02f, 0.01f, 0.215f) * chest);
        }
        foreach (float ry in new[] { 0.09f, 0f, -0.09f })
        {
            Vector3[] rib = [new(0.02f, ry, 0.225f), new(0.14f * w, ry + 0.014f, 0.195f), new(0.24f * w, ry - 0.016f, 0.06f)];
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, rib, [0.022f, 0.024f, 0.018f], 6), Id, chest);
        }
        // Diagonal riveted iron butcher-chain strap clamping the ribcage.
        Vector3[] strap = [new(-0.22f * w, 0.16f, 0.18f), new(0f, 0.02f, 0.245f), new(0.22f * w, -0.14f, 0.17f)];
        u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal, strap, 0.026f, 7), chest);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.085f, 0.068f, 0.044f, 0.008f), At(0f, 0.02f, 0.255f) * chest);

        // Brutal bone-and-iron butcher pauldrons (replaces cartoon green shoulder balls!).
        u.With(
            new DomePauldrons { Screen = true, Plate = MaterialSlot.Gunmetal, Size = champion ? 1.38f : elite ? 1.24f : 1.08f },
            new Greaves
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Bone,
                Pointed = true, Sabatons = elite ? 1.30f : 1.18f,
            });
        AttachAbominationWaistApron(u, w);
        AttachAbominationShoulderAndBackUpgrades(u, elite, champion);
    }

    private static void AttachAbominationWaistApron(UnitBuild u, float w)
    {
        // Ragged dark butcher leather apron & iron chain-belt over heavy armored legs (replaces flat purple box skirt!).
        Matrix4x4 waist = Symmetry.ChestFrame(u, 0.96f, 0.12f, "hips");
        u.Rigid("hips", Box(MaterialSlot.Gunmetal, 0.40f * w, 0.070f, 0.22f, 0.014f), waist);
        u.Rigid("hips", Box(MaterialSlot.Bone, 0.088f, 0.072f, 0.048f, 0.010f), At(0f, 0f, 0.115f) * waist);
        Vector2[] apron = [V(-0.18f, 0.02f), V(0.18f, 0.02f), V(0.22f, -0.34f), V(0.10f, -0.42f),
            V(0.02f, -0.32f), V(-0.08f, -0.45f), V(-0.21f, -0.32f)];
        u.Rigid("hips", Slab(MaterialSlot.Hide, 0.056f, 0.010f, apron), Rot(-6f) * At(0f, -0.02f, 0.08f) * waist);
        Symmetry.Pair(u, "hips", Slab(MaterialSlot.Gunmetal, 0.048f, 0.008f,
            V(0.15f, 0.01f), V(0.28f * w, -0.02f), V(0.31f * w, -0.25f), V(0.18f, -0.22f))
            .Moved(At(0f, -0.02f, 0.02f)), Id, waist);

    }

    private static void AttachAbominationShoulderAndBackUpgrades(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.48f, 0f);
        // Jagged bone spikes & subtle recessed plague-vent fissure integrated into the brutal shoulders.
        Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Bone, 0.042f, champion ? 0.30f : elite ? 0.24f : 0.15f, 5)
            .Moved(Rot(-10f, 0f, -38f) * At(0.35f, 0.11f, 0f)), Id, sh);
        if (!elite) return;
        Symmetry.Pair(u, "spine.003", [
            Spike(MaterialSlot.Bone, 0.034f, champion ? 0.24f : 0.18f, 5)
                .Moved(Rot(-8f, 0f, -62f) * At(0.38f, 0.02f, 0.02f)),
            Box(MaterialSlot.Energy, 0.042f, 0.088f, 0.040f, 0.008f)
                .Moved(Rot(0f, 0f, -26f) * At(0.31f, 0.07f, 0.07f)),
        ], Id, sh);

        if (!champion) return;
        // Champion: towering dorsal iron-and-bone gallows rack venting toxic plague flames + torn shroud!
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gunmetal, Collar = false,
            Hem = 0.22f, Torn = true, Flare = 1.92f,
        });
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.54f, -0.14f);
        Symmetry.Pair(u, "spine.003", [
            Tube(MaterialSlot.Gunmetal, [new(0.24f, -0.04f, 0f), new(0.42f, 0.28f, -0.02f), new(0.38f, 0.56f, 0f)],
                [0.052f, 0.044f, 0.036f], 7),
            Spike(MaterialSlot.Bone, 0.036f, 0.22f, 5).Moved(Rot(0f, 0f, -18f) * At(0.40f, 0.54f, 0f)),
            Flame(MaterialSlot.Energy, new Vector3(0.36f, 0.50f, 0.02f), new Vector3(0.20f, 1f, 0f),
                Vector3.UnitZ, 0.26f, 0.064f),
        ], Id, back);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.78f, 0.052f, 0.055f, 0.010f), At(0f, 0.42f, -0.01f) * back);
    }

    private static void AttachAbominationHorrorHead(UnitBuild u, bool elite, bool champion)
    {
        float s = champion ? 1.26f : elite ? 1.14f : 1.02f;
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.68f, 0.06f));
        // T1/T2 use necrotic corpse-flesh; T3 shifts to dark charred demon-iron flesh (never a bright white mask!).
        MaterialSlot cranium = champion ? MaterialSlot.Plate : MaterialSlot.Skin;
        float rx = champion ? 0.122f : elite ? 0.132f : 0.128f;
        float ry = champion ? 0.156f : 0.148f;
        u.Rigid("head", Ball(cranium, rx * s, ry * s, 0.132f * s, 14, 9), At(0f, 0.012f, -0.004f) * head);

        Vector3 faceAt = Vector3.Transform(new Vector3(0f, (champion ? 0.048f : 0.044f) * s, 0.130f * s), head);
        Vector3 faceDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.Face("head", faceAt, faceDir, AbominationFaceMark(cranium, elite, champion).Draw);

        if (!elite)
        {
            AttachAbominationStandardHead(u, head, s);
            return;
        }
        AttachAbominationFlayedHorrorHead(u, head, s, champion);
    }

    private static void AttachAbominationStandardHead(UnitBuild u, Matrix4x4 head, float s)
    {
        // T1: Dark stitched necrotic brute with heavy scowling brow, surgical forehead scar & iron temple staples.
        u.Rigid("head", Box(MaterialSlot.Skin, 0.228f * s, 0.044f * s, 0.090f * s, 0.012f),
            At(0f, 0.116f * s, 0.044f * s) * head);
        u.Rigid("head", Box(MaterialSlot.Skin, 0.158f * s, 0.062f * s, 0.096f * s, 0.014f),
            At(0f, -0.096f * s, 0.036f * s) * head);
        u.Rigid("head", Box(MaterialSlot.Hide, 0.124f * s, 0.024f * s, 0.034f * s, 0.005f),
            Rot(0f, 0f, -18f) * At(-0.022f * s, 0.132f * s, 0.088f * s) * head);
        Symmetry.Pair(u, "head", [
            Box(MaterialSlot.Gunmetal, 0.028f, 0.034f, 0.044f, 0.005f).Moved(At(0.116f * s, 0.078f * s, 0.028f)),
            Cyl(MaterialSlot.Trim, 0.020f, 0.056f, 8).Moved(Rot(0f, 0f, -82f) * At(0.132f * s, -0.014f, 0.016f)),
        ], Id, head);
    }

    private static FaceMark AbominationFaceMark(MaterialSlot cranium, bool elite, bool champion)
    {
        if (!elite)
        {
            var ink = Stamp.Palette(('k', "#08060c"), ('d', "#222a1e"), ('g', "#2ea836"), ('G', "#88dc6c"),
                ('m', "#747c86"), ('t', "#b4ac94"));
            Stamp small = Stamp.Mirrored(ink, 1, "kk,,", "kGk,", ",,,k", ",ktk");
            Stamp near = Stamp.Mirrored(ink, 2, ",dd,,d", ",kkk,,", ",kgGk,", ",mk,,k", ",,,,,k", ",ktktk");
            Stamp close = Stamp.Mirrored(ink, 2, ",ddd,,d", ",kkkk,,", ",kkgGk,", ",mkk,,k", ",,,,,,k", ",ktktkk", ",,k,k,k");
            return new FaceMark(Vector3.Zero, Vector3.UnitZ, near, Small: small, Close: close, Skin: cranium, Reach: 0.18f);
        }
        if (!champion)
        {
            var ink = Stamp.Palette(('k', "#06040a"), ('s', "#262e22"), ('g', "#34e83e"), ('G', "#ccff78"));
            Stamp small = Stamp.Mirrored(ink, 1, "kk,,", "kGk,", "s,,k", ",,kk");
            Stamp near = Stamp.Mirrored(ink, 2, "kkk,,,", "kgkk,,", "kkGk,,", ",skk,k", ",,s,kk");
            Stamp close = Stamp.Mirrored(ink, 2, "kkkk,,,", "kkgkk,,", "kkkGk,,", ",skkk,k", ",,s,,kk", ",,s,,kk");
            return new FaceMark(Vector3.Zero, Vector3.UnitZ, near, Small: small, Close: close, Skin: cranium, Reach: 0.18f);
        }
        var cInk = Stamp.Palette(('k', "#040208"), ('b', "#968c7c"), ('g', "#22ff38"), ('G', "#f4ff8c"));
        Stamp cSmall = Stamp.Mirrored(cInk, 1, "kk,,", "kGk,", "b,,k", ",,kk");
        Stamp cNear = Stamp.Mirrored(cInk, 2, "kkkk,,", "kggkk,", ",kkGk,", ",bkk,k", ",,,,,k");
        Stamp cClose = Stamp.Mirrored(cInk, 2, "kkkkk,,", "kggkkk,", ",kkkGk,", ",bkkk,k", ",,,,,kk", ",,,,,,k");
        return new FaceMark(Vector3.Zero, Vector3.UnitZ, cNear, Small: cSmall, Close: cClose, Skin: cranium, Reach: 0.18f);
    }

    private static void AttachAbominationFlayedHorrorHead(UnitBuild u, Matrix4x4 head, float s, bool champion)
    {
        // Jagged overhanging V-angled dark-bone brow ridge casting deep black shadow over the eyes (never flat white!).
        Vector2[] brow = [V(-0.150f * s, 0.022f * s), V(-0.110f * s, (champion ? 0.096f : 0.074f) * s),
            V(0f, 0.014f * s), V(0.110f * s, (champion ? 0.096f : 0.074f) * s), V(0.150f * s, 0.022f * s),
            V(0.058f * s, 0.008f * s), V(0f, -0.028f * s), V(-0.058f * s, 0.008f * s)];
        u.Rigid("head", Slab(MaterialSlot.Stone, 0.100f * s, 0.008f, brow), At(0f, 0.100f * s, 0.056f * s) * head);
        if (champion)
        {
            u.Rigid("head", Box(MaterialSlot.Lava, 0.036f * s, 0.088f * s, 0.084f * s, 0.006f),
                At(0f, 0.148f * s, 0.040f * s) * head);
            Symmetry.Pair(u, "head", Spike(MaterialSlot.Stone, 0.024f * s, 0.102f * s, 5)
                .Moved(Rot(-18f, 0f, -46f) * At(0.094f * s, 0.130f * s, 0.058f * s)), Id, head);
        }

        // Torn raw crimson flayed sinew strips strictly on outer cheek/jaw flanks + gaunt dark-bone cheekbone ridges.
        Symmetry.Pair(u, "head", [
            Box(MaterialSlot.Lava, (champion ? 0.042f : 0.036f) * s, 0.144f * s, 0.078f * s, 0.008f)
                .Moved(Rot(0f, 0f, -12f) * At((champion ? 0.114f : 0.120f) * s, -0.026f * s, 0.018f * s)),
            Box(MaterialSlot.Stone, (champion ? 0.042f : 0.034f) * s, 0.030f * s, 0.064f * s, 0.006f)
                .Moved(Rot(0f, 0f, -24f) * At((champion ? 0.096f : 0.104f) * s, -0.032f * s, 0.058f * s)),
        ], Id, head);

        AttachAbominationGapingMaw(u, head, s, champion);
    }

    private static void AttachAbominationGapingMaw(UnitBuild u, Matrix4x4 head, float s, bool champion)
    {
        // Wide snarling pitch-black fanged chasm maw (T2) -> massive furnace-lit apex demon mandible (T3).
        float mawDrop = champion ? -0.172f * s : -0.134f * s;
        u.Rigid("head", Box(MaterialSlot.Abyss, (champion ? 0.174f : 0.152f) * s, (champion ? 0.126f : 0.086f) * s,
            0.098f * s, 0.010f), At(0f, (champion ? -0.104f : -0.096f) * s, 0.084f * s) * head);
        if (!champion)
        {
            u.Rigid("head", Box(MaterialSlot.Hide, 0.162f * s, 0.038f * s, 0.088f * s, 0.008f),
                At(0f, mawDrop, 0.078f * s) * head);
            u.Rigid("head", Box(MaterialSlot.Stone, 0.110f * s, 0.026f * s, 0.056f * s, 0.006f),
                At(0f, mawDrop - (0.006f * s), 0.102f * s) * head);
        }
        else
        {
            Symmetry.Pair(u, "head", [
                Box(MaterialSlot.Stone, 0.068f * s, 0.040f * s, 0.096f * s, 0.007f)
                    .Moved(Rot(0f, 0f, -18f) * At(0.060f * s, mawDrop, 0.082f * s)),
                Box(MaterialSlot.Lava, 0.032f * s, 0.078f * s, 0.064f * s, 0.006f)
                    .Moved(Rot(0f, 0f, -10f) * At(0.096f * s, -0.118f * s, 0.076f * s)),
            ], Id, head);
            // Recessed toxic-green throat furnace glow deep inside the black maw behind the long bone fangs.
            u.Rigid("head", Ball(MaterialSlot.Energy, 0.044f * s, 0.046f * s, 0.022f * s, 8, 6),
                At(0f, -0.112f * s, 0.122f * s) * head);
        }
        AttachAbominationFangsAndHorns(u, head, s, mawDrop, champion);
    }

    private static void AttachAbominationFangsAndHorns(
        UnitBuild u, Matrix4x4 head, float s, float mawDrop, bool champion)
    {
        float[] fangXs = [-0.060f, -0.022f, 0.022f, 0.060f];
        float[] upLens = champion ? [0.080f, 0.058f, 0.068f, 0.076f] : [0.052f, 0.040f, 0.044f, 0.050f];
        float[] loLens = champion ? [0.066f, 0.048f, 0.058f, 0.062f] : [0.042f, 0.034f, 0.038f, 0.040f];
        for (int i = 0; i < fangXs.Length; i++)
        {
            float fx = fangXs[i];
            u.Rigid("head", Spike(MaterialSlot.Bone, (champion ? 0.017f : 0.015f) * s, upLens[i] * s, 4),
                Rot(176f, 0f, (i - 1.5f) * 4f) * At(fx * s, -0.048f * s, (champion ? 0.138f : 0.128f) * s) * head);
            u.Rigid("head", Spike(MaterialSlot.Bone, (champion ? 0.015f : 0.013f) * s, loLens[i] * s, 4),
                Rot(0f, 0f, -(i - 1.5f) * 3f) * At(fx * s, mawDrop + (0.016f * s), (champion ? 0.134f : 0.124f) * s) * head);
        }
        // Massive curved outward jaw tusks on T2 & T3.
        Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, (champion ? 0.022f : 0.019f) * s,
            (champion ? 0.112f : 0.070f) * s, 5)
            .Moved(Rot(8f, 0f, -22f) * At((champion ? 0.084f : 0.076f) * s, mawDrop + (0.020f * s), 0.118f * s)),
            Id, head);
        AttachAbominationHorns(u, head, s, champion);
    }

    private static void AttachAbominationHorns(UnitBuild u, Matrix4x4 head, float s, bool champion)
    {
        if (!champion)
        {
            // T2: Curved serrated dark-bone ram/demon horns.
            Vector3[] ramHorn = [new(0.096f * s, 0.092f * s, 0.01f), new(0.184f * s, 0.132f * s, -0.012f),
                new(0.205f * s, 0.215f * s, 0.008f), new(0.162f * s, 0.258f * s, 0.024f)];
            Symmetry.Pair(u, "head", [
                Tube(MaterialSlot.Stone, ramHorn, [0.032f * s, 0.026f * s, 0.017f * s, 0.006f], 7),
                Spike(MaterialSlot.Stone, 0.016f * s, 0.056f * s, 4)
                    .Moved(Rot(0f, 0f, -52f) * At(0.180f * s, 0.155f * s, 0.005f)),
            ], Id, head);
            return;
        }
        // T3: Colossal curved charred-bone & iron war horns with forged iron bands & toxic glowing horn runes.
        Vector3[] warHorn = [new(0.092f * s, 0.104f * s, 0.005f), new(0.232f * s, 0.134f * s, -0.025f),
            new(0.304f * s, 0.262f * s, -0.010f), new(0.228f * s, 0.392f * s, 0.026f)];
        Symmetry.Pair(u, "head", [
            Tube(MaterialSlot.Stone, warHorn, [0.048f * s, 0.038f * s, 0.024f * s, 0.008f], 8),
            Tube(MaterialSlot.Gunmetal, [warHorn[0], warHorn[1]], [0.052f * s, 0.040f * s], 7),
            Cyl(MaterialSlot.Trim, 0.042f * s, 0.026f * s, 8)
                .Moved(Rot(0f, 0f, -68f) * At(0.190f * s, 0.128f * s, -0.016f)),
            Cyl(MaterialSlot.Energy, 0.030f * s, 0.022f * s, 7)
                .Moved(Rot(0f, 0f, -24f) * At(0.280f * s, 0.220f * s, -0.010f)),
            Spike(MaterialSlot.Stone, 0.022f * s, 0.088f * s, 5)
                .Moved(Rot(0f, 0f, -62f) * At(0.270f * s, 0.190f * s, -0.010f)),
        ], Id, head);
    }

    private static void AttachAbominationWeapons(UnitBuild u, bool elite, bool champion)
    {
        // Massive corroded dark-iron Butcher Cleaver with pale bone spine & glowing blight edge (never a white paddle!).
        u.With(
            new RiftCleaver
            {
                Hand = "hand.R",
                Point = new Vector3(-0.24f, 0.94f, 0.18f),
                Face = ScreenPlane.Toward(u),
                EdgeSide = -1f,
                Length = champion ? 0.74f : elite ? 0.62f : 0.52f,
                Width = champion ? 0.24f : elite ? 0.21f : 0.18f,
                Blade = MaterialSlot.Gunmetal,
                Edge = champion ? MaterialSlot.Energy : MaterialSlot.Bone,
                Guard = MaterialSlot.Trim,
                Haft = MaterialSlot.Bone,
                Reinforced = elite,
                Blazing = champion,
            },
            new Gauntlets
            {
                Sides = Sides.Left, Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Bone,
                Size = champion ? 1.44f : elite ? 1.32f : 1.24f,
                Couter = MaterialSlot.Armor, ClosedCuff = true,
            });

        if (!elite) return;
        // Spiked bone-and-iron Ossuary Buckler on Elite/Champion left arm.
        float r = champion ? 0.31f : 0.26f;
        u.With(new RoundShield
        {
            Hand = "hand.L",
            Radius = r,
            Aim = new Vector3(0.84f, 0.08f, 0.54f),
            Board = MaterialSlot.Gunmetal,
            Metal = MaterialSlot.Bone,
            Seams = MaterialSlot.Trim,
        });
    }
}
