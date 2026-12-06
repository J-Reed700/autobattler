using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Slag Cinder Drone (<c>enemy_slag_cinder_drone</c>): a hovering Forge/Swarm molten-slag furnace drone on
/// <see cref="FloatRig"/> built in <see cref="ViewerFrame"/>. Distinct from <c>forge_ember_drone</c>'s inverted
/// saucer bowl and dangling tong-claws, this unit is an upright cylindrical blast-furnace cauldron banded by a
/// heavy blackened-iron collar, featuring an iron-barred molten furnace grate on the front, twin upward-angled
/// side exhaust stacks venting glowing embers, and a blazing molten-slag thruster hearth underneath. Elite bolts
/// flared iron blast-shield wings onto the flanks, widens the spiked iron collar, and adds lower ember vent
/// manifolds; Champion erupts with a towering twin-chimney slag brazier crown and curling molten flame plumes.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SlagCinderDrone(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        const float hover = 0.62f, top = 1.32f;
        float crownTop = champion ? 1.88f : 1.54f;
        var slag = new RampStyle(Steps: 3, ShadowDrop: 0.16f, HighlightLift: 0.04f,
            HueShiftDegrees: 6f, ChromaScale: 1.30f);
        var u = new UnitBuild(new FloatRig(hover, top, crownTop), UnitFaction.Forge)
            .Standing(ProceduralRig.Idle, 0f)
            .Glow(Rgb.FromHex("#ff6a1a"))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#7a462c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#585458")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#363236")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#e8a238")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#d89828")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0810")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff6a1a"), slag), 0f, 1f, true))
            .Style(MaterialSlot.Lava, Capped("#ff8c28"))
            .Backdropped(Rgb.FromHex("#2a120a"))
            .Scaled(0.62f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "body", new Vector3(0f, 0.94f, 0f));
        CinderFurnaceBody(u, view, elite, champion);
        CinderCollarAndVents(u, view, elite, champion);
        if (elite) CinderBlastShields(u, view, champion);
        if (champion) CinderBrazierCrown(u, view);
        return u;
    }

    private static void CinderFurnaceBody(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float g = champion ? 1.15f : elite ? 1.08f : 1f;
        // Upright pot-bellied blast-furnace cauldron tapering toward the heavy iron collar.
        Vector2[] drum =
        [
            V(0f, -0.22f), V(0.18f * g, -0.22f), V(0.28f * g, -0.06f), V(0.29f * g, 0.14f),
            V(0.24f * g, 0.28f), V(0f, 0.30f),
        ];
        u.Rigid("body", Shape.Lathe(MaterialSlot.Armor, drum, 18, smoothProfile: true), view);
        u.Rigid("body", Cyl(MaterialSlot.Gunmetal, 0.295f * g, 0.075f, 18, 0.010f),
            At(0f, -0.14f, 0f) * view);

        // Glowing molten-slag hearth & exhaust jet beneath the furnace belly.
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.155f * g, 0.12f, 0.155f * g, 12, 7),
            At(0f, -0.23f, 0f) * view);
        u.Rigid("body", Spike(MaterialSlot.Lava, 0.115f * g, 0.18f, 10).Moved(Rot(180f)),
            At(0f, -0.26f, 0f) * view);

        // Front molten furnace grate with vertical blackened-iron bars (clean, zero speckle).
        float fz = 0.26f * g;
        u.Rigid("body", Box(MaterialSlot.Gunmetal, 0.28f, 0.22f, 0.08f, 0.012f),
            At(0f, 0.02f, fz) * view);
        u.Rigid("body", Box(MaterialSlot.Energy, 0.21f, 0.155f, 0.06f, 0.008f),
            At(0f, 0.02f, fz + 0.022f) * view);
        u.Rigid("body", Box(MaterialSlot.Gunmetal, 0.030f, 0.175f, 0.045f, 0.004f),
            At(0f, 0.02f, fz + 0.040f) * view);
        Symmetry.Pair(u, "body", Box(MaterialSlot.Gunmetal, 0.028f, 0.175f, 0.045f, 0.004f),
            At(0.068f, 0.02f, fz + 0.036f), view);
    }

    private static void CinderCollarAndVents(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float g = champion ? 1.15f : elite ? 1.08f : 1f;
        // Heavy blackened-iron collar ringing the furnace crown with bold brass lugs (non-overlapping bands).
        u.Rigid("body", Faceted.Band(MaterialSlot.Plate, 8, 90f, 0.16f * g, 0.316f * g, 0.16f, 0.23f), view);
        u.Rigid("body", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.24f * g, 0.332f * g, 0.23f, 0.285f), view);
        u.Rigid("body", Faceted.Slab(MaterialSlot.Gunmetal, 8, 90f, 0.255f * g, 0.285f, 0.365f, 0.014f), view);
        Symmetry.Pair(u, "body", Box(MaterialSlot.Trim, 0.075f, 0.095f, 0.085f, 0.01f),
            At(0.245f * g, 0.258f, 0.155f), view);

        if (!champion)
        {
            u.Rigid("body", Cyl(MaterialSlot.Plate, 0.115f, 0.09f, 12, 0.01f), At(0f, 0.39f, 0f) * view);
            u.Rigid("body", Ball(MaterialSlot.Lava, 0.075f, 10), At(0f, 0.44f, 0f) * view);
        }

        // Twin symmetric side blast-furnace exhaust stacks venting glowing ember plumes.
        Vector3[] pipe =
        [
            new(0.22f * g, 0.08f, -0.02f),
            new(0.38f * g, 0.12f, -0.02f),
            new(0.41f * g, 0.32f, -0.02f),
        ];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Plate, pipe, [0.052f, 0.048f, 0.046f], 8), Id, view);
        Symmetry.Pair(u, "body", Cyl(MaterialSlot.Trim, 0.062f, 0.048f, 10, 0.008f),
            At(pipe[^1]), view);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Energy, 0.046f, 8),
            At(pipe[^1] + new Vector3(0f, 0.03f, 0f)), view);
        Symmetry.Pair(u, "body", Flame(MaterialSlot.Lava, pipe[^1] + new Vector3(0f, 0.03f, 0f),
            Vector3.UnitY, new Vector3(0.18f, 0f, 0f), elite ? 0.18f : 0.12f, 0.040f), Id, view);
    }

    private static void CinderBlastShields(UnitBuild u, Matrix4x4 view, bool champion)
    {
        float w = champion ? 1.12f : 1f;
        // T2/T3 flared heavy iron flank blast shields + lower ember vent manifolds.
        Vector2[] shield =
        [
            V(0.24f, -0.18f), V(0.44f * w, -0.14f), V(0.48f * w, 0.08f), V(0.32f * w, 0.22f), V(0.22f, 0.18f),
        ];
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Plate, 0.20f, 0.016f, shield),
            At(0f, 0.01f, 0.02f), view);
        Symmetry.Pair(u, "body", Box(MaterialSlot.Trim, 0.12f, 0.048f, 0.22f, 0.008f),
            At(0.36f * w, 0.03f, 0.02f), view);
        Symmetry.Pair(u, "body", Cyl(MaterialSlot.Gunmetal, 0.056f, 0.09f, 8, 0.008f),
            Rot(0f, 0f, -35f) * At(0.38f * w, -0.16f, 0.04f), view);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Energy, 0.046f, 8),
            At(0.41f * w, -0.19f, 0.04f), view);
    }

    private static void CinderBrazierCrown(UnitBuild u, Matrix4x4 view)
    {
        // T3 roaring molten-slag cauldron brazier + twin tall brass-rimmed furnace chimneys.
        Matrix4x4 crownAt = At(0f, 0.34f, -0.02f) * view;
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Plate, 8, 90f,
            V(0f, 0f), V(0.18f, 0f), V(0.24f, 0.16f), V(0f, 0.16f)), crownAt);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.19f, 0.255f, 0.11f, 0.17f), crownAt);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.16f, 0.10f, 0.16f, 12, 7),
            At(0f, 0.16f, 0f) * crownAt);

        // Dense uneven molten flame plumes erupting from the central brazier.
        u.Rigid("crown", Flame(MaterialSlot.Lava, new Vector3(0f, 0.16f, 0f),
            Vector3.UnitY, new Vector3(0.05f, 0f, 0f), 0.34f, 0.075f), crownAt);
        Symmetry.Pair(u, "crown", Flame(MaterialSlot.Energy, new Vector3(0.07f, 0.15f, 0.02f),
            new Vector3(0.20f, 1f, 0f), new Vector3(0.18f, 0f, 0f), 0.24f, 0.055f), Id, crownAt);

        // Twin tall flared iron-and-brass smokestacks flanking the brazier.
        Vector3[] chimney = [new(0.22f, -0.04f, -0.02f), new(0.29f, 0.18f, -0.02f), new(0.27f, 0.36f, -0.02f)];
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Gunmetal, chimney, [0.058f, 0.052f, 0.062f], 8), Id, crownAt);
        Symmetry.Pair(u, "crown", Cyl(MaterialSlot.Trim, 0.074f, 0.045f, 10, 0.008f), At(chimney[^1]), crownAt);
        Symmetry.Pair(u, "crown", Ball(MaterialSlot.Lava, 0.048f, 8),
            At(chimney[^1] + new Vector3(0f, 0.04f, 0f)), crownAt);
    }
}
