using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Corona Wisp (`eclipse_star_moth`): a hovering Eclipse celestial moth on FloatRig. A burning dark-core, solar-rimmed
/// corona body sits over a segmented violet thorax and four dangling dark-violet legs, suspended symmetrically between
/// four ragged nocturnal-purple and gold moth wings spread in an X, with feathery gold antennae rising above and
/// glowing umbral eye-spots on the wings. Elite armours the wing leading edges with ivory ribs and thickens the thorax;
/// Champion adds a second smaller burning corona core with its own pair of small wings above the first and prominent
/// glowing eye-spots on the wingtips.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CoronaWisp(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        const float hover = 0.62f, coreY = 0.96f;
        float top = champion ? 1.78f : 1.42f;
        var energyRamp = new RampStyle(Steps: 3, ShadowDrop: 0.22f, HighlightLift: 0.04f, HueShiftDegrees: 6f,
            ChromaScale: 1.35f);
        var u = new UnitBuild(new FloatRig(hover, 1.24f, top), UnitFaction.Eclipse)
            .Standing("Idle", 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#5e4a8e", 0.08f, 0.06f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0c050")))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#3a1e5a", 0.08f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3c3450", 0.05f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Lava, Ember("#ff7a1a"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#c45aff"), energyRamp), 0f, 1f,
                true))
            .Glow(Rgb.FromHex("#d47aff"))
            .Backdropped(Rgb.FromHex("#231236"))
            .Scaled(0.65f * tier.Size());

        MothThoraxAndLegs(u, coreY, elite);
        MothCorona(u, coreY, radius: 0.125f, rays: 12, longRay: 0.105f, shortRay: 0.065f);
        u.With(new MothWings
        {
            Centre = new Vector3(0f, coreY, -0.02f),
            Span = elite ? 0.68f : 0.62f,
            Size = elite ? 1.05f : 1f,
            Ribs = elite ? MaterialSlot.Plate : null,
            TipSpots = champion,
        });
        MothAntennae(u, coreY, champion ? 0.06f : 0.05f, champion ? 0.80f : 1f);
        if (champion) MothCrown(u, coreY + 0.48f);
        return u;
    }

    private static void MothThoraxAndLegs(UnitBuild u, float coreY, bool elite)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "body", new Vector3(0f, coreY, 0f));
        float girth = elite ? 1.24f : 1f;
        for (int k = 0; k < 3; k++)
        {
            float y = -0.15f - (k * 0.11f), r = (0.095f - (k * 0.016f)) * girth;
            u.Rigid("body", Ball(MaterialSlot.Armor, r, 0.085f, r, 10, 6), At(0f, y, -0.02f) * frame);
        }
        u.Rigid("body", Ball(MaterialSlot.Armor, 0.11f * girth, 0.11f, 0.06f, 10, 6), At(0f, 0f, -0.055f) * frame);

        foreach (float side in new[] { 1f, -1f })
        {
            Vector3[] inner = [new(side * 0.045f, -0.32f, 0f), new(side * 0.08f, -0.50f, 0.01f), new(side * 0.06f,
                -0.68f, 0f)];
            Vector3[] outer = [new(side * 0.065f, -0.26f, -0.01f), new(side * 0.15f, -0.46f, 0f), new(side * 0.19f,
                -0.65f, -0.01f)];
            u.Rigid("body", Tube(MaterialSlot.Gunmetal, inner, [0.026f, 0.022f, 0.016f], 6), frame);
            u.Rigid("body", Tube(MaterialSlot.Gunmetal, outer, [0.026f, 0.022f, 0.015f], 6), frame);
        }
    }

    private static void MothCorona(UnitBuild u, float y, float radius, int rays, float longRay, float shortRay,
        string bone = "body")
    {
        Matrix4x4 frame = ViewerFrame.On(u, bone, new Vector3(0f, y, 0f));
        u.Rigid(bone, Slab(MaterialSlot.Abyss, 0.022f, 0.005f, Polygons.Regular(18, radius)), At(0f, 0f,
            0.04f) * frame);
        u.Rigid(bone, Slab(MaterialSlot.Lava, 0.02f, 0.004f, Polygons.Regular(18, radius + 0.032f)), At(0f, 0f,
            0.024f) * frame);
        float root = radius + 0.018f;
        for (int k = 0; k < rays; k++)
        {
            float a = (MathF.PI / 2f) + (MathF.Tau * k / rays), len = k % 2 == 0 ? longRay : shortRay;
            Shape ray = Slab(MaterialSlot.Lava, 0.018f, 0.004f, V(-0.028f, 0f), V(0.028f, 0f), V(0f, len));
            u.Rigid(bone, ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f)) * At(root * MathF.Cos(a),
                root * MathF.Sin(a), 0.018f)), frame);
        }
    }

    private static void MothAntennae(UnitBuild u, float coreY, float spread, float reach)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "body", new Vector3(0f, coreY, 0f));
        Vector2[] plume =
        [
            V(0.03f, 0.11f), V(0.07f + (spread * 0.35f), 0.22f * reach), V(0.12f + (spread * 0.65f), 0.29f * reach),
            V(0.22f + spread, 0.28f * reach), V(0.15f + (spread * 0.8f), 0.34f * reach), V(0.25f + spread,
                0.36f * reach),
            V(0.16f + (spread * 0.8f), 0.40f * reach), V(0.23f + (spread * 0.9f), 0.46f * reach),
            V(0.13f + (spread * 0.65f), 0.43f * reach), V(0.08f + (spread * 0.4f), 0.35f * reach),
            V(0.03f + (spread * 0.2f), 0.26f * reach), V(0.01f, 0.12f),
        ];
        Shape frond = Slab(MaterialSlot.Trim, 0.022f, 0.005f, plume);
        u.Rigid("body", frond, At(0f, 0f, 0.015f) * frame);
        u.Rigid("body", frond, At(0f, 0f, 0.015f) * Mirror * frame);
    }

    private static void MothCrown(UnitBuild u, float crownY)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "crown", new Vector3(0f, crownY, 0f));
        u.Rigid("crown", Tube(MaterialSlot.Armor, [new(0f, -0.32f, -0.02f), new(0f, -0.15f, -0.01f), new(0f, 0f, 0f)],
            [0.05f, 0.044f, 0.04f], 8), frame);
        MothCorona(u, crownY, radius: 0.085f, rays: 8, longRay: 0.085f, shortRay: 0.05f, bone: "crown");

        Vector2[] winglet =
        [
            V(0.04f, 0.02f), V(0.18f, 0.12f), V(0.36f, 0.22f), V(0.33f, 0.08f), V(0.25f, 0.04f), V(0.26f, -0.04f),
                V(0.04f, -0.02f),
        ];
        Shape wing = Slab(MaterialSlot.Cloth, 0.026f, 0.006f, winglet);
        Shape rib = Tube(MaterialSlot.Trim, [new(0.05f, 0.015f, 0.016f), new(0.20f, 0.10f, 0.016f), new(0.32f, 0.18f,
            0.016f)], 0.014f, 6);
        foreach (float side in new[] { 1f, -1f })
        {
            Matrix4x4 flip = side < 0f ? Mirror * frame : frame;
            u.Rigid("crown", wing, At(0f, 0f, -0.01f) * flip);
            u.Rigid("crown", rib, flip);
            u.Rigid("crown", Slab(MaterialSlot.Energy, 0.018f, 0.004f, Polygons.Regular(10, 0.032f)), At(0.26f, 0.10f,
                0.004f) * flip);
        }
    }
}
