using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Chitin Brood Queen (<c>boss_chitin_brood_queen</c>): a terrifying v8 Hive Matriarch boss on <see cref="SpiderRig"/>.
/// Six thick articulated jagged chitin-and-bone legs carry a heavily plated insectoid queen thorax with a glowing
/// bone-ribbed brood heart and a segmented dark-chitin armored brood-abdomen pulsed with toxic-emerald egg-veins and
/// tipped by a venomous stinger. Menacing spiked raptorial scythe-forelimbs flank a fierce horned insectoid queen skull
/// with glowing eyes and curved serrated mandibles, backed by a sweeping multi-layered veined bio-wing carapace fan.
/// Escalates dramatically across Standard, Elite, and Champion into an apocalyptic Hive Matriarch with dual/triple
/// veined wing tiers, giant venom-edged great-scythes, twin glowing hive-vent pods, and a towering swept chitin-and-bone
/// sovereign horn crest.
/// </summary>
public static partial class Designs
{
    private static LegPlan BroodQueenLegs(float span) => new(
        [14f, 134f, -14f, 166f, -46f, 198f],
        Hip: V(0.30f * span, 0.54f),
        Knee: V(0.76f * span, 0.84f),
        Ankle: V(0.94f * span, 0.28f),
        Toe: V(0.88f * span, 0f));

