using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Mana Relay (<c>mana_relay</c>): an Aegis tripod relay mast carrying a big tilted parabolic dish with a glowing
/// focus crystal and orbiting energy beads. Three angled gunmetal struts planted on cobalt hex foot plates support a
/// white cylindrical mast and gimbal yoke holding a wide tilted parabolic dish (white plate bowl, gold outer rim, six
/// glowing cyan ribs) aimed forward-left toward the enemy, projecting a glowing octahedral crystal flanked by three
/// orbit beads clear at its focus. Elite clads the mast in a cobalt armour sleeve, upgrades the dish to a stepped
/// double gold rim with an armoured back shroud, and bolts heavy armour plates onto the tripod feet and legs;
/// Champion raises a towering hex-crowned antenna spire solidly from the mast/dish crown encircled by a glowing
/// hardlight halo ring.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ManaRelay(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var cyan = new RampStyle(Steps: 5, ShadowDrop: 0.16f, HighlightLift: 0.08f, HueShiftDegrees: 6f,
            ChromaScale: 1.2f);
        var u = new UnitBuild(new StructureRig(0.36f, 0.96f, 2.08f, 0.65f), UnitFaction.Aegis)
            .Standing("Idle", 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#5f86b0", 0.10f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#cfd8e2", 0.12f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d8a948", 0.11f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4a5262", 0.09f, 0.05f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#3ce4f8"), cyan), 0f, 1f,
                true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#88f6ff"), cyan), 0f, 1f,
                true))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(1.0f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        RelayTripod(u, view, elite);
        RelayMast(u, view, elite);
        Matrix4x4 dishAt = RelayDish(u, view, elite);
        RelayFocus(u, dishAt);
        if (champion) RelaySpireCrown(u, view);
        return u;
    }

    private static void RelayTripod(UnitBuild u, Matrix4x4 view, bool elite)
    {
        const float hubY = 0.37f, spreadX = 0.36f, spreadZ = 0.22f, backZ = -0.32f;
        float footR = elite ? 0.15f : 0.12f, footH = elite ? 0.08f : 0.055f;
        float strutR = elite ? 0.052f : 0.044f;

        Shape footPad = Faceted.Slab(MaterialSlot.Armor, 6, Faceted.Viewer, footR, 0f, footH, 0.01f);
        Shape strut = Tube(MaterialSlot.Gunmetal, [new(spreadX, 0.04f, spreadZ), new(0.08f, hubY, 0.04f)], strutR, 8);
        Symmetry.Pair(u, "base", footPad, At(spreadX, 0f, spreadZ), view);
        Symmetry.Pair(u, "base", strut, Id, view);

        u.Rigid("base", footPad, At(0f, 0f, backZ) * view);
        u.Rigid("base", Tube(MaterialSlot.Gunmetal, [new(0f, 0.04f, backZ), new(0f, hubY, -0.05f)], strutR, 8), view);
        u.Rigid("base", Cyl(MaterialSlot.Gunmetal, elite ? 0.15f : 0.125f, 0.12f, 12, 0.012f), At(0f, hubY, 0f) * view);

        if (!elite) return;
        Shape guard = Box(MaterialSlot.Armor, 0.095f, 0.18f, 0.105f, 0.014f);
        Symmetry.Pair(u, "base", guard, Rot(14f, 0f, -38f) * At(spreadX * 0.62f, 0.185f, spreadZ * 0.62f), view);
        Shape toeRim = Faceted.Slab(MaterialSlot.Trim, 6, Faceted.Viewer, footR + 0.015f, 0.018f, 0.045f, 0.006f);
        Symmetry.Pair(u, "base", toeRim, At(spreadX, 0f, spreadZ), view);
        u.Rigid("base", toeRim, At(0f, 0f, backZ) * view);
    }

    private static void RelayMast(UnitBuild u, Matrix4x4 view, bool elite)
    {
        u.Rigid("shaft", Cyl(MaterialSlot.Plate, 0.092f, 0.60f, 14, 0.01f), At(0f, 0.64f, 0f) * view);
        u.Rigid("shaft", Cyl(MaterialSlot.Gunmetal, 0.102f, 0.10f, 12, 0.01f), At(0f, 0.91f, 0f) * view);
        if (!elite) return;
        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Armor, 6, Faceted.Viewer,
            V(0f, 0.42f), V(0.145f, 0.44f), V(0.165f, 0.54f), V(0.165f, 0.80f), V(0.135f, 0.86f), V(0f, 0.86f)),
            view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 6, Faceted.Viewer, 0.13f, 0.175f, 0.81f, 0.87f), view);
    }

    private static Matrix4x4 RelayDish(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float radius = elite ? 0.46f : 0.42f, depth = 0.17f;
        // Aim dish cleanly toward viewer-left and slightly upward so bowl interior, curved back, and crystal read!
        Matrix4x4 dishAt = Rot(-24f, -54f, 0f) * At(0.05f, 1.18f, 0.02f) * view;
        Matrix4x4 bowlRot = Rot(90f, 0f, 0f) * dishAt;
        Vector2[] bowl =
        [
            V(0f, -0.09f), V(radius * 0.42f, -0.075f), V(radius * 0.78f, 0.01f), V(radius, depth),
            V(radius - 0.042f, depth + 0.014f), V(radius * 0.68f, 0.065f), V(radius * 0.30f, 0.012f), V(0f, 0.002f),
        ];
        u.Rigid("crown", Shape.Lathe(MaterialSlot.Plate, bowl, 20, smoothProfile: true), bowlRot);
        u.Rigid("crown", Cyl(MaterialSlot.Gunmetal, 0.135f, 0.12f, 12, 0.012f), At(0f, -0.10f, 0f) * bowlRot);
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, radius - 0.01f, 0.032f, 22, 8), At(0f, depth, 0f) * bowlRot);
        if (elite)
        {
            u.Rigid("crown", Cyl(MaterialSlot.Armor, radius * 0.56f, 0.09f, 12, 0.012f), At(0f, -0.07f, 0f) * bowlRot);
            u.Rigid("crown", Torus.Of(MaterialSlot.Gunmetal, radius + 0.022f, 0.024f, 22, 8),
                At(0f, depth - 0.03f, 0f) * bowlRot);
            u.Rigid("crown", Torus.Of(MaterialSlot.Trim, radius + 0.036f, 0.028f, 22, 8),
                At(0f, depth - 0.058f, 0f) * bowlRot);
        }
        for (int k = 0; k < 6; k++)
        {
            float a = k * MathF.Tau / 6f;
            float cx = MathF.Cos(a), sy = MathF.Sin(a);
            Vector3[] rib =
            [
                new(cx * 0.05f, sy * 0.05f, 0.036f),
                new(cx * radius * 0.52f, sy * radius * 0.52f, (depth * 0.28f) + 0.038f),
                new(cx * (radius - 0.045f), sy * (radius - 0.045f), depth + 0.022f),
            ];
            u.Rigid("crown", Tube(MaterialSlot.Energy, rib, [0.024f, 0.021f, 0.018f], 6), dishAt);
        }
        u.Rigid("crown", Ball(MaterialSlot.Crystal, 0.068f, 10), At(0f, 0f, 0.04f) * dishAt);
        return dishAt;
    }

    private static void RelayFocus(UnitBuild u, Matrix4x4 dishAt)
    {
        Matrix4x4 focus = At(0f, 0f, 0.56f) * dishAt;
        Shape diamond = Faceted.Solid(MaterialSlot.Crystal, 4, 45f, V(0f, -0.13f), V(0.092f, 0f), V(0f, 0.13f));
        u.Rigid("crown", diamond, focus);
        for (int k = 0; k < 3; k++)
        {
            float a = (k * MathF.Tau / 3f) + 0.35f;
            Vector3 orbit = new(MathF.Cos(a) * 0.175f, MathF.Sin(a) * 0.175f, 0f);
            u.Rigid("crown", Ball(MaterialSlot.Energy, 0.042f, 8), At(orbit) * focus);
        }
    }

    private static void RelaySpireCrown(UnitBuild u, Matrix4x4 view)
    {
        // Spire mast rises cleanly behind/above the dish yoke so stalk, socket, crystal, and halo read clearly.
        Matrix4x4 spireAt = At(0.05f, 1.06f, -0.10f) * view;
        u.Rigid("crown", Cyl(MaterialSlot.Gunmetal, 0.085f, 0.22f, 10, 0.01f), At(0f, 0.11f, 0f) * spireAt);
        u.Rigid("crown", Tube(MaterialSlot.Plate, [new(0f, 0.14f, 0f), new(0f, 0.84f, 0f)], [0.056f, 0.038f], 8),
            spireAt);
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.082f, 0.065f, 6, 0.008f), At(0f, 0.62f, 0f) * spireAt);

        Matrix4x4 tipAt = At(0f, 0.82f, 0f) * spireAt;
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Trim, 6, Faceted.Viewer,
            V(0f, 0f), V(0.115f, 0f), V(0.095f, 0.085f), V(0f, 0.085f)), tipAt);
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Crystal, 6, Faceted.Viewer,
            V(0f, 0.06f), V(0.085f, 0.16f), V(0f, 0.42f)), tipAt);

        Matrix4x4 haloAt = Rot(28f, 0f, 0f) * At(0f, 0.14f, 0f) * tipAt;
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 6, Faceted.Viewer, 0.24f, 0.295f, -0.022f, 0.022f),
            haloAt);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Stone, 6, Faceted.Viewer, 0.16f, 0.24f, -0.015f, 0.015f),
            haloAt);
    }
}
