using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Brood Overmind (<c>enemy_brood_overmind</c>): a towering robed Swarm-Flux hive overmind on <c>Ual</c>.
/// Draped in ribbed dark-teal chitin robes beneath a flaring regal chitin shoulder mantle, crowned with a massive
/// translucent-cyan crystalline brain-crest cradled in chitin ribs above a shadowed insectoid visage with luminous
/// cyan eyes, crackling bio-electric arc tendrils radiating from behind the mantle, and twin psychic violet-cyan
/// flux orbs hovering above both raised palms. Elite expands the brain-crest with a pulsing violet core, adds an
/// armored chest cuirass and double-tier shoulder mantle, unfurls four crackling tendrils with lightning arcs, and
/// rings both held orbs; Champion raises a colossal sovereign crystalline brain-crown framed by soaring twin
/// bio-electric halo spires, a sweeping tattered cape, and six grand radiating arc tendrils.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBroodOvermind(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = SwarmFluxPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.96f * girth, 1.08f, "spine.001", "spine.002", "spine.003")
            .Bones(0.94f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.96f * girth, 1.08f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Scaled(1.18f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        OvermindPose(u);
        AttachOvermindHeadAndBrainCrest(u, elite, champion);
        AttachOvermindMantleAndRobes(u, elite, champion);
        AttachOvermindTendrilsAndOrbs(u, elite, champion);
        return u;
    }

    private static void OvermindPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { -1f, 1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 handAt = chest + ScreenPlane.Mirrored(u, side, 0.44f, -0.02f) + (ScreenPlane.Toward(u) * 0.24f);
            Limbs.Reach(u, arm, handAt, ScreenPlane.Mirrored(u, side, 0.42f, -0.62f));
            Hands.Curl(u, "hand" + arm, 42f);
        }
    }

    private static void AttachOvermindHeadAndBrainCrest(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.68f, 0f));
        Vector2[] jaw =
        [
            V(-0.12f, 0.04f), V(-0.08f, -0.08f), V(-0.03f, -0.14f),
            V(0.03f, -0.14f), V(0.08f, -0.08f), V(0.12f, 0.04f),
            V(0.10f, 0.12f), V(-0.10f, 0.12f),
        ];
        u.Rigid("head", Slab(MaterialSlot.Armor, 0.16f, 0.020f, jaw), head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.17f, 0.072f, 0.078f, 0.010f), At(0f, 0.022f, 0.078f) * head);
        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.024f, 0.122f), head);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.BroodVisorEyes(eyeAt, eyeNorm) with { Seat = Seat.On("head") });

        // Massive translucent-cyan crystalline brain-crest rising from the cranium, held in dark-teal chitin ribs.
        float s = champion ? 1.38f : elite ? 1.18f : 1f;
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.145f * s, 0.185f * s, 0.135f * s, 14, 9),
            At(0f, 0.22f + (0.04f * s), -0.01f) * head);
        Symmetry.Pair(u, "head", Ball(MaterialSlot.Energy, 0.105f * s, 0.135f * s, 0.110f * s, 12, 8),
            At(0.11f * s, 0.18f + (0.03f * s), -0.02f), head);

        // Chitin cradle ribs arching around the crystalline brain-crest.
        Vector3[] rib =
        [
            new(0.10f, 0.06f, 0.04f),
            new(0.20f * s, 0.20f * s, 0.02f),
            new(0.14f * s, 0.36f * s, 0f),
            new(0.04f * s, 0.42f * s, -0.01f),
        ];
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Plate, rib, [0.026f, 0.024f, 0.020f, 0.014f], 6), Id, head);

        if (elite)
        {
            u.Rigid("head", Ball(MaterialSlot.Crystal, 0.088f * s, 0.115f * s, 0.095f * s, 10, 7),
                At(0f, 0.24f + (0.04f * s), 0.065f * s) * head);
        }
        if (champion) AttachOvermindCrownSpires(u, head);
    }

    private static void AttachOvermindCrownSpires(UnitBuild u, Matrix4x4 head)
    {
        Matrix4x4 halo = At(0f, 0.24f, -0.08f) * head;
        u.Rigid("head", Faceted.Band(MaterialSlot.Crystal, 26, 90f, 0.29f, 0.34f, -0.018f, 0.018f),
            Rot(90f) * halo);
        Vector3[] spire = [new(0.22f, 0.04f, 0f), new(0.36f, 0.26f, 0f), new(0.28f, 0.48f, 0f)];
        Symmetry.Pair(u, "head", [
            Tube(MaterialSlot.Bone, spire, [0.032f, 0.026f, 0.012f], 6),
            Ball(MaterialSlot.Energy, 0.042f, 8).Moved(At(spire[^1])),
        ], Id, halo);
        u.Rigid("head", Spike(MaterialSlot.Energy, 0.064f, 0.22f, 5), At(0f, 0.29f, 0f) * halo);
    }

    private static void AttachOvermindMantleAndRobes(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Plate,
                Sash = MaterialSlot.Trim, Buckle = MaterialSlot.Crystal,
            },
            new HighCollar
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate,
                Height = champion ? 1.84f : elite ? 1.74f : 1.66f,
                Sweep = 160f, Flare = elite ? 1.28f : 1.14f, Width = 1.12f,
            });

        // Regal flared chitin shoulder mantle.
        AttachOvermindShoulderMantle(u, elite, champion);
    }

    private static void AttachOvermindShoulderMantle(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.44f, -0.02f);
        float ms = champion ? 1.42f : elite ? 1.22f : 1f;
        Shape wing = Slab(MaterialSlot.Armor, 0.056f, 0.012f,
            V(0.14f, -0.10f), V(0.44f * ms, 0.02f), V(0.50f * ms, 0.22f * ms),
            V(0.30f * ms, 0.18f * ms), V(0.14f, 0.06f));
        Shape edge = Tube(MaterialSlot.Plate,
            [new(0.16f, 0.06f, 0.02f), new(0.32f * ms, 0.16f * ms, 0.02f), new(0.48f * ms, 0.21f * ms, 0.02f)],
            [0.020f, 0.018f, 0.014f], 6);
        Symmetry.Pair(u, "spine.003", [wing, edge], Id, chest);

        // Chest bio-electric core plate.
        Matrix4x4 torso = Symmetry.ChestFrame(u, 1.28f, 0.02f, "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Armor, elite ? 0.32f : 0.26f, 0.28f, 0.22f, 0.022f), torso);
        u.Rigid("spine.002", Ball(MaterialSlot.Crystal, 0.072f, 0.108f, 0.062f, 10, 7),
            At(0f, 0.01f, 0.112f) * torso);

        if (champion)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Energy, Collar = false,
                Hem = 0.18f, Torn = true, Flare = 1.78f,
            });
        }
    }

    private static void AttachOvermindTendrilsAndOrbs(UnitBuild u, bool elite, bool champion)
    {
        float orbR = champion ? 0.102f : elite ? 0.084f : 0.068f;
        foreach (string hand in new[] { "hand.L", "hand.R" })
        {
            u.With(new PalmOrb
            {
                Hand = hand,
                Radius = orbR,
                Offset = new Vector3(0f, 0.110f, 0.092f),
                Material = MaterialSlot.Crystal,
                Ring = elite ? MaterialSlot.Energy : null,
            });
        }

        // Crackling bio-electric arc tendrils radiating symmetrically from behind the regal mantle.
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.34f, -0.12f);
        int pairs = champion ? 3 : elite ? 2 : 1;
        for (int k = 0; k < pairs; k++)
        {
            float dy = (k - ((pairs - 1) * 0.5f)) * 0.24f;
            float outX = 0.62f + (k * 0.10f);
            Vector3[] path =
            [
                new(0.14f, dy * 0.4f, 0f),
                new(0.38f, dy + 0.14f, -0.04f),
                new(outX, dy + 0.04f, -0.02f),
                new(outX + 0.14f, dy + 0.20f, 0.02f),
            ];
            MaterialSlot orb = k % 2 == 0 ? MaterialSlot.Energy : MaterialSlot.Crystal;
            Symmetry.Pair(u, "spine.003", [
                Tube(MaterialSlot.Trim, path, [0.032f, 0.026f, 0.020f, 0.012f], 6),
                Ball(orb, 0.040f, 8).Moved(At(path[^1])),
            ], Id, back);
        }
    }
}
