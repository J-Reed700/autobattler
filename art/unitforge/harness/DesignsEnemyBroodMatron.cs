using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Brood Matron (<c>enemy_brood_matron</c>): a wide armored Swarm-Flux brood-mother bulwark on
/// <see cref="InsectRig"/>. Features a broad fortress-like layered dark-teal chitin carapace over six heavy splayed
/// legs, a cluster of pulsing glowing violet egg-sacs nestled across her back in ribbed chitin cradles, heavy armored
/// crushing fore-claws tipped with electric-cyan inner edges, and a protective flared chitin brow crest shielding
/// fierce luminous cyan eyes. Elite widens the armored buckler-flanks, adds two more dorsal violet egg-sacs, armors
/// the legs, heightens the protective fan-crest, and enlarges the serrated fore-claws; Champion raises a towering
/// royal chitin crest-shield crowned by twin cyan bio-electric arc horns over a massive multi-cluster violet brood
/// dome bridged by crackling cyan lightning and colossal siege-claws.
/// </summary>
public static partial class Designs
{
    private static InsectPlan BroodMatronPlan => new()
    {
        Height = 0.30f,
        Tail = -0.76f,
        Waist = -0.16f,
        Chest = 0.26f,
        Neck = 0.48f,
        Snout = 0.70f,
        Span = 0.28f,
        Pairs = [(0.32f, 24f), (0.04f, 0f), (-0.24f, -24f)],
        Knee = V(0.40f, 0.34f),
        Ankle = V(0.58f, 0.10f),
        Toe = V(0.64f, 0f),
        Brow = new Vector3(0.12f, 0.38f, 0.60f),
        Feeler = new Vector3(0.18f, 0.50f, 0.72f),
    };

    private static UnitBuild EnemyBroodMatron(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var u = SwarmFluxPalette(new UnitBuild(new InsectRig(BroodMatronPlan), UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-22f)
            .Scaled(0.92f * tier.Size());

        u.With(new JointedLegs
        {
            Femur = elite ? 0.068f : 0.056f,
            Tibia = elite ? 0.046f : 0.038f,
            Slot = MaterialSlot.Gunmetal,
            Armour = elite ? MaterialSlot.Armor : null,
            Trim = elite ? MaterialSlot.Plate : null,
        });
        AttachBroodMatronCarapace(u, elite, champion);
        AttachBroodMatronEggSacs(u, elite, champion);
        AttachBroodMatronHeadAndClaws(u, elite, champion);
        return u;
    }

    private static void AttachBroodMatronCarapace(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.18f : elite ? 1.10f : 1f;
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.38f * g, 0.20f * g, 0.52f, 16, 8), At(0f, 0.30f, -0.04f));
        u.Rigid("abdomen", Ball(MaterialSlot.Hide, 0.36f * g, 0.22f * g, 0.38f, 14, 8), At(0f, 0.32f, -0.44f));

        // Broad layered fortress carapace arches.
        (string Bone, float Z, float W, float Arch, float Len)[] shells =
        [
            ("abdomen", -0.40f, 0.40f * g, 0.22f * g, 0.30f),
            ("body", -0.04f, 0.46f * g, 0.25f * g, 0.32f),
            ("chest", 0.30f, 0.48f * g, 0.26f * g, 0.30f),
        ];
        foreach (var (bone, z, w, arch, len) in shells)
        {
            Vector2[] plate =
            [
                V(-w, 0f), V(-w * 0.80f, arch * 0.84f), V(0f, arch),
                V(w * 0.80f, arch * 0.84f), V(w, 0f), V(w * 0.66f, 0.03f),
                V(0f, 0.05f), V(-w * 0.66f, 0.03f),
            ];
            u.Rigid(bone, Slab(MaterialSlot.Armor, len, 0.032f, plate), At(0f, 0.31f, z));
            u.Rigid(bone, Box(MaterialSlot.Plate, w * 1.48f, 0.052f, len * 0.36f, 0.012f),
                At(0f, 0.31f + (arch * 0.74f), z - (len * 0.34f)));
        }

