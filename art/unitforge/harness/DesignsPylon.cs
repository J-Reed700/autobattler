using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Hardlight Pylon (<c>hardlight_pylon</c>): a monumental architectural Aegis hardlight emitter spire on
/// <see cref="StructureRig"/>. A stepped stone-and-gold octagonal plinth braced by sculpted steel-blue and marble
/// buttress fins with glowing cyan conduit slits supports a ribbed emitter column and gilded focusing cradle framing
/// a bright hovering faceted cyan hardlight crystal core. Escalates across Standard, Elite, and Champion with wider
/// conduit piers, concentric radiant focusing rings, hovering hardlight shield-petals, winged upper pylon-bulwarks,
/// and a crowning gilded hardlight obelisk spire.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HardlightPylon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float shaftTop = elite ? 1.18f : 1.08f;
        float top = champion ? 2.46f : elite ? 2.10f : 1.88f;
        var cyanRamp = new RampStyle(3, 0.14f, 0.07f, 6f, 1.20f);
        var u = new UnitBuild(new StructureRig(0.30f, shaftTop, top, 0.56f), UnitFaction.Aegis)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#5d6c7e", 0.09f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#424b5c", 0.09f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#5880ab", 0.10f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#d2dbe6", 0.10f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#dca944", 0.10f, 0.05f))
            .Style(MaterialSlot.Crystal, Hardlight.Style)
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#62f4ff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#5ff2ff"))
            .Backdropped(Rgb.FromHex("#0b1c2e"))
            .Scaled((champion ? 1.06f : 1.12f) * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachPylonPlinth(u, view, elite, champion);
        AttachPylonShaftAndCradle(u, view, elite, champion);
        AttachPylonCrystalCore(u, view, elite, champion);
        AttachPylonRingsAndPetals(u, view, elite, champion);
        return u;
    }

    private static void AttachPylonPlinth(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float r0 = champion ? 0.64f : elite ? 0.56f : 0.48f;
        float r1 = champion ? 0.50f : elite ? 0.44f : 0.37f;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, 90f, r0, 0f, 0.14f, 0.02f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r0 - 0.03f, r0 + 0.015f, 0.09f, 0.145f), view);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Armor, 8, 90f, r1, 0.14f, 0.28f, 0.02f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r1 - 0.02f, r1 + 0.016f, 0.23f, 0.285f), view);

        float finReach = champion ? 0.70f : elite ? 0.60f : 0.50f;
        float finTop = champion ? 0.86f : elite ? 0.72f : 0.60f;
        Shape buttress = Slab(MaterialSlot.Armor, 0.18f, 0.016f,
            V(0.18f, 0.06f), V(finReach, 0.06f), V(finReach - 0.04f, 0.26f),
            V(0.30f, finTop), V(0.18f, finTop));
        Shape finPlate = Slab(MaterialSlot.Plate, 0.20f, 0.010f,
            V(0.24f, 0.16f), V(finReach - 0.06f, 0.16f), V(finReach - 0.09f, 0.28f),
            V(0.30f, finTop - 0.08f), V(0.22f, finTop - 0.08f));
        Shape finCap = Slab(MaterialSlot.Trim, 0.21f, 0.008f,
            V(finReach - 0.08f, 0.24f), V(finReach + 0.01f, 0.24f),
            V(0.32f, finTop + 0.03f), V(0.24f, finTop + 0.03f));
        Shape slit = Box(MaterialSlot.Energy, 0.048f, finTop * 0.42f, 0.22f, 0.006f)
            .Moved(At(finReach * 0.60f, finTop * 0.48f, 0f));
        Symmetry.Pair(u, "base", [buttress, finPlate, finCap, slit], Id, view);

        u.Rigid("base", Box(MaterialSlot.Plate, 0.24f, 0.36f, 0.12f, 0.012f), At(0f, 0.34f, r1 * 0.72f) * view);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.28f, 0.052f, 0.14f, 0.008f), At(0f, 0.52f, r1 * 0.72f) * view);
        u.Rigid("base", Box(MaterialSlot.Energy, 0.062f, 0.24f, 0.06f, 0.005f), At(0f, 0.34f, (r1 * 0.72f) + 0.055f) * view);
    }

    private static void AttachPylonShaftAndCradle(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float shaftTop = elite ? 1.08f : 1.00f;
        float w = champion ? 1.18f : elite ? 1.10f : 1f;
        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Gunmetal, 6, 90f,
            V(0f, 0.26f), V(0.26f * w, 0.26f), V(0.22f * w, shaftTop), V(0f, shaftTop)), view);
        u.Rigid("shaft", Box(MaterialSlot.Plate, 0.16f * w, shaftTop - 0.32f, 0.12f, 0.012f),
            At(0f, (0.28f + shaftTop) * 0.5f, 0.17f * w) * view);
        u.Rigid("shaft", Box(MaterialSlot.Energy, 0.056f, shaftTop - 0.38f, 0.07f, 0.006f),
            At(0f, (0.28f + shaftTop) * 0.5f, (0.17f * w) + 0.055f) * view);

        Vector3[] rib = [new(0.25f * w, 0.34f, 0.04f), new(0.30f * w, 0.68f, 0.05f), new(0.24f * w, shaftTop, 0.04f)];
        Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Trim, rib, [0.036f, 0.042f, 0.036f], 7), Id, view);

        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Armor, 8, 90f,
            V(0f, shaftTop - 0.04f), V(0.24f * w, shaftTop - 0.04f),
            V(0.34f * w, shaftTop + 0.10f), V(0.28f * w, shaftTop + 0.18f), V(0f, shaftTop + 0.18f)), view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.24f * w, 0.355f * w,
            shaftTop + 0.07f, shaftTop + 0.15f), view);
        u.Rigid("shaft", Ball(MaterialSlot.Energy, 0.12f * w, 10), At(0f, shaftTop + 0.17f, 0f) * view);

        float tineReach = champion ? 0.50f : elite ? 0.44f : 0.38f;
        Vector3[] tine = new Curve(
            new(0.24f * w, shaftTop + 0.10f, 0.02f),
            new(tineReach * 0.92f, shaftTop + 0.24f, 0.03f),
            new(tineReach, shaftTop + 0.44f, 0.02f),
            new(tineReach * 0.80f, shaftTop + 0.62f, 0.01f)).Path(7);
        Symmetry.Pair(u, "shaft", [
            Tube(MaterialSlot.Trim, tine, [0.046f, 0.044f, 0.040f, 0.036f, 0.032f, 0.026f, 0.020f], 7),
            Ball(MaterialSlot.Energy, 0.044f, 8).Moved(At(tine[^1])),
        ], Id, view);
    }

    private static void AttachPylonCrystalCore(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float cy = elite ? 1.62f : 1.50f;
        float s = champion ? 1.20f : elite ? 1.10f : 1f;
        Matrix4x4 core = At(0f, cy, 0.02f) * view;

        u.Rigid("crown", Faceted.Solid(MaterialSlot.Crystal, 6, 90f,
            V(0f, -0.34f * s), V(0.24f * s, -0.06f * s), V(0.26f * s, 0.08f * s), V(0f, 0.40f * s)), core);
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Energy, 6, 90f,
            V(0f, -0.24f * s), V(0.16f * s, 0.02f), V(0f, 0.30f * s)), At(0f, 0f, 0.06f) * core);
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.26f * s, 0.028f, 18, 6).Moved(Rot(14f)),
            At(0f, -0.02f, 0.01f) * core);
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Armor, 6, 90f,
            V(0f, 0.30f * s), V(0.12f * s, 0.36f * s), V(0.08f * s, 0.44f * s), V(0f, 0.48f * s)), core);

        if (!champion) return;
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Armor, 4, 90f,
            V(0f, 0.44f * s), V(0.14f, 0.56f * s), V(0.10f, 0.72f * s), V(0f, 0.96f * s)), core);
        u.Rigid("crown", Box(MaterialSlot.Energy, 0.056f, 0.36f * s, 0.14f, 0.006f),
            At(0f, 0.68f * s, 0.02f) * core);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 4, 90f, 0.09f, 0.155f, 0.48f * s, 0.56f * s), core);
    }

    private static void AttachPylonRingsAndPetals(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float cy = elite ? 1.62f : 1.50f;
        Matrix4x4 core = At(0f, cy, -0.04f) * view;

        if (!elite)
        {
            u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.42f, 0.028f, 24, 7).Moved(Rot(68f, 0f, -18f)), core);
            return;
        }

        float ringR = champion ? 0.62f : 0.48f;
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, ringR, 0.032f, 28, 7).Moved(Rot(90f)), core);
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, ringR * 0.86f, 0.026f, 26, 6).Moved(Rot(90f)), core);

        // Crisp steel-blue framed hardlight shield-petals flanking the emitter ring!
        Vector2[] petal = [V(0.34f, -0.14f), V(0.64f, -0.06f), V(0.72f, 0.16f), V(0.54f, 0.28f), V(0.36f, 0.10f)];
        Vector2[] petalGlow = [V(0.43f, -0.07f), V(0.61f, -0.02f), V(0.65f, 0.13f), V(0.48f, 0.18f)];
        Symmetry.Pair(u, "crown", [
            Slab(MaterialSlot.Armor, 0.056f, 0.012f, petal),
            Slab(MaterialSlot.Energy, 0.064f, 0.008f, petalGlow).Moved(At(0f, 0f, 0.012f)),
        ], Id, core);

        if (!champion) return;
        u.Rigid("crown", Torus.Of(MaterialSlot.Crystal, ringR + 0.12f, 0.030f, 32, 7).Moved(Rot(90f)), core);
        Vector2[] upperPetal = [V(0.24f, 0.26f), V(0.54f, 0.40f), V(0.64f, 0.68f), V(0.38f, 0.56f), V(0.24f, 0.40f)];
        Symmetry.Pair(u, "crown", [
            Slab(MaterialSlot.Armor, 0.052f, 0.010f, upperPetal),
            Slab(MaterialSlot.Energy, 0.058f, 0.008f,
                V(0.33f, 0.35f), V(0.56f, 0.60f), V(0.40f, 0.50f)).Moved(At(0f, 0f, 0.012f)),
        ], Id, core);

        Shape wing = Slab(MaterialSlot.Armor, 0.12f, 0.014f,
            V(0.26f, 0.62f), V(0.58f, 0.72f), V(0.68f, 1.16f), V(0.36f, 1.10f));
        Shape wingTrim = Slab(MaterialSlot.Trim, 0.14f, 0.008f,
            V(0.52f, 0.70f), V(0.60f, 0.72f), V(0.70f, 1.18f), V(0.60f, 1.16f));
        Symmetry.Pair(u, "shaft", [wing, wingTrim], At(0f, 0f, -0.02f), view);
    }
}
