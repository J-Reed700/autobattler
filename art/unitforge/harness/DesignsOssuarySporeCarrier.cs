using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Spore-Sac Carrier (<c>ossuary_spore_carrier</c>): a hovering Ossuary man-o'-war gas-float on
/// <see cref="FloatRig"/> built in <see cref="ViewerFrame"/> with <see cref="Symmetry.Pair"/> for crisp
/// bilateral symmetry. A bloated horizontal dark-plum gas sac houses a tall ribbed bioluminescent venom core
/// and bone-rimmed flanking spiracle vent pores along its lower flanks, topped by a ragged mauve crenellated
/// sail fin crest and trailing a dense symmetrical curtain of purple-and-lime stinging tentacles beneath.
/// Elite brackets the gas sac in curved bleached-bone rib-cage armor arches and a streamlined shell mantle,
/// raises a taller dual-ridged sail crest with glowing venom nodes, and thickens the stinger curtain; Champion
/// crowns the float with a towering blazing sail-fin haloed in glowing lime spines, twin large symmetric
/// glowing bomblet spore sacs suspended in bone cradles on its left and right flanks, and glowing vent
/// conduits linking the core to the bomblet pods.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SporeSacCarrier(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        const float hover = 0.76f, coreY = 1.06f;
        float sacScale = champion ? 1.14f : elite ? 1.06f : 1f;
        float top = champion ? 1.92f : 1.56f;
        var u = OssuaryPalette(new UnitBuild(new FloatRig(hover, 1.38f, top), UnitFaction.Ossuary))
            .Standing("Idle", 0f)
            .Style(MaterialSlot.Cloth, TwoTone.Of("#4a3552", 0.08f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#5d485c", 0.08f, 0.03f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e6dcc0", 0.11f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#d8ccb0", 0.10f, 0.04f))
            .Style(MaterialSlot.Crystal, Ember("#5ca832"))
            .Scaled(0.85f * tier.Size());

        Matrix4x4 frame = ViewerFrame.On(u, "body", new Vector3(0f, coreY, 0f));
        CarrierGasFloatAndVents(u, frame, sacScale, champion);
        CarrierSailCrest(u, frame, sacScale, elite, champion);
        CarrierStingerCurtain(u, frame, sacScale, elite, champion);
        if (elite) CarrierRibCageArmor(u, frame, sacScale, champion);
        if (champion) CarrierBombletSacs(u, frame, sacScale);
        return u;
    }

    private static void CarrierGasFloatAndVents(UnitBuild u, Matrix4x4 frame, float s, bool champion)
    {
        // Bloated elongated dark-plum gas sac + darker ventral keel.
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.52f * s, 0.26f * s, 0.27f * s, 18, 10), frame);
        u.Rigid("body", Ball(MaterialSlot.Cloth, 0.44f * s, 0.17f * s, 0.23f * s, 14, 8),
            At(0f, -0.10f * s, 0.01f) * frame);

        // Tall central bioluminescent venom chamber partitioned by plum ribs (reads as bladder glow, not a face).
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.125f * s, 0.175f * s, 0.065f, 12, 8),
            At(0f, 0f, 0.23f * s) * frame);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Hide, 0.022f, 0.19f * s, 0.05f, 8, 5),
            At(0.052f * s, 0f, 0.242f * s), frame);

        // Staggered bone-rimmed spiracle vent pores along the lower lateral flanks.
        foreach (var (vx, vy, vz, vr) in new[]
            { (0.24f, -0.04f, 0.21f, 0.046f), (0.37f, -0.07f, 0.15f, 0.040f) })
        {
            Vector3 at = new(vx * s, vy * s, vz * s);
            Symmetry.Pair(u, "body", Ball(MaterialSlot.Bone, vr, vr, 0.032f, 10, 6), At(at), frame);
            Symmetry.Pair(u, "body", Ball(MaterialSlot.Energy, vr * 0.62f, vr * 0.62f, 0.040f, 8, 5),
                At(at + new Vector3(0f, 0f, 0.008f)), frame);
        }

        if (!champion) return;

        // T3 glowing vent conduits linking the central venom core to the flank spiracles and bomblet cradles.
        Vector3[] conduit =
        [
            new(0.10f * s, -0.02f, 0.24f * s),
            new(0.24f * s, -0.04f, 0.22f * s),
            new(0.37f * s, -0.07f, 0.16f * s),
            new(0.49f * s, -0.07f, 0.08f * s),
        ];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Energy, conduit, [0.022f, 0.019f, 0.018f, 0.016f], 6), Id, frame);
    }

    private static void CarrierSailCrest(UnitBuild u, Matrix4x4 frame, float s, bool elite, bool champion)
    {
        float h = champion ? 1.44f : elite ? 1.22f : 1f;
        // Symmetrical ragged crenellated mauve sail fin crest arching across the top spine.
        Vector2[] sail =
        [
            V(-0.44f * s, 0.16f * s), V(-0.37f * s, 0.35f * h), V(-0.29f * s, 0.27f * h),
            V(-0.20f * s, 0.45f * h), V(-0.11f * s, 0.33f * h), V(0f, 0.51f * h),
            V(0.11f * s, 0.33f * h), V(0.20f * s, 0.45f * h), V(0.29f * s, 0.27f * h),
            V(0.37f * s, 0.35f * h), V(0.44f * s, 0.16f * s), V(0f, 0.12f * s),
        ];
        u.Rigid("body", Slab(MaterialSlot.Trim, 0.046f, 0.010f, sail), At(0f, 0f, -0.02f) * frame);

        if (!elite) return;

        // T2 streamlined bone dorsal keel ridge along the sail base + second inner mauve ridge.
        Vector2[] keel =
        [
            V(-0.36f * s, 0.16f * s), V(-0.18f * s, 0.26f * h), V(0f, 0.28f * h),
            V(0.18f * s, 0.26f * h), V(0.36f * s, 0.16f * s), V(0f, 0.12f * s),
        ];
        u.Rigid("body", Slab(MaterialSlot.Bone, 0.058f, 0.010f, keel), At(0f, 0f, 0.02f) * frame);

        if (!champion)
        {
            u.Rigid("body", Ball(MaterialSlot.Energy, 0.036f, 8), At(0f, 0.51f * h, -0.02f) * frame);
            Symmetry.Pair(u, "body", Ball(MaterialSlot.Energy, 0.032f, 8),
                At(0.20f * s, 0.45f * h, -0.02f), frame);
            return;
        }

        CarrierCrownSail(u, frame, s);
    }

    private static void CarrierCrownSail(UnitBuild u, Matrix4x4 frame, float s)
    {
        Vector2[] crownSail =
        [
            V(-0.34f * s, 0.24f * s), V(-0.23f * s, 0.58f), V(-0.11f * s, 0.46f), V(0f, 0.72f),
            V(0.11f * s, 0.46f), V(0.23f * s, 0.58f), V(0.34f * s, 0.24f * s),
        ];
        u.Rigid("crown", Slab(MaterialSlot.Trim, 0.042f, 0.009f, crownSail), At(0f, 0.02f, -0.03f) * frame);
        foreach (var (sx, sy, tx, ty) in new[]
            { (0.14f, 0.46f, 0.24f, 0.72f), (0.28f, 0.36f, 0.42f, 0.58f) })
        {
            Symmetry.Pair(u, "crown", Tube(MaterialSlot.Bone,
                [new(sx * s, sy, -0.03f), new(tx * s, ty, -0.03f)], [0.028f, 0.015f], 6), Id, frame);
            Symmetry.Pair(u, "crown", Ball(MaterialSlot.Energy, 0.038f, 8),
                At(tx * s, ty, -0.03f), frame);
        }
        u.Rigid("crown", Tube(MaterialSlot.Bone,
            [new(0f, 0.56f, -0.03f), new(0f, 0.82f, -0.03f)], [0.032f, 0.016f], 7), frame);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.044f, 8), At(0f, 0.82f, -0.03f) * frame);
    }

    private static void CarrierStingerCurtain(UnitBuild u, Matrix4x4 frame, float s, bool elite, bool champion)
    {
        float thick = champion ? 1.24f : elite ? 1.14f : 1f;
        float drop = champion ? 1.12f : elite ? 1.05f : 1f;
        (float X, float Len, float Curl, float Z)[] pairs =
        [
            (0.08f, 0.66f, 0.04f, 0.03f),
            (0.19f, 0.60f, 0.07f, -0.01f),
            (0.30f, 0.52f, 0.09f, 0.02f),
            (0.40f, 0.42f, 0.10f, -0.02f),
        ];
        foreach (var (x, len, curl, z) in pairs)
        {
            float rx = x * s, l = len * drop;
            Vector3[] path =
            [
                new(rx, -0.14f * s, z),
                new(rx + (curl * 0.4f), -0.14f - (l * 0.36f), z + 0.02f),
                new(rx - (curl * 0.3f), -0.14f - (l * 0.72f), z - 0.01f),
                new(rx + (curl * 0.8f), -0.14f - l, z + 0.01f),
            ];
            float r0 = 0.042f * thick, r1 = 0.022f * thick;
            Symmetry.Pair(u, "body", Tube(MaterialSlot.Trim, path,
                [r0, r0 * 0.84f, r0 * 0.68f, r1], 7), Id, frame);
            Symmetry.Pair(u, "body", Ball(MaterialSlot.Energy, r1 * 1.45f, 8), At(path[^1]), frame);

            if (elite && x >= 0.29f)
            {
                // Crisp outer bone barbs cleanly proud on outer tentacles (zero concentric tube z-fighting).
                Symmetry.Pair(u, "body", Spike(MaterialSlot.Bone, 0.022f, 0.065f, 4)
                    .Moved(Rot(0f, 0f, -110f)), At(path[1] + new Vector3(0.02f, 0f, 0f)), frame);
            }
        }
    }

    private static void CarrierRibCageArmor(UnitBuild u, Matrix4x4 frame, float s, bool champion)
    {
        // T2/T3 curved bleached-bone rib-cage armor plates bracketing the bloated gas sac flanks.
        foreach (float x in new[] { 0.14f, 0.29f })
        {
            Vector3[] rib =
            [
                new(x * s, 0.25f * s, 0.04f),
                new((x + 0.05f) * s, 0.13f * s, 0.22f * s),
                new((x + 0.06f) * s, -0.07f * s, 0.22f * s),
                new(x * s, -0.22f * s, 0.08f),
            ];
            Symmetry.Pair(u, "body", Tube(MaterialSlot.Plate, rib,
                [0.032f, 0.044f, 0.044f, 0.028f], 7), Id, frame);
        }

        // Sleek swept carapace flank-fins hugging the outer curvature (streamlined, not boxy ears).
        Vector3[] flankArmor =
        [
            new(0.42f * s, 0.16f * s, 0.04f),
            new(0.53f * s, 0.06f * s, 0.06f),
            new(0.49f * s, -0.10f * s, 0.04f),
        ];
        Symmetry.Pair(u, "body", Tube(champion ? MaterialSlot.Plate : MaterialSlot.Armor, flankArmor,
            [0.044f, 0.060f, 0.042f], 8), Id, frame);
    }

    private static void CarrierBombletSacs(UnitBuild u, Matrix4x4 frame, float s)
    {
        // T3 twin large symmetric glowing bomblet spore sacs suspended in bone cradles on left/right flanks.
        Vector3 sacAt = new(0.57f * s, -0.22f * s, 0.03f);
        Vector3[] strut =
        [
            new(0.44f * s, -0.04f, 0.02f),
            new(0.56f * s, -0.07f, 0.03f),
            new(0.57f * s, -0.14f * s, 0.03f),
        ];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Bone, strut, [0.036f, 0.032f, 0.028f], 7), Id, frame);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Energy, 0.108f, 0.130f, 0.108f, 12, 7), At(sacAt), frame);

        // Curved bone cradle basket embracing the bottom & outer curve of each bomblet spore sac.
        Vector3[] cradle =
        [
            sacAt + new Vector3(-0.08f, 0.02f, 0.04f),
            sacAt + new Vector3(0f, -0.130f, 0.05f),
            sacAt + new Vector3(0.098f, 0.01f, 0.03f),
        ];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Bone, cradle, [0.028f, 0.036f, 0.028f], 7), Id, frame);
    }
}