        if (!elite) return;
        // Flared lateral armored buckler-wings on chest & flanks.
        Vector2[] flank = [V(0.28f, -0.02f), V(0.62f * g, -0.04f), V(0.56f * g, 0.18f), V(0.24f, 0.20f)];
        u.Pair("chest", Slab(MaterialSlot.Plate, 0.34f, 0.022f, flank).Moved(Rot(0f, -12f, 0f)),
            At(0.06f, 0.32f, 0.26f));
        u.Pair("chest", Spike(MaterialSlot.Bone, 0.038f, 0.24f * g, 5).Moved(Rot(18f, 0f, -52f)),
            At(0.48f * g, 0.42f, 0.28f));
    }

    private static void AttachBroodMatronEggSacs(UnitBuild u, bool elite, bool champion)
    {
        float m = champion ? 1.24f : elite ? 1.12f : 1f;
        // Central cluster of pulsing violet egg-sacs nestled on the dorsal carapace.
        u.Rigid("abdomen", Ball(MaterialSlot.Crystal, 0.18f * m, 0.17f * m, 0.20f * m, 12, 8),
            At(0f, 0.56f, -0.40f));
        u.Pair("abdomen", Ball(MaterialSlot.Crystal, 0.14f * m, 0.13f * m, 0.15f * m, 10, 6),
            At(0.21f * m, 0.50f, -0.44f));

        // Dark chitin cradle ribs hugging the dorsal sacs.
        u.Pair("abdomen", Tube(MaterialSlot.Hide,
            [new(0.28f * m, 0.38f, -0.42f), new(0.24f * m, 0.56f, -0.42f), new(0.08f, 0.66f, -0.38f)],
            [0.034f, 0.030f, 0.022f], 7), Id);

        if (elite)
        {
            u.Pair("body", Ball(MaterialSlot.Crystal, 0.13f * m, 0.12f * m, 0.14f * m, 10, 6),
                At(0.24f * m, 0.54f, -0.10f));
            u.Rigid("body", Ball(MaterialSlot.Energy, 0.095f * m, 0.095f * m, 0.10f * m, 10, 6),
                At(0f, 0.62f, -0.16f));
        }

        if (!champion) return;
        // Champion towering violet brood-hive apex dome + crackling cyan arc horns bridging the cluster.
        u.Rigid("abdomen", Ball(MaterialSlot.Crystal, 0.17f, 0.19f, 0.17f, 12, 8), At(0f, 0.74f, -0.38f));
        Vector3[] horn = [new(0.24f, 0.54f, -0.26f), new(0.42f, 0.78f, -0.28f), new(0.44f, 0.96f, -0.30f)];
        u.Pair("body", Tube(MaterialSlot.Plate, horn, [0.042f, 0.034f, 0.022f], 7), Id);
        u.Pair("body", Ball(MaterialSlot.Energy, 0.054f, 8), At(horn[^1]));

        Vector3 top = horn[^1];
        Vector3[] arc =
        [
            new(-top.X, top.Y, top.Z), new(-0.14f, top.Y + 0.14f, top.Z),
            new(0.14f, top.Y - 0.04f, top.Z), new(top.X, top.Y, top.Z),
        ];
        u.Rigid("body", Tube(MaterialSlot.Energy, arc, [0.018f, 0.030f, 0.030f, 0.018f], 6), Id);
    }

    private static void AttachBroodMatronHeadAndClaws(UnitBuild u, bool elite, bool champion)
    {
        // Armored head with tall protective chitin crest shielding the dark eye recess.
        u.Rigid("head", Box(MaterialSlot.Hide, 0.38f, 0.22f, 0.24f, 0.026f), At(0f, 0.30f, 0.56f));
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.31f, 0.145f, 0.16f, 0.010f), At(0f, 0.285f, 0.62f));
        u.With(Faces.BroodInsectEyes(new Vector3(0f, 0.315f, 0.706f)) with { Seat = Seat.On("head") });

        float ch = champion ? 0.42f : elite ? 0.30f : 0.20f;
        float cw = champion ? 0.42f : elite ? 0.35f : 0.29f;
        Vector2[] crest =
        [
            V(-cw, 0f), V(-cw * 0.86f, ch * 0.78f), V(-cw * 0.34f, ch * 0.68f), V(0f, ch),
            V(cw * 0.34f, ch * 0.68f), V(cw * 0.86f, ch * 0.78f), V(cw, 0f),
            V(cw * 0.48f, -0.02f), V(0f, -0.04f), V(-cw * 0.48f, -0.02f),
        ];
        u.Rigid("head", Slab(MaterialSlot.Plate, 0.12f, 0.022f, crest), Rot(-18f) * At(0f, 0.38f, 0.58f));
        if (elite)
        {
            u.Pair("head", Spike(MaterialSlot.Bone, 0.044f, champion ? 0.28f : 0.20f, 5)
                .Moved(Rot(18f, 0f, -28f)), At(0.22f, 0.50f, 0.56f));
        }
        AttachBroodMatronClaws(u, elite, champion);
    }

    private static void AttachBroodMatronClaws(UnitBuild u, bool elite, bool champion)
    {
        // Heavy bulwark fore-claws projecting forward-outward as armored chitin shield-pincers.
        float reach = champion ? 1.32f : elite ? 1.15f : 1f;
        float thick = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector3[] arm =
        [
            new(0.28f, 0.26f, 0.46f),
            new(0.50f * reach, 0.24f, 0.66f * reach),
            new(0.44f * reach, 0.24f, 0.86f * reach),
        ];
        u.Pair("chest", Tube(MaterialSlot.Armor, arm, [0.086f * thick, 0.078f * thick, 0.070f * thick], 8), Id);

        Vector3 wrist = arm[^1];
        Vector2[] outerClaw =
        [
            V(-0.05f, -0.08f), V(0.22f * reach, 0.04f), V(0.18f * reach, 0.36f * reach),
            V(-0.04f * reach, 0.44f * reach), V(-0.08f, 0.18f * reach),
        ];
        u.Pair("chest", Slab(MaterialSlot.Plate, 0.086f * thick, 0.018f, outerClaw)
            .Moved(Rot(72f, -22f, 0f) * At(wrist)), Id);
        u.Pair("chest", Spike(MaterialSlot.Energy, 0.044f * thick, 0.32f * reach, 5)
            .Moved(Rot(96f, 26f, 0f) * At(wrist + new Vector3(-0.06f, 0.03f, 0.06f))), Id);
        u.Pair("chest", Ball(MaterialSlot.Crystal, 0.056f * thick, 8), At(wrist + new Vector3(0.02f, 0.07f, 0.02f)));
    }
}
