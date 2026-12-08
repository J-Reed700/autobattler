using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Morthos, The Ossuary Sovereign (<c>morthos_ossuary_sovereign</c>): a tall, commanding skeletal undead monarch in
/// richly layered dark obsidian-violet royal velvet robes with a crimson-gold stole, a gilded bone-ribbed cuirass
/// cradling a glowing emerald and amethyst phylactery core, a sculpted horned skull-sovereign helm under an ornate
/// bone-and-gold crown, a tall gilded Ossuary Sceptre/Reaper-Staff in the right hand, and a conjured necromantic
/// phylactery orb in the raised left hand. Elite expands into flared gilded gothic shoulder spires, a sweeping royal
/// velvet cape, a high collar, swept arched sovereign horns, a ringed phylactery orb, and a glowing razor crescent
/// reaper-sceptre; Champion ascends with an imperial horned crown, an open gilded-bone and soulfire sovereign halo,
/// arched skeletal mantle ribs, billowing twin-panel royal cloak, blazing amethyst-emerald phylactery flames, and a
/// colossal gilded arch-sceptre.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MorthosOssuarySovereign(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = SovereignPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Idle_Loop", 0.3f)
            .Body(["head", "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"],
                ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.98f * girth, 1.06f, "spine.001", "spine.002", "spine.003")
            .Bones(1.00f * girth, 1.05f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.26f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 10f, headOn: true);
        u.Lifted(u.Lift + 0.05f);
        SovereignRoyalPose(u);
        AttachSovereignRobesAndCuirass(u, elite, king);
        AttachSovereignSkullAndCrown(u, elite, king);
        AttachSovereignMantleAndHalo(u, elite, king);
        AttachSovereignSceptre(u, elite, king);
        AttachSovereignPhylacteryOrb(u, elite, king);
        return u;
    }

    private static UnitBuild SovereignPalette(UnitBuild u)
    {
        var emeraldRamp = new RampStyle(4, 0.28f, 0.07f, 6f, 1.25f);
        var violetRamp = new RampStyle(4, 0.26f, 0.06f, 6f, 1.25f);
        return u
            .Style(MaterialSlot.Cloth, TwoTone.Of("#241436", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#581e42", 0.11f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#3e2b58", 0.11f, 0.05f))
            .Style(MaterialSlot.Gunmetal, Dulled("#2a2634", 0.10f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#ebe0c6", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#ccc0a2", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, Dulled("#d6aa42", 0.12f))
            .Style(MaterialSlot.Gold, Dulled("#e8bc50", 0.12f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#08060e")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#24f0a4"), emeraldRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#a852ff"), violetRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#24f0a4"))
            .Backdropped(Rgb.FromHex("#120920"));
    }

    private static void SovereignRoyalPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 shR = Limbs.Head(u, "upper_arm.R"), shL = Limbs.Head(u, "upper_arm.L");
        // Commanding regal stance: right hand holds the tall Ossuary Sceptre upright on screen-left;
        // left hand rises gracefully outward on screen-right conjuring the glowing phylactery orb.
        Limbs.Reach(u, ".R", shR + ScreenPlane.Mirrored(u, -1f, 0.32f, -0.22f) + (toward * 0.22f),
            ScreenPlane.Mirrored(u, -1f, 0.44f, -0.74f));
        Limbs.Reach(u, ".L", shL + ScreenPlane.Mirrored(u, 1f, 0.36f, -0.06f) + (toward * 0.26f),
            ScreenPlane.Mirrored(u, 1f, 0.46f, -0.66f));
        Hands.Curl(u, "hand.L", 40f);
    }

    private static void AttachSovereignRobesAndCuirass(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold,
                Sash = MaterialSlot.Armor, Buckle = MaterialSlot.Gold, Sleeves = Sides.None,
            },
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.16f, 0.86f), Radii = new(0.066f, 0.052f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Gold,
            });

        // Sculpted gilded bone-ribbed royal cuirass cradling a glowing emerald-amethyst phylactery core.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.25f, 0.135f);
        u.Rigid("spine.003", Box(MaterialSlot.Abyss, 0.20f, 0.27f, 0.06f, 0.014f), chest);
        u.Rigid("spine.003", Ball(MaterialSlot.Crystal, elite ? 0.064f : 0.050f, 0.095f, 0.045f, 10, 6),
            At(0f, 0.01f, 0.020f) * chest);
        u.Rigid("spine.003", Ball(MaterialSlot.Energy, elite ? 0.044f : 0.032f, 0.072f, 0.042f, 10, 6),
            At(0f, 0.01f, 0.032f) * chest);
        u.Rigid("spine.003", Box(MaterialSlot.Gold, 0.028f, 0.26f, 0.032f, 0.006f), At(0f, 0f, 0.042f) * chest);
        foreach (float ry in new[] { 0.082f, 0f, -0.082f })
        {
            Vector3[] rib = [new(0.016f, ry, 0.046f), new(0.096f, ry + 0.014f, 0.034f), new(0.155f, ry - 0.014f, -0.020f)];
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, rib, [0.016f, 0.018f, 0.014f], 6), Id, chest);
        }
        // Rich royal crimson-plum gold-bordered stole draping cleanly in front of the obsidian robe.
        Matrix4x4 waist = Symmetry.ChestFrame(u, 1.00f, 0.155f, "hips");
        u.Rigid("hips", Ball(MaterialSlot.Energy, 0.036f, 8), At(0f, 0.01f, 0.025f) * waist);
        Vector2[] stole = [V(-0.082f, 0f), V(0.082f, 0f), V(0.125f, -0.78f), V(0f, -0.84f), V(-0.125f, -0.78f)];
        Vector2[] goldBorder = [V(-0.094f, 0f), V(0.094f, 0f), V(0.138f, -0.79f), V(0f, -0.86f), V(-0.138f, -0.79f)];
        u.Rigid("hips", Slab(MaterialSlot.Gold, 0.022f, 0.004f, goldBorder), Rot(-8f) * At(0f, -0.02f, 0.018f) * waist);
        u.Rigid("hips", Slab(MaterialSlot.Hide, 0.028f, 0.005f, stole), Rot(-8f) * At(0f, -0.02f, 0.024f) * waist);
    }

    private static void AttachSovereignSkullAndCrown(UnitBuild u, bool elite, bool king)
    {
        // Sculpted regal Ossuary Lich Skull-Helm with scowling gilded brow & vibrant emerald sovereign eyes.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.69f, 0.03f));
        u.Rigid("head", Ball(MaterialSlot.Bone, 0.122f, 0.130f, 0.130f, 12, 8), At(0f, 0.032f, -0.004f) * head);
        Vector2[] brow = [V(-0.126f, 0.020f), V(-0.090f, 0.082f), V(0f, 0.064f), V(0.090f, 0.082f), V(0.126f, 0.020f),
            V(0.048f, 0.032f), V(0f, 0.010f), V(-0.048f, 0.032f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.098f, 0.010f, brow), At(0f, 0.052f, 0.056f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.172f, 0.062f, 0.088f, 0.008f), At(0f, 0.018f, 0.104f) * head);
        Symmetry.Pair(u, "head", Ball(MaterialSlot.Bone, 0.048f, 0.034f, 0.062f, 8, 5)
            .Moved(At(0.078f, -0.026f, 0.084f)), Id, head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.020f, 0.150f), head);
        Vector3 eyeDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.Face("head", eyeAt, eyeDir, Faces.ExpVisorEyes(Vector3.Zero, "#1af59e", "#6effcc").Marks[0].Draw);

        // Regal bone maxilla, dark stern mouth-slit & gilded chin-gorget.
        u.Rigid("head", Box(MaterialSlot.Bone, 0.102f, 0.026f, 0.076f, 0.006f), At(0f, -0.028f, 0.098f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.088f, 0.026f, 0.068f, 0.006f), At(0f, -0.052f, 0.094f) * head);
        Vector2[] jaw = [V(-0.064f, -0.060f), V(0.064f, -0.060f), V(0.044f, -0.104f), V(0f, -0.118f), V(-0.044f, -0.104f)];
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.066f, 0.008f, jaw), At(0f, 0f, 0.096f) * head);
        u.Rigid("head", Box(MaterialSlot.Gold, 0.074f, 0.022f, 0.052f, 0.006f), At(0f, -0.104f, 0.100f) * head);

        AttachSovereignCrownAndHorns(u, head, elite, king);
    }

    private static void AttachSovereignCrownAndHorns(UnitBuild u, Matrix4x4 head, bool elite, bool king)
    {
        // Grand ornate bone-and-gold Sovereign Crown & sweeping arched lich horns escalating across tiers!
        float ch = king ? 0.28f : elite ? 0.21f : 0.14f;
        float cw = king ? 1.24f : elite ? 1.12f : 1.00f;
        u.Rigid("head", Torus.Of(MaterialSlot.Gold, 0.124f, 0.018f, 16, 6), At(0f, 0.118f, 0.01f) * head);
        Vector2[] crown = [V(-0.125f * cw, 0f), V(-0.165f * cw, ch * 0.72f), V(-0.070f * cw, ch * 0.36f),
            V(0f, ch), V(0.070f * cw, ch * 0.36f), V(0.165f * cw, ch * 0.72f), V(0.125f * cw, 0f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.044f, 0.008f, crown), At(0f, 0.118f, 0.028f) * head);
        if (king)
        {
            u.Rigid("head", Ball(MaterialSlot.Energy, 0.036f, 9), At(0f, 0.195f, 0.052f) * head);
        }

        float hs = king ? 1.38f : elite ? 1.06f : 0.72f;
        Vector3[] horn = new Curve(
            new(0.095f, 0.105f, 0f), new(0.18f * hs, 0.15f * hs, -0.02f),
            new(0.25f * hs, 0.27f * hs, -0.04f), new(0.19f * hs, 0.40f * hs, -0.01f)).Path(6);
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Bone, horn,
            [0.028f, 0.024f, 0.020f, 0.016f, 0.011f, 0.006f], 6), Id, head);
    }

    private static void AttachSovereignMantleAndHalo(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.45f, 0.01f);
        float pSize = king ? 1.24f : elite ? 1.12f : 0.94f;
        Symmetry.Pair(u, "spine.003", [
            Dome(MaterialSlot.Armor, 0.126f * pSize, 0.088f * pSize, seg: 14, lip: 0.018f),
            Cyl(MaterialSlot.Gold, 0.130f * pSize, 0.020f, 14).Moved(At(0f, -0.008f, 0f)),
        ], Rot(0f, 0f, -20f) * At(0.21f, 0.03f, 0.01f), sh);

        if (!elite) return;
        float ws = king ? 1.24f : 1.04f;
        Vector2[] spire = [V(0.16f, -0.02f), V(0.38f * ws, 0.04f), V(0.46f * ws, 0.26f * ws),
            V(0.28f * ws, 0.16f * ws), V(0.16f, 0.08f)];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.056f, 0.010f, spire),
            Slab(MaterialSlot.Gold, 0.062f, 0.008f, V(0.30f * ws, 0.04f), V(0.46f * ws, 0.27f * ws),
                V(0.34f * ws, 0.18f * ws), V(0.24f * ws, 0.06f)),
        ], Id, sh);
        u.With(
            new HighCollar
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Height = king ? 1.65f : 1.59f, Flare = 1.20f, Sweep = 170f,
            },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                Hem = king ? 0.14f : 0.26f, Torn = true, Flare = king ? 2.08f : 1.78f,
                Panels = king ? 2 : 1,
            });

        if (king) AttachSovereignChampionHalo(u);
    }

    private static void AttachSovereignChampionHalo(UnitBuild u)
    {
        // Champion: clean open gilded-bone & soulfire Sovereign Halo + symmetrical low skeletal wing-ribs!
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.46f, -0.14f);
        foreach (var (y0, spread, height) in new[] { (-0.02f, 0.56f, 0.34f), (-0.12f, 0.60f, 0.16f) })
        {
            Vector3[] arch = new Curve(
                new(0.18f, y0, 0f), new(spread * 0.78f, y0 + (height * 0.44f), -0.04f),
                new(spread, y0 + (height * 0.88f), -0.02f), new(spread * 0.74f, y0 + height, 0.02f)).Path(6);
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, arch,
                [0.030f, 0.026f, 0.022f, 0.018f, 0.013f, 0.007f], 6), Id, back);
        }

        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.82f, 0f), behind: 0.20f);
        const float R = 0.34f;
        u.Rigid("head", Torus.Of(MaterialSlot.Gold, R, 0.022f, 24, 6).Moved(Rot(90f)), halo);
        u.Rigid("head", Torus.Of(MaterialSlot.Energy, R * 0.84f, 0.016f, 22, 6).Moved(Rot(90f)), At(0f, 0f, -0.01f) * halo);
        for (int k = 0; k < 7; k++)
        {
            float deg = -84f + (k * 28f);
            float rad = deg * MathF.PI / 180f;
            float len = k % 2 == 0 ? 0.16f : 0.11f;
            MaterialSlot slot = k % 2 == 0 ? MaterialSlot.Gold : MaterialSlot.Crystal;
            Vector3 p = new(R * MathF.Sin(rad), R * MathF.Cos(rad), 0f);
            u.Rigid("head", Spike(slot, 0.022f, len, 5).Moved(Rot(0f, 0f, -deg) * At(p)), halo);
        }
    }

    private static void AttachSovereignSceptre(UnitBuild u, bool elite, bool king)
    {
        // Tall upright gilded Ossuary Sceptre / Reaper-Staff standing cleanly to screen-left.
        Vector3 aim = Vector3.Normalize(ScreenPlane.Mirrored(u, -1f, 0.08f, 0.99f) + (ScreenPlane.Toward(u) * 0.06f));
        Matrix4x4 fist = Hands.Grip(u, "hand.R", aim);
        float topY = king ? 0.86f : elite ? 0.78f : 0.70f;
        float[] ys = [-1.02f, -0.07f, -0.05f, 0.05f, 0.07f, topY];
        float[] rs = [0.022f, 0.024f, 0.015f, 0.015f, 0.026f, 0.030f];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);
        foreach (float by in new[] { -0.64f, -0.24f, 0.24f, topY - 0.12f })
        {
            u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.034f, 0.052f, 10), At(0f, by, 0f) * fist);
        }
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.028f, 0.16f, 5).Moved(Rot(180f)), At(0f, -1.02f, 0f) * fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.R", Vector3.Transform(new Vector3(0f, topY, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachSovereignSceptreHead(u, head, elite, king);
    }

    private static void AttachSovereignSceptreHead(UnitBuild u, Matrix4x4 head, bool elite, bool king)
    {
        // Ornate gilded Phylactery Cage cradling a blazing emerald soul-gem + razor curved crescent reaper blade!
        float r = king ? 0.122f : elite ? 0.106f : 0.088f;
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, r * 1.24f, 0.022f, 18, 6).Moved(Rot(90f)), At(0f, r * 1.1f, 0f) * head);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, r * 0.86f, 10), At(0f, r * 1.1f, 0.01f) * head);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.028f, king ? 0.24f : 0.17f, 5), At(0f, r * 2.25f, 0f) * head);

        // Sleek swept crescent scythe blade (smooth curved bone spine + glowing emerald inner cutting edge).
        float reach = king ? 0.56f : elite ? 0.46f : 0.34f;
        float drop = king ? 0.52f : elite ? 0.42f : 0.30f;
        Vector3[] spine = new Curve(
            new(-0.04f, r * 1.55f, 0f), new(-reach * 0.52f, r * 1.85f, 0f),
            new(-reach, r * 0.85f, 0f), new(-reach * 0.72f, r * 1.10f - drop, 0f)).Path(8);
        u.Rigid("hand.R", Tube(MaterialSlot.Bone, spine,
            [0.046f, 0.054f, 0.056f, 0.050f, 0.042f, 0.030f, 0.018f, 0.006f], 7, 0.42f, Vector3.UnitZ), head);
        if (elite)
        {
            Vector3[] edge = new Curve(
                new(-0.10f, r * 1.20f, 0f), new(-reach * 0.50f, r * 1.38f, 0f),
                new(-reach * 0.82f, r * 0.65f, 0f), new(-reach * 0.70f, r * 1.06f - drop, 0f)).Path(7);
            u.Rigid("hand.R", Tube(MaterialSlot.Energy, edge,
                [0.018f, 0.022f, 0.022f, 0.020f, 0.016f, 0.012f, 0.006f], 6, 0.5f, Vector3.UnitZ), head);
            u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.026f, 0.22f, 5).Moved(Rot(0f, 0f, -48f)),
                At(r * 0.95f, r * 1.35f, 0f) * head);
        }
        if (king)
        {
            u.Rigid("hand.R", Ball(MaterialSlot.Crystal, 0.048f, 8), At(0f, r * 3.10f, 0.01f) * head);
        }
    }

    private static void AttachSovereignPhylacteryOrb(UnitBuild u, bool elite, bool king)
    {
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        Vector3 wrist = StanceSpace.Posed(u, "hand.L", u.Rig.Head[u.Rig["hand.L"]]);
        Vector3 palm = wrist + (across * 0.045f) + new Vector3(0f, 0.02f, 0f) + (toward * 0.03f);
        Matrix4x4 world = new(
            across.X, across.Y, across.Z, 0f, 0f, 1f, 0f, 0f,
            toward.X, toward.Y, toward.Z, 0f, palm.X, palm.Y, palm.Z, 1f);
        Matrix4x4 frame = StanceSpace.Unposed(u, "hand.L", world);

        float r = king ? 0.115f : elite ? 0.098f : 0.082f;
        u.Rigid("hand.L", Ball(MaterialSlot.Crystal, r, 12), At(0f, r * 0.65f, 0f) * frame);
        u.Rigid("hand.L", Ball(MaterialSlot.Energy, r * 0.64f, 10), At(0f, r * 0.65f, r * 0.42f) * frame);
        u.Rigid("hand.L", Flame(MaterialSlot.Energy, new Vector3(0f, r * 0.98f, 0f),
            new Vector3(0.14f, 1f, 0f), Vector3.UnitZ, king ? 0.34f : elite ? 0.24f : 0.15f, 0.058f), frame);
        if (elite)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Gold, r * 1.38f, 0.018f, 18, 6).Moved(Rot(70f, 0f, 24f)),
                At(0f, r * 0.65f, 0f) * frame);
        }
        if (king)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Gold, r * 1.48f, 0.016f, 18, 6).Moved(Rot(70f, 0f, -26f)),
                At(0f, r * 0.65f, 0f) * frame);
            u.Rigid("hand.L", Flame(MaterialSlot.Crystal, new Vector3(0.038f, r * 0.94f, 0.01f),
                new Vector3(0.28f, 1f, 0f), Vector3.UnitZ, 0.28f, 0.054f), frame);
        }
    }
}
