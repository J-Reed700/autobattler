using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Acid Stalker (<c>ossuary_acid_stalker</c>): a sinister crouched Abyssal Verdance venom arachnid / reef
/// scorpion-stalker on <see cref="SpiderRig"/> with six wide-planted articulated chitin legs, an armoured bone-plate
/// scorpion mask tucked under a jagged carapace hood with glowing lime predator eyes and bone chelicerae, twin
/// symmetrical forward pincer claws edged with lime venom, and a segmented bone-armoured tail arching high over its
/// back tipped with a glowing venom bulb and razor stinger. Elite layers bleached bone-shell carapace armour,
/// spiked shoulder plates, larger venom-edged pincers, swollen abdomen venom glands, and plated leg femurs;
/// champion erupts with giant serrated great-pincers, a wide flared bone-spiked dorsal shield crest, twin glowing
/// shoulder venom sacs, reinforced tail plates, and an oversized twin-barbed venom stinger arcing above its crown.
/// </summary>
public static partial class Designs
{
    private static LegPlan ScorpionLegs => new(
        [20f, 122f, -10f, 158f, -46f, 192f],
        Hip: V(0.24f, 0.34f),
        Knee: V(0.66f, 0.54f),
        Ankle: V(0.84f, 0.16f),
        Toe: V(0.90f, 0f));

