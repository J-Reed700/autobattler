using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Molten Clutch Egg (<c>mythic_clutch_egg</c>): an immovable Dreadwyrm Brood draconic egg nested in scorched
/// volcanic obsidian and ash rock on <see cref="StructureRig"/>. Glowing fiery-orange magma cracks pulse beneath
/// the dark obsidian dragonscale shell. Elite widens the volcanic caldera rock nest with glowing lava vents,
/// raises interlocking obsidian shoulder scales, and branches hotter magma fissures up the shell; Champion erupts
/// towering caldera basalt teeth around the clutch, splits the upper shell with blazing gold-orange magma veins,
/// and crowns the apex with uneven rising draconic ember wisps.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicClutchEgg(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 1.88f : elite ? 1.48f : 1.32f;
        var magmaRamp = new RampStyle(4, 0.34f, 0.02f, 14f, 1.35f);
        var u = new UnitBuild(new StructureRig(0.42f, 1.24f, top, 0.45f), UnitFaction.Forge)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#3b353e", 0.10f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#231c28", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#4f3840", 0.10f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#b87a30", 0.10f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#100b14")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff5c0a"), magmaRamp), 0f, 1f, true))
            .Style(MaterialSlot.Lava, Ember("#ffb828"))
            .Glow(Rgb.FromHex("#ff7a1a"))
            .Backdropped(Rgb.FromHex("#241010"))
            .Scaled(1.16f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachClutchNest(u, view, elite, champion);
        AttachClutchEggShell(u, view, elite, champion);
        AttachClutchMagmaCracks(u, view, elite, champion);
        if (champion) AttachClutchEmberCrown(u, view);
        return u;
    }

    private static void AttachClutchNest(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float r = champion ? 0.72f : elite ? 0.62f : 0.54f;
        Vector2[] crater =
        [
            V(0f, 0f), V(r, 0f), V(r * 0.96f, 0.16f),
            V(r * 0.80f, 0.34f), V(r * 0.56f, 0.40f), V(0f, 0.32f),
        ];
        u.Rigid("base", Shape.Lathe(MaterialSlot.Stone, crater, 14, smoothProfile: false), view);
        u.Rigid("base", Cyl(MaterialSlot.Energy, r * 0.68f, 0.08f, 14, 0.01f), At(0f, 0.32f, 0f) * view);

        // Jagged volcanic obsidian rock teeth gripping the egg base symmetrically.
        float toothScale = champion ? 1.38f : elite ? 1.18f : 1f;
        (float X, float Z, float H, float Rz)[] rocks =
        [
            (0.46f, 0.14f, 0.42f, -18f),
            (0.28f, 0.36f, 0.34f, -10f),
            (0.50f, -0.14f, 0.46f, -24f),
        ];
        foreach (var (x, z, h, rz) in rocks)
        {
            Shape shard = Spike(MaterialSlot.Stone, 0.145f * toothScale, h * toothScale, 5)
                .Moved(Rot(8f, 0f, rz) * At(x * (r / 0.54f), 0.10f, z * (r / 0.54f)));
            Symmetry.Pair(u, "base", shard, Id, view);
        }
        u.Rigid("base", Spike(MaterialSlot.Stone, 0.15f * toothScale, 0.32f * toothScale, 5),
            Rot(16f, 0f, 0f) * At(0f, 0.08f, r * 0.82f) * view);

        if (!elite) return;
        // Glowing magma-cracked outer volcanic buttresses cradling the egg.
        Shape buttress = Slab(MaterialSlot.Plate, 0.16f, 0.022f,
            V(0.36f, 0.02f), V(r + 0.18f, 0.02f), V(r + 0.08f, 0.34f), V(0.44f, 0.46f));
        Shape ventGlow = Ball(MaterialSlot.Energy, 0.085f, 0.068f, 0.085f, 8, 5)
            .Moved(At(r * 0.82f, 0.24f, 0.22f));
        Symmetry.Pair(u, "base", [buttress, ventGlow], Id, view);
    }

    private static void AttachClutchEggShell(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float g = champion ? 1.10f : elite ? 1.05f : 1f;
        // Sculpted ovoid draconic egg rising from inside the volcanic nest.
        Vector2[] egg =
        [
            V(0f, 0.26f), V(0.34f * g, 0.36f), V(0.43f * g, 0.58f),
            V(0.41f * g, 0.84f), V(0.32f * g, 1.08f), V(0.18f * g, 1.24f), V(0f, 1.32f),
        ];
        u.Rigid("shaft", Shape.Lathe(MaterialSlot.Armor, egg, 18, smoothProfile: true), view);

        // Overlapping dragonscale armour ribs hugging the flanks so it reads as dragonscale, not a plain pebble.
        foreach (var (y, rx, scaleH) in new[] { (0.56f, 0.43f, 0.13f), (0.82f, 0.40f, 0.12f), (1.04f, 0.31f, 0.10f) })
        {
            Shape scale = Slab(MaterialSlot.Plate, 0.18f * g, 0.018f,
                V(rx * g * 0.72f, y - scaleH), V(rx * g * 1.12f, y - (scaleH * 0.2f)),
                V(rx * g * 1.04f, y + scaleH), V(rx * g * 0.68f, y + (scaleH * 0.5f)));
            Symmetry.Pair(u, "shaft", scale, At(0f, 0f, 0.04f), view);
        }

        if (!elite) return;
        // Bronze-rimmed obsidian dragonscale shoulder crests flaring from the egg sides.
        Shape crest = Slab(MaterialSlot.Trim, 0.12f, 0.016f,
            V(0.28f * g, 0.62f), V(0.58f * g, 0.74f), V(0.50f * g, 1.08f), V(0.24f * g, 1.02f));
        Shape crestHorn = Spike(MaterialSlot.Plate, 0.056f, 0.28f * g, 5)
            .Moved(Rot(0f, 0f, -28f) * At(0.46f * g, 0.96f, 0.04f));
        Symmetry.Pair(u, "shaft", [crest, crestHorn], Id, view);
    }

    private static void AttachClutchMagmaCracks(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float g = champion ? 1.10f : elite ? 1.05f : 1f;
        float thick = champion ? 0.042f : elite ? 0.034f : 0.028f;
        // Central jagged glowing fissure splitting the front of the egg vertically.
        Vector3[] centerCrack =
        [
            new(0f, 0.36f, 0.37f * g), new(0.05f, 0.56f, 0.44f * g),
            new(-0.04f, 0.78f, 0.42f * g), new(0.04f, 0.98f, 0.35f * g),
            new(0f, 1.18f, 0.23f * g),
        ];
        u.Rigid("shaft", Tube(MaterialSlot.Energy, centerCrack,
            [thick * 1.1f, thick * 1.3f, thick * 1.2f, thick, thick * 0.85f], 7), view);
        u.Rigid("shaft", Tube(MaterialSlot.Lava,
            [centerCrack[1] + new Vector3(0, 0, 0.014f), centerCrack[2] + new Vector3(0, 0, 0.014f),
                centerCrack[3] + new Vector3(0, 0, 0.014f)],
            [thick * 0.65f, thick * 0.72f, thick * 0.55f], 6), view);

        // Paired diagonal magma fracture veins wrapping from the center crack across both egg cheeks.
        Vector3[] sideCrack =
        [
            new(0.03f, 0.72f, 0.42f * g), new(0.20f * g, 0.66f, 0.38f * g),
            new(0.35f * g, 0.78f, 0.25f * g), new(0.40f * g, 0.92f, 0.12f * g),
        ];
        Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Energy, sideCrack,
            [thick, thick * 1.1f, thick * 0.95f, thick * 0.75f], 6), Id, view);

        if (!elite) return;
        // Upper branching lava fissures glowing bright gold-orange near the crown.
        Vector3[] upperVein =
        [
            new(0.02f, 1.00f, 0.34f * g), new(0.18f * g, 1.08f, 0.28f * g),
            new(0.26f * g, 1.20f, 0.14f * g),
        ];
        Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Lava, upperVein,
            [thick * 0.90f, thick * 0.85f, thick * 0.65f], 6), Id, view);
    }

    private static void AttachClutchEmberCrown(UnitBuild u, Matrix4x4 view)
    {
        // Towering outer obsidian caldera fangs framing the champion clutch.
        Symmetry.Pair(u, "base", [
            Spike(MaterialSlot.Armor, 0.11f, 0.96f, 5).Moved(Rot(0f, 0f, -14f) * At(0.68f, 0.14f, -0.06f)),
            Spike(MaterialSlot.Trim, 0.065f, 0.52f, 5).Moved(Rot(8f, 0f, -34f) * At(0.74f, 0.26f, 0.12f)),
        ], Id, view);

        // Dense uneven draconic flame crown erupting from the cracked apex (solidly rooted into the shell).
        u.Rigid("crown", Ball(MaterialSlot.Lava, 0.16f, 0.12f, 0.16f, 10, 6), At(0f, 1.26f, 0.04f) * view);
        u.Rigid("crown", Flame(MaterialSlot.Energy, new Vector3(0f, 1.24f, 0.04f),
            new Vector3(0f, 1f, 0.08f), Vector3.UnitZ, 0.62f, 0.125f), view);
        u.Rigid("crown", Flame(MaterialSlot.Lava, new Vector3(0f, 1.26f, 0.09f),
            new Vector3(0f, 1f, 0.12f), Vector3.UnitZ, 0.42f, 0.080f), view);
        Symmetry.Pair(u, "crown", [
            Flame(MaterialSlot.Energy, new Vector3(0.11f, 1.18f, 0.04f),
                new Vector3(0.32f, 1f, 0.06f), Vector3.UnitZ, 0.48f, 0.096f),
            Flame(MaterialSlot.Lava, new Vector3(0.18f, 1.12f, 0.05f),
                new Vector3(0.58f, 0.92f, 0.06f), Vector3.UnitZ, 0.34f, 0.072f),
        ], Id, view);
    }
}
