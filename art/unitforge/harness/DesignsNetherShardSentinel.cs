using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Monolith Husk (<c>nether_shard_sentinel</c>): a floating non-Euclidean Act 5 Void Dimension obsidian crystal-golem
/// on <see cref="FloatRig"/>. Fractured angular pitch-obsidian torso monoliths and broad monolithic shoulders are
/// held together by a blazing violet-cyan-magenta void energy core and glowing geometric diamond sigils, with faceted
/// crystal-gauntlet arms linked by crackling energy conduits and a diamond prism head stamped with a geometric
/// cyan-magenta optic. Elite raises an obsidian crown-spire crest, extends razor crystal-gauntlet blades, and orbits
/// twin rune-carved obelisk shards tethered by glowing energy rings; Champion erupts into a monolithic sovereign with
/// four orbiting rune-carved obelisk shards, a soaring crown of fractured obsidian spires framing a blazing geometric
/// halo, and colossal twin crystal-cleaver gauntlets.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NetherShardSentinel(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var magRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var cyanRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(new FloatRig(0.42f, 1.72f, 2.34f), UnitFaction.Void)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#161124", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#26193e", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#402868", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7a58a8", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#dcd4e8", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#b45cff", 0.12f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07040d")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#4ef2ff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#b45cff"))
            .Backdropped(Rgb.FromHex("#12081c"))
            .Scaled(1.06f * tier.Size());

        Matrix4x4 body = ViewerFrame.On(u, "body", new Vector3(0f, 1.16f, 0f));
        AttachSentinelCoreAndTorso(u, body, elite, champion);
        AttachSentinelHeadAndCrown(u, body, elite, champion);
        AttachSentinelShouldersAndArms(u, body, elite, champion);
        if (elite) AttachSentinelOrbitingShards(u, body, champion);
        return u;
    }

    private static void AttachSentinelCoreAndTorso(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        float g = champion ? 1.16f : elite ? 1.08f : 1f;
        // Blazing magenta-and-cyan central void energy core binding the fractured obsidian chest and lower obelisk.
        u.Rigid("body", Ball(MaterialSlot.Crystal, 0.16f * g, 0.24f * g, 0.16f * g, 12, 8),
            At(0f, 0.02f, 0f) * body);
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.10f * g, 0.18f * g, 0.18f * g, 10, 7),
            At(0f, 0.02f, 0.05f) * body);

        // Fractured angular obsidian upper chest plates flanking the blazing core with geometric diamond void-sigils.
        Vector2[] halfChest =
        [
            V(0.06f, -0.10f), V(0.32f * g, -0.02f), V(0.38f * g, 0.24f * g),
            V(0.18f * g, 0.36f * g), V(0.05f, 0.26f * g), V(0.09f, 0.06f),
        ];
        Shape sigil = Slab(MaterialSlot.Energy, 0.036f, 0.005f,
            V(0f, -0.085f * g), V(0.055f * g, 0f), V(0f, 0.085f * g), V(-0.055f * g, 0f));
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Gunmetal, 0.26f, 0.020f, halfChest),
            Slab(MaterialSlot.Armor, 0.27f, 0.010f,
                V(0.16f * g, 0.02f), V(0.30f * g, 0.06f), V(0.34f * g, 0.22f * g), V(0.18f * g, 0.28f * g)),
            sigil.Moved(At(0.23f * g, 0.14f * g, 0.138f)),
        ], Id, body);

        // Inverted tapered monolithic obelisk lower torso floating above the ground, linked via glowing energy core.
        Vector2[] tail =
        [
            V(-0.22f * g, -0.14f), V(0.22f * g, -0.14f), V(0.15f * g, -0.44f),
            V(0f, -0.74f), V(-0.15f * g, -0.44f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Gunmetal, 0.20f, 0.018f, tail), body);
        u.Rigid("body", Slab(MaterialSlot.Crystal, 0.21f, 0.008f,
            V(-0.04f, -0.20f), V(0.04f, -0.20f), V(0f, -0.62f)), At(0f, 0f, 0.02f) * body);
    }

    private static void AttachSentinelHeadAndCrown(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        Matrix4x4 head = At(0f, 0.56f, 0.02f) * body;
        u.Rigid("crown", Cyl(MaterialSlot.Crystal, 0.068f, 0.22f, 8), At(0f, -0.14f, 0f) * head);
        Vector2[] prism =
        [
            V(0f, -0.17f), V(0.15f, -0.02f), V(0.13f, 0.14f), V(0f, 0.25f), V(-0.13f, 0.14f), V(-0.15f, -0.02f),
        ];
        u.Rigid("crown", Slab(MaterialSlot.Gunmetal, 0.22f, 0.020f, prism), head);
        u.Rigid("crown", Box(MaterialSlot.Abyss, 0.155f, 0.195f, 0.056f, 0.008f), At(0f, 0.02f, 0.098f) * head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.02f, 0.130f), head);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.NetherSentinelOptic(eyeAt, eyeNorm) with { Seat = Seat.On("crown") });

        if (elite)
        {
            // Sharp vertical non-Euclidean monolith brow-spire + flanking vertical obelisk fins (never stubby ears!).
            u.Rigid("crown", Slab(MaterialSlot.Energy, 0.036f, 0.006f,
                V(-0.045f, 0.19f), V(0.045f, 0.19f), V(0f, 0.39f)), head);
        }
        if (!champion) return;
        Matrix4x4 halo = At(0f, 0.12f, -0.10f) * head;
        u.Rigid("crown", Torus.Of(MaterialSlot.Crystal, 0.34f, 0.028f, 24, 7).Moved(Rot(90f)), halo);
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, 0.27f, 0.022f, 22, 6).Moved(Rot(90f)),
            At(0f, 0f, 0.02f) * halo);
        u.Rigid("crown", Slab(MaterialSlot.Gunmetal, 0.046f, 0.008f,
            V(-0.06f, 0.22f), V(0.06f, 0.22f), V(0f, 0.56f)), halo);
        Symmetry.Pair(u, "crown", [
            Slab(MaterialSlot.Gunmetal, 0.048f, 0.008f,
                V(0.16f, 0.14f), V(0.30f, 0.18f), V(0.42f, 0.52f), V(0.22f, 0.38f)),
            Slab(MaterialSlot.Energy, 0.052f, 0.005f,
                V(0.24f, 0.20f), V(0.30f, 0.18f), V(0.42f, 0.52f), V(0.34f, 0.42f)),
        ], Id, halo);
    }

    private static void AttachSentinelShouldersAndArms(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        float s = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector2[] pauldron =
        [
            V(0.24f, 0.14f), V(0.56f * s, 0.22f), V(0.64f * s, 0.48f * s),
            V(0.40f * s, 0.52f * s), V(0.26f, 0.34f),
        ];
        Vector3[] conduit =
        [
            new(0.42f * s, 0.24f, 0f), new(0.56f * s, 0.06f, 0.04f), new(0.58f * s, -0.18f, 0.08f),
        ];
        Vector3 fistPos = conduit[^1];
        float bladeLen = champion ? 0.52f : elite ? 0.38f : 0.24f;
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Gunmetal, 0.24f, 0.020f, pauldron),
            Slab(MaterialSlot.Armor, 0.25f, 0.010f,
                V(0.34f, 0.22f), V(0.52f * s, 0.26f), V(0.56f * s, 0.44f * s), V(0.38f * s, 0.44f * s)),
            Box(MaterialSlot.Crystal, 0.036f, 0.20f * s, 0.036f, 0.005f).Moved(At(0.44f * s, 0.34f * s, 0.125f)),
            Tube(MaterialSlot.Crystal, conduit, [0.056f, 0.048f, 0.052f], 7),
            Tube(MaterialSlot.Energy, conduit, [0.036f, 0.034f, 0.036f], 6).Moved(At(0f, 0f, 0.028f)),
            Box(MaterialSlot.Gunmetal, 0.18f * s, 0.22f * s, 0.18f * s, 0.024f).Moved(At(fistPos)),
            Box(MaterialSlot.Bone, 0.19f * s, 0.055f, 0.19f * s, 0.010f).Moved(At(fistPos + new Vector3(0f, 0.04f, 0f))),
            Slab(MaterialSlot.Crystal, 0.038f, 0.008f,
                V(-0.04f, -0.06f), V(0.08f * s, -0.06f), V(0.14f * s, -0.12f - bladeLen),
                V(-0.02f, -0.10f - (bladeLen * 0.72f))).Moved(At(fistPos)),
            Slab(MaterialSlot.Energy, 0.026f, 0.005f,
                V(0.05f * s, -0.08f), V(0.10f * s, -0.08f), V(0.16f * s, -0.14f - bladeLen),
                V(0.08f * s, -0.10f - (bladeLen * 0.68f))).Moved(At(fistPos)),
        ], Id, body);
    }

    private static void AttachSentinelOrbitingShards(UnitBuild u, Matrix4x4 body, bool champion)
    {
        float r = champion ? 0.86f : 0.72f;
        Matrix4x4 orbit = At(0f, 0.16f, -0.08f) * body;
        u.Rigid("body", Torus.Of(MaterialSlot.Energy, r, 0.026f, 28, 7).Moved(Rot(74f, 0f, 0f)), orbit);
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Crystal, [new(0.42f, 0.12f, 0f), new(r, 0.24f, 0f)], 0.032f, 6),
            Slab(MaterialSlot.Gunmetal, 0.085f, 0.014f,
                V(0f, -0.22f), V(0.095f, -0.04f), V(0.085f, 0.22f), V(0f, 0.36f), V(-0.085f, 0.22f), V(-0.095f, -0.04f))
                .Moved(At(r, 0.24f, 0f)),
            Box(MaterialSlot.Energy, 0.032f, 0.26f, 0.095f, 0.005f).Moved(At(r, 0.24f, 0.01f)),
        ], Id, orbit);

        if (!champion) return;
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Energy, [new(0.24f, -0.28f, 0f), new(r * 0.88f, -0.34f, 0.04f)], 0.030f, 6),
            Slab(MaterialSlot.Armor, 0.075f, 0.012f,
                V(0f, -0.24f), V(0.085f, 0f), V(0f, 0.28f), V(-0.085f, 0f))
                .Moved(At(r * 0.88f, -0.34f, 0.04f)),
            Box(MaterialSlot.Crystal, 0.028f, 0.22f, 0.085f, 0.005f).Moved(At(r * 0.88f, -0.34f, 0.05f)),
        ], Id, orbit);
    }
}
