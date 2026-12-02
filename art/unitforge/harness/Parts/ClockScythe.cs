using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A war-scythe whose blade is an elongated clock hand, held in <see cref="Hand"/> along <see cref="Aim"/>: a dark
/// haft thinned inside the fist and thickened outside it, shod in a butt cap and optional gilt shaft bands, crowned by
/// a toothed gear hub with a counterweight ring behind it and a sweeping spade-tipped blade reaching toward
/// <see cref="Swing"/>. The hand grips it (<see cref="Hands.Grip"/>).
/// </summary>
public sealed record ClockScythe : IPart
{
    private const float HaftRadius = 0.016f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>The direction the haft runs from butt to crown, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.22f, 1f, 0.1f);

    /// <summary>The direction the scythe blade sweeps out from the haft, in the unit's stance.</summary>
    public Vector3 Swing { get; init; } = new(-1f, 0f, 0.3f);

    public float Below { get; init; } = 0.65f;

    public float Above { get; init; } = 0.78f;

    /// <summary>How far the clock-hand blade sweeps out from the hub.</summary>
    public float BladeLength { get; init; } = 0.62f;

    /// <summary>The blade's widest breadth at its spade swell.</summary>
    public float BladeWidth { get; init; } = 0.13f;

    public MaterialSlot Haft { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Trim;

    /// <summary>The glowing cutting bevel along the blade's sweep, or null for bare metal.</summary>
    public MaterialSlot? Edge { get; init; } = MaterialSlot.Energy;

    /// <summary>Adds broad gilt bands along the haft for an upgraded rank.</summary>
    public bool Banded { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        Shaft(u, fist);
        Vector3 reach = Vector3.Normalize(LimbFrame.InFrame(u, Hand, fist, Swing) with { Y = 0 });
        Vector3 side = Vector3.Cross(reach, Vector3.UnitY);
        Matrix4x4 plane = new Matrix4x4(reach.X, reach.Y, reach.Z, 0, 0, 1, 0, 0, side.X, side.Y, side.Z, 0, 0, 0, 0,
            1) * fist;
        Matrix4x4 head = At(0, Above, 0) * plane;
        u.Rigid(Hand, Clockwork.Gear(Fittings, 0.056f, 8, 0.02f, 0.026f), head);
        u.Rigid(Hand, Box(Fittings, 0.1f, 0.03f, 0.02f, 0.005f), At(-0.055f, 0f, 0) * head);
        u.Rigid(Hand, Torus.Of(Fittings, 0.048f, 0.014f, 14, 6), At(-0.14f, 0f, 0) * head);
        ScytheBlade(u, head);
    }

    /// <summary>The haft, thinned inside the fist and flared beyond it, with butt cap and optional bands.</summary>
    private void Shaft(UnitBuild u, Matrix4x4 fist)
    {
        Vector3[] pts = [new(0, -Below, 0), new(0, -0.07f, 0), new(0, -0.055f, 0), new(0, 0.055f, 0), new(0, 0.07f, 0),
            new(0, Above, 0)];
        float[] radii = [0.022f, 0.022f, HaftRadius, HaftRadius, 0.022f, 0.022f];
        u.Rigid(Hand, Tube(Haft, pts, radii, 8), fist);
        u.Rigid(Hand, Cyl(Fittings, 0.03f, 0.045f, 8), At(0, -Below + 0.02f, 0) * fist);
        if (!Banded) return;
        foreach (float y in new[] { -Below * 0.55f, Above * 0.42f, Above * 0.78f })
        {
            u.Rigid(Hand, Cyl(Fittings, 0.029f, 0.045f, 8), At(0, y, 0) * fist);
        }
    }

    /// <summary>The sweeping clock-hand blade curving out and down from the gear hub, with a sharp spade tip.</summary>
    private void ScytheBlade(UnitBuild u, Matrix4x4 head)
    {
        float l = BladeLength, w = BladeWidth;
        Vector2[] outline =
        [
            V(0.02f, 0.036f), V(0.32f * l, 0.06f), V(0.68f * l, 0.01f),
            V(0.84f * l, 0.01f + (w * 0.42f)), V(l, -0.26f * l),
            V(0.74f * l, -0.18f * l - (w * 0.52f)), V(0.64f * l, -0.09f * l - (w * 0.35f)),
            V(0.3f * l, -0.025f - (w * 0.18f)), V(0.02f, -0.032f),
        ];
        u.Rigid(Hand, Slab(Blade, 0.02f, 0.006f, outline), head);
        if (Edge is not { } edge) return;
        Vector3[] cut =
        [
            new(0.08f * l, -0.03f, 0), new(0.3f * l, -0.025f - (w * 0.18f), 0),
            new(0.64f * l, -0.09f * l - (w * 0.35f), 0), new(0.74f * l, -0.18f * l - (w * 0.52f), 0),
            new(0.98f * l, -0.26f * l, 0),
        ];
        u.Rigid(Hand, Tube(edge, cut, 0.015f, 6, 0.55f, Vector3.UnitZ), head);
    }
}