    private static UnitBuild OssuaryAcidStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = OssuaryPalette(new UnitBuild(new SpiderRig(ScorpionLegs, 0.34f, 0.64f), UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Scaled(0.92f * tier.Size());
        u.With(new JointedLegs
        {
            Femur = elite ? 0.056f : 0.044f,
            Tibia = elite ? 0.036f : 0.030f,
            Slot = MaterialSlot.Gunmetal,
            Armour = elite ? MaterialSlot.Plate : null,
            Trim = elite ? MaterialSlot.Bone : null,
        });
        ScorpionBody(u, elite, king);
        ScorpionHead(u, elite, king);
        ScorpionPincers(u, elite, king);
        ScorpionTail(u, elite, king);
        if (king) ScorpionApex(u);
        return u;
    }

    private static void ScorpionBody(UnitBuild u, bool elite, bool king)
    {
        float g = king ? 1.18f : elite ? 1.10f : 1f;
        Vector3[] trunk = [new(0f, 0.36f, -0.44f), new(0f, 0.37f, -0.14f), new(0f, 0.38f, 0.16f),
            new(0f, 0.36f, 0.38f)];
        u.Rigid("body", Shape.Sweep(MaterialSlot.Hide, trunk, [0.15f * g, 0.25f * g, 0.26f * g, 0.18f * g],
            [0.11f * g, 0.16f * g, 0.17f * g, 0.12f * g], 12, Vector3.UnitY), Id);
        u.Rigid("body", Ball(MaterialSlot.Armor, 0.27f * g, 0.14f * g, 0.32f * g, 14, 8), At(0f, 0.42f, 0.04f));
        if (elite)
        {
            for (int k = 0; k < 4; k++)
            {
                float z = -0.28f + (k * 0.15f), w = (0.18f + (k * 0.032f)) * g, arch = (0.11f + (k * 0.014f)) * g;
                Vector2[] plate = [.. Enumerable.Range(0, 11).Select(i =>
                    V(w * MathF.Cos(MathF.PI * i / 10f), arch * MathF.Sin(MathF.PI * i / 10f)))];
                u.Rigid("body", Slab(MaterialSlot.Plate, 0.16f, 0.038f, plate), At(0f, 0.44f, z));
            }
            u.Pair("body", Ball(MaterialSlot.Energy, king ? 0.074f : 0.056f, 8),
                At(king ? 0.22f * g : 0.18f * g, king ? 0.45f : 0.43f, king ? -0.32f : -0.26f));
            Matrix4x4 shoulder = ViewerFrame.On(u, "body", new Vector3(0f, 0.39f, 0.16f));
            Symmetry.Pair(u, "body", Ball(MaterialSlot.Armor, 0.082f * g, 0.066f, 0.088f, 8, 5),
                At(0.28f * g, 0f, 0.02f), shoulder);
            Symmetry.Pair(u, "body", Spike(MaterialSlot.Bone, 0.030f, 0.21f, 5).Moved(Rot(0f, 0f, -76f)),
                At(0.30f * g, 0f, 0.03f), shoulder);
        }
    }

    private static void ScorpionHead(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "body", new Vector3(0f, 0.37f, 0.42f));
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.14f, 0.105f, 0.11f, 12, 7), frame);
        u.Rigid("body", Box(MaterialSlot.Abyss, 0.20f, 0.078f, 0.10f, 0.010f), At(0f, 0.005f, 0.085f) * frame);
        Vector2[] hood =
        [
            V(-0.18f, 0.036f), V(-0.12f, 0.14f), V(0f, 0.18f), V(0.12f, 0.14f), V(0.18f, 0.036f),
            V(0.10f, 0.050f), V(0f, 0.036f), V(-0.10f, 0.050f),
        ];
        u.Rigid("body", Slab(elite ? MaterialSlot.Plate : MaterialSlot.Armor, 0.12f, 0.016f, hood),
            At(0f, 0.02f, 0.04f) * frame);
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] chelicera =
            [
                new(side * 0.065f, -0.025f, 0.09f),
                new(side * 0.095f, -0.055f, 0.15f),
                new(side * 0.045f, -0.080f, 0.18f),
            ];
            u.Rigid("body", Tube(MaterialSlot.Bone, chelicera, [0.022f, 0.018f, 0.006f], 6), frame);
        }
        if (king)
        {
            u.Rigid("body", Spike(MaterialSlot.Bone, 0.026f, 0.16f, 5).Moved(Rot(-20f)),
                At(0f, 0.15f, 0.02f) * frame);
        }
        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.005f, 0.136f), frame);
        Vector3 eyeDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, frame));
        var eyes = Faces.Scorpion(Vector3.Zero);
        u.Face("body", eyeAt, eyeDir, eyes.Marks[0].Draw);
    }

    private static void ScorpionPincers(UnitBuild u, bool elite, bool king)
    {
        float s = king ? 1.38f : elite ? 1.15f : 0.86f;
        Matrix4x4 frame = ViewerFrame.On(u, "body", new Vector3(0f, 0.36f, 0.28f));
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 sh = new(side * 0.22f, -0.01f, 0.02f);
            Vector3 elbow = new(side * 0.44f * s, -0.03f, 0.16f * s);
            Vector3 wrist = new(side * 0.40f * s, 0.02f, 0.38f * s);
            u.Rigid("body", Tube(MaterialSlot.Gunmetal, [sh, elbow, wrist],
                [0.048f * s, 0.044f * s, 0.042f * s], 7), frame);
            u.Rigid("body", Ball(elite ? MaterialSlot.Plate : MaterialSlot.Armor, 0.056f * s, 8),
                At(elbow) * frame);
            if (elite)
            {
                u.Rigid("body", Box(MaterialSlot.Plate, 0.072f * s, 0.068f * s, 0.19f * s, 0.012f),
                    At(Vector3.Lerp(elbow, wrist, 0.55f)) * frame);
            }
            AttachOneClaw(u, frame, side, wrist, s, elite, king);
        }
    }

    private static void AttachOneClaw(
        UnitBuild u, Matrix4x4 frame, float side, Vector3 wrist, float s, bool elite, bool king)
    {
        Matrix4x4 at = Matrix4x4.CreateScale(side * s, s, s) * At(wrist) * frame;
        u.Rigid("body", Ball(elite ? MaterialSlot.Plate : MaterialSlot.Armor, 0.076f, 0.058f, 0.092f, 10, 6), at);
        Vector2[] outerJaw =
        [
            V(0.01f, -0.02f), V(0.11f, 0.04f), V(0.16f, 0.18f),
            V(0.09f, 0.34f), V(-0.04f, 0.40f), V(0.03f, 0.26f), V(0.04f, 0.10f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Bone, king ? 0.038f : 0.030f, 0.008f, outerJaw)
            .Moved(Rot(36f, 0f, -10f)), At(0.02f, 0.01f, 0.03f) * at);
        Vector2[] innerJaw =
        [
            V(-0.02f, -0.01f), V(-0.09f, 0.06f), V(-0.11f, 0.18f),
            V(-0.05f, 0.30f), V(-0.01f, 0.16f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Bone, 0.024f, 0.006f, innerJaw)
            .Moved(Rot(36f, 0f, 10f)), At(-0.02f, -0.01f, 0.03f) * at);
        Vector3[] venom = [new(0.01f, 0.06f, 0.024f), new(0.03f, 0.19f, 0.024f), new(-0.02f, 0.31f, 0.024f)];
        u.Rigid("body", Tube(MaterialSlot.Energy, venom,
            king ? [0.020f, 0.022f, 0.015f] : [0.015f, 0.017f, 0.012f], 6).Moved(Rot(36f, 0f, 0f)),
            At(0f, 0.01f, 0.03f) * at);
        if (!king) return;
        for (int k = 0; k < 3; k++)
        {
            u.Rigid("body", Spike(MaterialSlot.Bone, 0.018f, 0.075f, 4).Moved(Rot(14f, 0f, -55f)),
                At(0.08f + (k * 0.02f), 0.10f + (k * 0.09f), 0.06f + (k * 0.04f)) * at);
        }
    }

    private static void ScorpionTail(UnitBuild u, bool elite, bool king)
    {
        float h = king ? 1.46f : elite ? 1.24f : 1.02f;
        float fwd = king ? 0.44f : elite ? 0.34f : 0.26f;
        Vector3[] arc = new Curve(
            new(0f, 0.40f, -0.44f),
            new(0f, 0.72f * h, -0.70f),
            new(0f, 1.06f * h, -0.26f),
            new(0f, 0.96f * h, fwd)).Path(10);
        float thick = king ? 1.25f : elite ? 1.12f : 1f;
        float[] radii = [.. Enumerable.Range(0, arc.Length).Select(i =>
            float.Lerp(0.095f, 0.048f, i / (arc.Length - 1f)) * thick)];
        u.Rigid("body", Tube(MaterialSlot.Armor, arc, radii, 9), Id);
        MaterialSlot plateSlot = elite ? MaterialSlot.Plate : MaterialSlot.Trim;
        for (int k = 1; k < arc.Length - 1; k++)
        {
            u.Rigid("body", Ball(plateSlot, radii[k] * 1.18f, radii[k] * 1.10f, radii[k] * 1.22f, 8, 5), At(arc[k]));
        }
        Vector3 bulb = arc[^1];
        float bulbR = king ? 0.115f : elite ? 0.092f : 0.072f;
        u.Rigid("body", Ball(MaterialSlot.Energy, bulbR * 0.92f, bulbR * 0.96f, bulbR * 1.25f, 10, 6), At(bulb));
        u.Rigid("body", Ball(MaterialSlot.Plate, bulbR * 0.75f, bulbR * 0.55f, bulbR * 0.85f, 8, 5),
            At(bulb + new Vector3(0f, bulbR * 0.45f, -0.02f)));
        Vector3[] stinger =
        [
            bulb + new Vector3(0f, 0.01f, bulbR * 0.8f),
            bulb + new Vector3(0f, -0.04f, bulbR + 0.14f * thick),
            bulb + new Vector3(0f, -0.14f, bulbR + 0.24f * thick),
        ];
        u.Rigid("body", Tube(MaterialSlot.Bone, stinger, [0.032f * thick, 0.018f * thick, 0.004f], 6), Id);
        if (king)
        {
            u.Pair("body", Spike(MaterialSlot.Bone, 0.020f, 0.13f, 4).Moved(Rot(112f, 0f, -22f)),
                At(bulb + new Vector3(0.035f, -0.02f, bulbR * 0.9f)));
        }
    }

    private static void ScorpionApex(UnitBuild u)
    {
        Matrix4x4 crest = ViewerFrame.On(u, "body", new Vector3(0f, 0.46f, 0.10f), behind: 0.06f);
        Vector2[] wing =
        [
            V(0.08f, -0.06f), V(0.38f, 0.02f), V(0.56f, 0.24f),
            V(0.44f, 0.36f), V(0.20f, 0.22f), V(0.08f, 0.08f),
        ];
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Plate, 0.034f, 0.008f, wing), Id, crest);
        Symmetry.Pair(u, "body", Spike(MaterialSlot.Bone, 0.032f, 0.26f, 5).Moved(Rot(0f, 0f, -44f)),
            At(0.36f, 0.18f, 0f), crest);
        Symmetry.Pair(u, "body", Spike(MaterialSlot.Bone, 0.028f, 0.20f, 5).Moved(Rot(0f, 0f, -68f)),
            At(0.28f, 0.04f, 0f), crest);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Armor, 0.090f, 0.078f, 0.072f, 8, 5),
            At(0.27f, 0.14f, 0.045f), crest);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Energy, 0.086f, 10), At(0.27f, 0.15f, 0.105f), crest);
    }
}
