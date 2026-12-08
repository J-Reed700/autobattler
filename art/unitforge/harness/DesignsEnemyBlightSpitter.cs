using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Blight Spitter (<c>enemy_blight_spitter</c>): a feral hunched Ossuary chitin-and-bone plague stalker on
/// <c>Ual</c>. Features a low predatory stance, a horned bone-and-chitin skull visage with burning toxic eyes and
/// fanged mandibles, segmented dark chitin armor with exposed bone ribs, paired armored dorsal venom sacs slung
/// behind the shoulders, wicked curved bone stalker claws on the left hand, and a dripping organic bone-jawed
/// blight spitter gland-claw in the right hand. Elite broadens into layered bone shoulder carapace plates, swollen
/// ribbed flank venom pods with curved dorsal spines, swept skull horns, and a barbed acid spitter; Champion erupts
/// twin armored dorsal plague-vent stacks spewing toxic fire behind the shoulders, a triple-horned skull crest,
/// tattered necrotic shroud, and a blazing dripping corrosive spitter.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBlightSpitter(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = SpitterPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.04f * girth, 1.00f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, 1.38f, "shoulder.L", "shoulder.R")
            .Bones(1.08f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.10f * girth, 1.00f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Tilt("spine.001", 8f).Tilt("spine.002", 12f).Tilt("spine.003", 10f)
            .Scaled(1.02f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 34f, headOn: true);
        SpitterStancePose(u);
        AttachSpitterCarapace(u, elite, champion);
        AttachSpitterSkull(u, elite, champion);
        AttachSpitterDorsalPods(u, elite, champion);
        AttachSpitterWeapons(u, elite, champion);
        return u;
    }

    private static UnitBuild SpitterPalette(UnitBuild u) => u
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#24202c")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1b1824")))
        .Style(MaterialSlot.Armor, Dulled("#38584c", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#527462", 0.14f))
        .Style(MaterialSlot.Bone, TwoTone.Of("#e2d7b8", 0.11f, 0.05f))
        .Style(MaterialSlot.Trim, Dulled("#98804c", 0.14f))
        .Style(MaterialSlot.Gunmetal, Dulled("#2c3434", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#070a08")))
        .Style(MaterialSlot.Energy, Capped("#66ff40"))
        .Style(MaterialSlot.Lava, Ember("#ccff70"))
        .Glow(Rgb.FromHex("#66ff40"))
        .Backdropped(Rgb.FromHex("#102018"));

    private static void SpitterStancePose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 shR = Limbs.Head(u, "upper_arm.R"), shL = Limbs.Head(u, "upper_arm.L");
        // Predatory asymmetrical stalker stance: right arm braced forward-left with the organic blight spitter,
        // left arm crouched low-outward with wicked curved bone talons ready to swipe.
        Limbs.Reach(u, ".R", shR + ScreenPlane.Mirrored(u, -1f, 0.28f, -0.22f) + (toward * 0.34f),
            ScreenPlane.Mirrored(u, -1f, 0.56f, -0.52f));
        Limbs.Reach(u, ".L", shL + ScreenPlane.Mirrored(u, 1f, 0.30f, -0.32f) + (toward * 0.28f),
            ScreenPlane.Mirrored(u, 1f, 0.54f, -0.52f));
        Hands.Curl(u, "hand.L", 46f);
    }

    private static void AttachSpitterCarapace(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.14f, 0.86f), Radii = new(0.072f, 0.056f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Bone,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone, Knee = MaterialSlot.Bone,
                Pointed = true, Sabatons = elite ? 1.18f : 1.06f,
            });

        // Sculpted segmented chitin chest carapace with exposed pale bone ribcage & glowing acid sternum.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.24f, 0.08f);
        float w = elite ? 1.10f : 1f;
        u.Rigid("spine.003", Ball(MaterialSlot.Armor, 0.21f * w, 0.24f, 0.16f, 12, 7), chest);
        u.Rigid("spine.003", Box(MaterialSlot.Abyss, 0.15f, 0.21f, 0.06f, 0.01f), At(0f, 0f, 0.135f) * chest);
        u.Rigid("spine.003", Box(MaterialSlot.Energy, 0.044f, 0.14f, 0.045f, 0.01f), At(0f, 0f, 0.155f) * chest);
        foreach (float ry in new[] { 0.068f, 0f, -0.068f })
        {
            Vector3[] rib = [new(0.022f, ry, 0.165f), new(0.115f * w, ry + 0.012f, 0.135f), new(0.185f * w, ry - 0.015f, 0.03f)];
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, rib, [0.017f, 0.019f, 0.015f], 6), Id, chest);
        }

        AttachSpitterWaistAndShoulders(u, w, elite, champion);
    }

    private static void AttachSpitterWaistAndShoulders(UnitBuild u, float w, bool elite, bool champion)
    {
        // Narrow jagged chitin loin-tabard & bone waist-belt (replaces boxy shorts/diaper skirt).
        Matrix4x4 waist = Symmetry.ChestFrame(u, 0.96f, 0.11f, "hips");
        u.Rigid("hips", Box(MaterialSlot.Bone, 0.30f * w, 0.055f, 0.16f, 0.014f), waist);
        u.Rigid("hips", Ball(MaterialSlot.Energy, 0.038f, 8), At(0f, 0f, 0.082f) * waist);
        Vector2[] loin = [V(-0.12f, 0.01f), V(0.12f, 0.01f), V(0.15f, -0.26f), V(0.06f, -0.34f),
            V(0f, -0.42f), V(-0.06f, -0.34f), V(-0.15f, -0.26f)];
        u.Rigid("hips", Slab(MaterialSlot.Cloth, 0.048f, 0.008f, loin), Rot(-8f) * At(0f, -0.02f, 0.06f) * waist);
        Symmetry.Pair(u, "hips", Slab(MaterialSlot.Armor, 0.045f, 0.008f,
            V(0.10f, 0.01f), V(0.22f * w, -0.02f), V(0.25f * w, -0.22f), V(0.14f, -0.18f))
            .Moved(At(0f, -0.02f, 0.01f)), Id, waist);

        // Chitin shoulder domes + elite bone carapace flanges + champion torn necrotic shroud.
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.44f, 0.01f);
        float pSize = champion ? 1.18f : elite ? 1.08f : 0.88f;
        Symmetry.Pair(u, "spine.003", [
            Dome(MaterialSlot.Armor, 0.130f * pSize, 0.094f * pSize, seg: 12, lip: 0.018f),
            Cyl(MaterialSlot.Bone, 0.132f * pSize, 0.020f, 12).Moved(At(0f, -0.008f, 0f)),
        ], Rot(0f, 0f, -26f) * At(0.22f, 0.02f, 0f), sh);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Bone, 0.032f, champion ? 0.25f : 0.18f, 5)
                .Moved(Rot(-10f, 0f, -44f) * At(0.30f, 0.06f, 0f)), Id, sh);
        }
        if (champion)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Bone, Collar = false,
                Hem = 0.26f, Torn = true, Flare = 1.76f,
            });
        }
    }

    private static void AttachSpitterSkull(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.61f, 0.08f));
        u.Rigid("head", Ball(MaterialSlot.Armor, 0.148f, 0.140f, 0.160f, 12, 8), head);
        u.Rigid("head", Dome(MaterialSlot.Bone, 0.150f, 0.090f, seg: 12, lip: 0.014f), At(0f, 0.056f, -0.004f) * head);
        // High scowling bone brow crest positioned cleanly ABOVE the dark orbital visor so zero eye pixels clip.
        Vector2[] brow = [V(-0.148f, 0.020f), V(-0.105f, 0.092f), V(0f, 0.072f), V(0.105f, 0.092f), V(0.148f, 0.020f),
            V(0.055f, 0.034f), V(0f, 0.014f), V(-0.055f, 0.034f)];
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.11f, 0.012f, brow), At(0f, 0.064f, 0.058f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.205f, 0.072f, 0.095f, 0.008f), At(0f, 0.026f, 0.118f) * head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.028f, 0.168f), head);
        Vector3 eyeDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.Face("head", eyeAt, eyeDir, Faces.EnemyBlightSpitter(Vector3.Zero, "#66ff40", "#ecffd0").Marks[0].Draw);

        // Vicious tapered mandible jaw with glowing acid gullet and curved bone fangs.
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.120f, 0.084f, 0.092f, 0.010f), At(0f, -0.058f, 0.105f) * head);
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.034f, 0.028f, 0.034f, 8, 5), At(0f, -0.064f, 0.136f) * head);
        Symmetry.Pair(u, "head", [
            Spike(MaterialSlot.Bone, 0.022f, 0.088f, 4).Moved(Rot(142f, 0f, -14f) * At(0.054f, -0.020f, 0.146f)),
            Spike(MaterialSlot.Bone, 0.020f, 0.074f, 4).Moved(Rot(38f, 0f, 12f) * At(0.048f, -0.098f, 0.142f)),
        ], Id, head);

        if (elite)
        {
            Vector3[] horn = [new(0.085f, 0.105f, 0.01f), new(0.175f, 0.185f, -0.04f), new(0.20f, 0.31f, -0.06f)];
            Symmetry.Pair(u, "head", Tube(MaterialSlot.Bone, horn, [0.028f, 0.022f, 0.008f], 6), Id, head);
        }
        if (champion)
        {
            u.Rigid("head", Spike(MaterialSlot.Bone, 0.032f, 0.24f, 5).Moved(Rot(-14f)),
                At(0f, 0.140f, 0.035f) * head);
            Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, 0.024f, 0.18f, 5)
                .Moved(Rot(-8f, 0f, -54f) * At(0.13f, 0.06f, 0f)), Id, head);
        }
    }

    private static void AttachSpitterDorsalPods(UnitBuild u, bool elite, bool champion)
    {
        // Paired armored dorsal venom-sacs flanking the upper back/shoulders (clearly BACK carapace, NEVER a head afro!).
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.44f, -0.14f);
        float podR = champion ? 0.150f : elite ? 0.132f : 0.108f;
        Vector3 podAt = new(elite ? 0.30f : 0.25f, elite ? 0.11f : 0.07f, -0.05f);
        Symmetry.Pair(u, "spine.003", [
            Ball(MaterialSlot.Energy, podR * 0.90f, podR * 1.12f, podR * 0.84f, 10, 6).Moved(At(podAt)),
            Dome(MaterialSlot.Armor, podR * 1.04f, podR * 0.86f, seg: 10, lip: 0.014f)
                .Moved(Rot(-14f, 0f, -34f) * At(podAt + new Vector3(-0.02f, -0.025f, -0.015f))),
            Cyl(MaterialSlot.Bone, podR * 0.96f, 0.024f, 10)
                .Moved(Rot(0f, 0f, -34f) * At(podAt + new Vector3(-0.01f, -0.01f, 0f))),
        ], Id, back);

        if (!elite) return;
        // Elite adds curved diagonal bone spines arcing cleanly over each dorsal venom pod.
        Vector3[] ribArc = [new(0.14f, 0.02f, -0.02f), new(0.32f, 0.22f, -0.07f), new(0.42f, 0.34f, -0.06f)];
        Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, ribArc, [0.028f, 0.024f, 0.010f], 6), Id, back);

        if (!champion) return;
        // Champion erupts twin armored dorsal plague-vent stacks spewing glowing venom plumes behind the shoulders.
        Vector3 stackRoot = new(0.28f, 0.14f, -0.08f);
        Vector3 stackTop = new(0.44f, 0.48f, -0.10f);
        Symmetry.Pair(u, "spine.003", [
            Tube(MaterialSlot.Armor, [stackRoot, Vector3.Lerp(stackRoot, stackTop, 0.55f), stackTop],
                [0.068f, 0.058f, 0.064f], 8),
            Cyl(MaterialSlot.Bone, 0.070f, 0.032f, 8).Moved(Rot(0f, 0f, -24f) * At(stackTop)),
            Ball(MaterialSlot.Energy, 0.054f, 8).Moved(At(stackTop + new Vector3(0.02f, 0.02f, 0f))),
            Flame(MaterialSlot.Energy, stackTop + new Vector3(0.02f, 0.02f, 0f),
                new Vector3(0.32f, 1f, 0f), Vector3.UnitZ, 0.26f, 0.054f),
        ], Id, back);
    }

    private static void AttachSpitterWeapons(UnitBuild u, bool elite, bool champion)
    {
        // Left hand: three long razor-curved pale-bone stalker claws.
        int hIdx = u.Rig["hand.L"];
        Vector3 hOrigin = Vector3.Lerp(u.Rig.Head[hIdx], u.Rig.Tail[hIdx], 0.65f);
        Matrix4x4 clawF = LimbFrame.Square(u, "hand.L", hOrigin, ScreenPlane.Toward(u), Vector3.UnitY);
        float cLen = champion ? 0.30f : elite ? 0.24f : 0.19f;
        foreach (var (dx, dz, flare) in new[] { (-0.036f, 0.018f, -0.02f), (0f, 0.032f, 0.02f), (0.036f, 0.018f, 0.06f) })
        {
            Vector3[] claw = [new(dx, 0.01f, dz), new(dx + (flare * 0.5f), -cLen * 0.52f, dz + (cLen * 0.36f)),
                new(dx + flare, -cLen, dz + (cLen * 0.14f))];
            u.Rigid("hand.L", Tube(MaterialSlot.Bone, claw, [0.024f, 0.018f, 0.007f], 6), clawF);
        }

        AttachSpitterLobber(u, elite, champion);
    }

    private static void AttachSpitterLobber(UnitBuild u, bool elite, bool champion)
    {
        // Right hand: curved organic bone-jawed Blight Spitter / Acid Gland-Claw dripping toxic venom!
        Vector3 aim = Vector3.Normalize(ScreenPlane.Mirrored(u, -1f, 0.78f, 0.44f) + (ScreenPlane.Toward(u) * 0.34f));
        Matrix4x4 fist = Hands.Grip(u, "hand.R", aim);
        float len = champion ? 0.60f : elite ? 0.50f : 0.42f;
        float rad = champion ? 0.088f : elite ? 0.076f : 0.064f;
        // Organic bulbous chitin acid-sac body wrapped in curved bone mandible-prongs clamping a glowing venom core.
        u.Rigid("hand.R", Ball(MaterialSlot.Armor, rad * 1.15f, len * 0.44f, rad * 1.10f, 10, 7),
            At(0f, len * 0.26f, 0f) * fist);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, rad * 1.04f, len * 0.34f, rad * 0.96f, 10, 6),
            At(0f, len * 0.46f, rad * 0.22f) * fist);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3[] jaw = [new(s * rad * 0.65f, 0.04f, 0f), new(s * rad * 1.18f, len * 0.54f, 0.02f),
                new(s * rad * 0.52f, len * 0.96f, 0.01f)];
            u.Rigid("hand.R", Tube(MaterialSlot.Bone, jaw, [0.026f, 0.024f, 0.012f], 6), fist);
        }
        // Glowing dripping corrosive acid glob bursting from the bone spitter jaws.
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, rad * 0.92f, 10), At(0f, len * 0.92f, 0f) * fist);
        u.Rigid("hand.R", Tube(MaterialSlot.Energy,
            [new(0f, len * 0.88f, 0f), new(-0.03f, len * 0.88f - 0.10f, -0.06f)], [0.022f, 0.028f], 6), fist);
        if (elite)
        {
            u.Rigid("hand.R", Spike(MaterialSlot.Bone, 0.028f, 0.20f, 5).Moved(Rot(36f, 0f, 0f)),
                At(0f, len * 0.66f, rad * 0.82f) * fist);
        }
        if (champion)
        {
            u.Rigid("hand.R", Flame(MaterialSlot.Energy, new Vector3(0f, len * 0.96f, 0f),
                Vector3.UnitY, Vector3.UnitZ, 0.30f, 0.066f), fist);
        }
    }
}