    private static UnitBuild BossChitinBroodQueen(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float span = champion ? 1.12f : elite ? 1.06f : 1f;
        var rig = new SpiderRig(BroodQueenLegs(span), hub: 0.54f, top: 1.72f);
        var u = StyleBroodQueen(new UnitBuild(rig, UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-14f)
            .Scaled(1.46f * tier.Size());

        AttachBroodQueenLegs(u, elite, champion);
        AttachBroodQueenThorax(u, elite, champion);
        AttachBroodQueenAbdomen(u, elite, champion);
        AttachBroodQueenBioWings(u, elite, champion);
        AttachBroodQueenScytheArms(u, elite, champion);
        AttachBroodQueenHeadAndHorns(u, elite, champion);
        return u;
    }

    private static UnitBuild StyleBroodQueen(UnitBuild u)
    {
        var venomRamp = new RampStyle(2, 0.22f, 0.08f, 6f, 1.22f);
        var limeRamp = new RampStyle(2, 0.14f, 0.06f, 4f, 1.15f);
        return u
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#08060d")))
            .Style(MaterialSlot.Hide, TwoTone.Of("#23182a", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#422f4d", 0.10f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#7e5288", 0.10f, 0.05f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#194d38", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#bfb49a", 0.09f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#efe5c8", 0.10f, 0.04f))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#36cc28"), venomRamp), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#88ff42"), limeRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#6eff38"))
            .Backdropped(Rgb.FromHex("#091c14"));
    }

    private static void AttachBroodQueenLegs(UnitBuild u, bool elite, bool champion)
    {
        float fR = champion ? 0.096f : elite ? 0.088f : 0.078f;
        float tR = champion ? 0.068f : elite ? 0.062f : 0.054f;
        u.With(new JointedLegs
        {
            Femur = fR,
            Tibia = tR,
            Slot = MaterialSlot.Hide,
            Armour = MaterialSlot.Armor,
            Trim = MaterialSlot.Bone,
        });
        for (int k = 1; k <= 6; k++)
        {
            string thigh = LegBones.Thigh(k), shin = LegBones.Shin(k), foot = LegBones.Foot(k);
            Vector3 hip = u.Rig.Head[u.Rig[thigh]];
            Vector3 knee = u.Rig.Head[u.Rig[shin]];
            Vector3 ankle = u.Rig.Head[u.Rig[foot]];
            Vector3 midThigh = Vector3.Lerp(hip, knee, 0.52f);
            Vector3 midShin = Vector3.Lerp(knee, ankle, 0.42f);

            u.Rigid(shin, Ball(MaterialSlot.Armor, fR * 1.24f, fR * 1.18f, fR * 1.24f, 8, 5), At(knee));
            u.Rigid(shin, Spike(MaterialSlot.Bone, fR * 0.54f, elite ? 0.24f : 0.17f, 5),
                At(knee + new Vector3(0f, fR * 0.65f, 0f)));
            u.Rigid(thigh, Tube(MaterialSlot.Armor, [Vector3.Lerp(hip, knee, 0.2f), midThigh, knee],
                [fR * 1.20f, fR * 1.32f, fR * 1.10f], 7), Id);
            if (!elite) continue;
            u.Rigid(shin, Tube(MaterialSlot.Armor, [knee, midShin, Vector3.Lerp(knee, ankle, 0.72f)],
                [tR * 1.42f, tR * 1.30f, tR * 1.04f], 7), Id);
            if (!champion) continue;
            u.Rigid(shin, Spike(MaterialSlot.Bone, tR * 0.56f, 0.18f, 5).Moved(Rot(0f, 0f, k % 2 == 0 ? 52f : -52f)),
                At(midShin));
        }
    }

    private static void AttachBroodQueenThorax(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.16f : elite ? 1.08f : 1f;
        Matrix4x4 body = ViewerFrame.On(u, "body", Vector3.Zero);

        Vector3[] spine =
        [
            new(0f, 0.48f, 0.02f), new(0f, 0.76f, 0.05f),
            new(0f, 1.06f, 0.10f), new(0f, 1.34f, 0.16f),
        ];
        u.Rigid("body", Shape.Sweep(MaterialSlot.Hide, spine,
            [0.32f * g, 0.25f * g, 0.30f * g, 0.22f * g],
            [0.26f * g, 0.22f * g, 0.25f * g, 0.18f * g], 14, Vector3.UnitZ), body);

        Vector2[] breastplate =
        [
            V(-0.28f * g, 1.00f), V(-0.34f * g, 1.24f), V(-0.18f * g, 1.36f),
            V(0.18f * g, 1.36f), V(0.34f * g, 1.24f), V(0.28f * g, 1.00f), V(0f, 0.90f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Armor, 0.16f * g, 0.022f, breastplate), At(0f, 0f, 0.24f * g) * body);
        u.Rigid("body", Ball(MaterialSlot.Abyss, 0.15f * g, 0.18f * g, 0.10f, 12, 6), At(0f, 1.14f, 0.30f * g) * body);
        u.Rigid("body", Ball(MaterialSlot.Crystal, 0.11f * g, 0.14f * g, 0.09f, 10, 6), At(0f, 1.14f, 0.33f * g) * body);
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.068f * g, 0.090f * g, 0.08f, 10, 6), At(0f, 1.15f, 0.36f * g) * body);

        for (int k = 0; k < 2; k++)
        {
            float y = 1.22f - (k * 0.14f);
            Vector3[] rib = [new(0.05f * g, y - 0.03f, 0.38f * g), new(0.22f * g, y, 0.32f * g), new(0.30f * g, y + 0.04f, 0.16f * g)];
            Symmetry.Pair(u, "body", Tube(MaterialSlot.Bone, rib, [0.026f, 0.030f, 0.024f], 6), Id, body);
        }

        Vector2[] pauldron = [V(0.18f * g, 1.22f), V(0.46f * g, 1.26f), V(0.54f * g, 1.48f * g), V(0.32f * g, 1.44f), V(0.18f * g, 1.36f)];
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Armor, 0.18f, 0.018f, pauldron).Moved(At(0f, 0f, 0.14f)),
            Spike(MaterialSlot.Bone, 0.038f * g, (elite ? 0.28f : 0.18f) * g, 5)
                .Moved(Rot(0f, 0f, -38f) * At(0.44f * g, 1.44f, 0.14f)),
        ], Id, body);
    }

    private static void AttachBroodQueenAbdomen(UnitBuild u, bool elite, bool champion)
    {
        float m = champion ? 1.18f : elite ? 1.09f : 1f;
        // Heavy armored dark-chitin segmented brood-abdomen curving out back-right with glowing emerald inter-segment seams!
        Matrix4x4 rear = Rot(0f, -36f, 0f) * ViewerFrame.On(u, "body", Vector3.Zero);
        Vector3[] segPath =
        [
            new(0f, 0.64f, -0.18f), new(0f, 0.80f, -0.56f * m),
            new(0f, 1.04f, -0.90f * m), new(0f, 1.26f, -1.10f * m),
        ];
        u.Rigid("body", Shape.Sweep(MaterialSlot.Crystal, segPath,
            [0.20f * m, 0.34f * m, 0.30f * m, 0.14f * m],
            [0.18f * m, 0.32f * m, 0.28f * m, 0.12f * m], 14, Vector3.UnitY), rear);

        // Alternating dark-chitin overlapping tergite plates + bone dorsal ridges leaving glowing emerald brood veins visible!
        for (int k = 0; k < 4; k++)
        {
            float t = 0.16f + (k * 0.24f);
            Vector3 p = Vector3.Lerp(segPath[0], segPath[3], t);
            float w = (k == 1 ? 0.37f : k == 2 ? 0.33f : 0.26f) * m;
            float h = (k == 1 ? 0.22f : 0.19f) * m;
            Vector2[] tergite = [V(-w, 0.02f), V(-w * 0.80f, h * 0.88f), V(0f, h), V(w * 0.80f, h * 0.88f), V(w, 0.02f), V(0f, 0.08f)];
            u.Rigid("body", Slab(MaterialSlot.Hide, 0.15f * m, 0.022f, tergite),
                Rot(28f, 0f, 0f) * At(p + new Vector3(0f, 0.08f * m, 0f)) * rear);
            u.Rigid("body", Spike(MaterialSlot.Bone, 0.036f * m, (elite ? 0.22f : 0.15f) * m, 5),
                Rot(-26f, 0f, 0f) * At(p + new Vector3(0f, h + 0.06f, 0f)) * rear);
        }

        Vector3 tip = segPath[^1];
        u.Rigid("body", Spike(MaterialSlot.Armor, 0.11f * m, 0.30f * m, 7).Moved(Rot(-52f)), At(tip) * rear);
        u.Rigid("body", Spike(MaterialSlot.Bone, 0.050f * m, 0.20f * m, 5).Moved(Rot(-66f)),
            At(tip + new Vector3(0f, 0.16f * m, -0.18f * m)) * rear);

        if (!elite) return;
        Symmetry.Pair(u, "body", [
            Ball(MaterialSlot.Armor, 0.13f * m, 0.13f * m, 0.14f * m, 9, 5).Moved(At(0.32f * m, 0.96f, -0.72f * m)),
            Ball(MaterialSlot.Energy, 0.095f * m, 9).Moved(At(0.36f * m, 1.00f, -0.68f * m)),
        ], Id, rear);
    }

    private static void AttachBroodQueenBioWings(UnitBuild u, bool elite, bool champion)
    {
        // Broad, dramatic multi-layered veined insectoid bio-wing carapace fan in ViewerFrame!
        Matrix4x4 back = ViewerFrame.On(u, "body", new Vector3(0f, 1.28f, 0.02f), behind: 0.12f);
        float s = champion ? 1.22f : elite ? 1.12f : 1f;

        // Primary sweeping broad emerald-teal bio-wing pair with curved chitin spar & glowing vein ribs!
        AttachOneBioWing(u, back, s, (0.06f, 0.86f, 0.78f, 0.50f), MaterialSlot.Cloth, elite);

        if (elite)
        {
            // Secondary lower swept wing pair fanning wide below the primary pair!
            AttachOneBioWing(u, At(0f, -0.16f, -0.04f) * back, s * 0.88f, (-0.08f, 0.84f, 0.24f, 0.08f),
                MaterialSlot.Armor, champion);
        }
        if (!champion) return;

        // Champion towering royal upper wing-crests + thick unbroken emerald hive-halo behind the wings!
        AttachOneBioWing(u, At(0f, 0.14f, -0.06f) * back, s * 0.92f, (0.18f, 0.64f, 0.92f, 0.74f),
            MaterialSlot.Cloth, true);
        u.Rigid("body", Torus.Of(MaterialSlot.Energy, 0.72f, 0.038f, 28, 7).Moved(Rot(90f)),
            At(0f, 0.34f, -0.12f) * back);
    }

    private static void AttachOneBioWing(
        UnitBuild u, Matrix4x4 back, float s, (float Y0, float Reach, float TopY, float MidY) dim, MaterialSlot membrane, bool veined)
    {
        var (y0, reach, topY, midY) = dim;
        Vector2[] web =
        [
            V(0.14f, y0), V(reach * 0.56f * s, (midY + 0.06f) * s), V(reach * s, topY * s),
            V(reach * 0.88f * s, (topY - 0.36f) * s), V(reach * 0.46f * s, (midY - 0.34f) * s), V(0.14f, y0 - 0.22f),
        ];
        Vector3[] leadingSpar = [new(0.14f, y0, 0.02f), new(reach * 0.56f * s, (midY + 0.06f) * s, 0.03f), new(reach * s, topY * s, 0.02f)];
        Vector3[] innerVein = [new(0.18f, y0 - 0.06f, 0.026f), new(reach * 0.54f * s, (midY - 0.10f) * s, 0.032f), new(reach * 0.86f * s, (topY - 0.30f) * s, 0.026f)];

        Symmetry.Pair(u, "body", [
            Slab(membrane, 0.040f, 0.008f, web),
            Tube(MaterialSlot.Armor, leadingSpar, [0.052f, 0.044f, 0.028f], 7),
            Tube(veined ? MaterialSlot.Crystal : MaterialSlot.Trim, innerVein, [0.030f, 0.028f, 0.022f], 6),
            Spike(MaterialSlot.Bone, 0.032f, 0.20f * s, 5).Moved(Rot(0f, 0f, -44f) * At(leadingSpar[^1])),
        ], Id, back);
    }

    private static void AttachBroodQueenScytheArms(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 pivot = ViewerFrame.On(u, "body", new Vector3(0f, 1.24f, 0.18f));
        float s = champion ? 1.22f : elite ? 1.11f : 1f;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 sh = new(side * 0.26f, 0.02f, 0.02f);
            Vector3 elbow = new(side * 0.58f * s, 0.06f * s, 0.10f);
            Vector3 wrist = new(side * 0.78f * s, 0.18f * s, 0.22f);

            u.Rigid("body", Ball(MaterialSlot.Armor, 0.095f * s, 9), At(sh) * pivot);
            u.Rigid("body", Tube(MaterialSlot.Hide, [sh, elbow, wrist],
                [0.072f * s, 0.066f * s, 0.056f * s], 8), pivot);
            u.Rigid("body", Ball(MaterialSlot.Armor, 0.078f * s, 8), At(elbow) * pivot);
            u.Rigid("body", Spike(MaterialSlot.Bone, 0.034f * s, 0.20f * s, 5)
                .Moved(Rot(0f, 0f, -side * 140f) * At(elbow + new Vector3(0f, -0.04f, 0f))), pivot);

            Matrix4x4 bladeAt = Matrix4x4.CreateScale(side * s, s, s) * At(wrist) * pivot;
            Vector2[] spine = [V(-0.04f, 0.08f), V(0.24f, 0.04f), V(0.42f, -0.22f), V(0.28f, -0.56f), V(0.18f, -0.32f), V(0.04f, -0.08f)];
            Vector2[] venomEdge = [V(0.08f, -0.02f), V(0.30f, -0.18f), V(0.32f, -0.58f), V(0.16f, -0.34f), V(0.02f, -0.10f)];
            u.Rigid("body", Slab(MaterialSlot.Armor, 0.046f, 0.010f, spine), bladeAt);
            u.Rigid("body", Slab(MaterialSlot.Energy, 0.034f, 0.006f, venomEdge), At(0f, 0f, 0.012f) * bladeAt);
            if (elite)
            {
                u.Rigid("body", Spike(MaterialSlot.Bone, 0.032f, 0.22f, 5).Moved(Rot(0f, 0f, -24f)),
                    At(0.18f, 0.06f, 0f) * bladeAt);
            }
            if (champion)
            {
                u.Rigid("body", Spike(MaterialSlot.Energy, 0.030f, 0.24f, 5).Moved(Rot(0f, 0f, -152f)),
                    At(0.24f, -0.24f, 0.01f) * bladeAt);
            }
        }
    }

    private static void AttachBroodQueenHeadAndHorns(UnitBuild u, bool elite, bool champion)
    {
        float s = champion ? 1.16f : elite ? 1.08f : 1f;
        Matrix4x4 head = ViewerFrame.On(u, "body", new Vector3(0f, 1.54f, 0.24f));

        Vector2[] cranium =
        [
            V(-0.22f * s, 0.06f * s), V(-0.16f * s, 0.19f * s), V(0f, 0.23f * s),
            V(0.16f * s, 0.19f * s), V(0.22f * s, 0.06f * s), V(0.13f * s, -0.08f * s),
            V(0.06f * s, -0.15f * s), V(-0.06f * s, -0.15f * s), V(-0.13f * s, -0.08f * s),
        ];
        u.Rigid("body", Slab(MaterialSlot.Armor, 0.20f * s, 0.024f, cranium), head);
        u.Rigid("body", Box(MaterialSlot.Abyss, 0.28f * s, 0.082f * s, 0.11f * s, 0.010f),
            At(0f, 0.056f * s, 0.09f * s) * head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.058f * s, 0.148f * s), head);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.BroodQueenEyes(eyeAt, eyeNorm) with { Seat = Seat.On("body") });

        u.Rigid("body", Box(MaterialSlot.Abyss, 0.16f * s, 0.11f * s, 0.12f * s, 0.010f),
            At(0f, -0.072f * s, 0.085f * s) * head);
        Vector3[] mandible =
        [
            new(0.11f * s, -0.03f * s, 0.07f * s),
            new(0.22f * s, -0.09f * s, 0.16f * s),
            new(0.10f * s, -0.18f * s, 0.20f * s),
        ];
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Bone, mandible, [0.038f * s, 0.030f * s, 0.010f], 7),
            Ball(MaterialSlot.Energy, 0.026f * s, 6).Moved(At(mandible[^1])),
        ], Id, head);

        AttachBroodQueenRoyalCrest(u, head, s, elite, champion);
    }

    private static void AttachBroodQueenRoyalCrest(
        UnitBuild u, Matrix4x4 head, float s, bool elite, bool champion)
    {
        // Regal outward-sweeping chitin-and-bone matriarch queen horns curving boldly into a crown silhouette!
        float h = champion ? 1.32f : elite ? 1.16f : 1f;
        Vector3[] mainHorn = new Curve(
            new(0.12f * s, 0.16f * s, 0.02f),
            new(0.28f * h, 0.26f * h, 0.01f),
            new(0.46f * h, 0.42f * h, -0.02f),
            new(0.54f * h, 0.60f * h, -0.04f)).Path(7);
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Trim, mainHorn, [0.062f, 0.056f, 0.048f, 0.040f, 0.032f, 0.022f, 0.012f], 7),
            Tube(MaterialSlot.Bone, mainHorn[4..], [0.034f, 0.024f, 0.012f], 6),
        ], Id, head);

        Vector2[] browPlate =
        [
            V(-0.19f * s, 0.15f * s), V(-0.13f * s, 0.29f * s),
            V(0f, (0.38f + (champion ? 0.18f : elite ? 0.09f : 0f)) * s),
            V(0.13f * s, 0.29f * s), V(0.19f * s, 0.15f * s),
        ];
        u.Rigid("body", Slab(MaterialSlot.Armor, 0.08f, 0.014f, browPlate), At(0f, 0f, 0.04f) * head);
        u.Rigid("body", Ball(MaterialSlot.Energy, (champion ? 0.070f : elite ? 0.054f : 0.042f) * s, 9),
            At(0f, 0.25f * s, 0.085f * s) * head);

        if (!elite) return;
        Vector3[] lowerHorn = [new(0.18f * s, 0.08f * s, 0f), new(0.36f * h, 0.12f * h, -0.02f), new(0.48f * h, 0.20f * h, -0.04f)];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Bone, lowerHorn, [0.038f, 0.028f, 0.012f], 6), Id, head);
    }
}
