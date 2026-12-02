using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A polearm held in <see cref="Hand"/> along <see cref="Aim"/>: a haft shod in gilt, a gilt gear where the head meets
/// the haft, and a flat head drawn from <see cref="Outline"/> rising from the gear. An <see cref="Axe"/> adds a crescent
/// blade bound along the shaft under the gear by two gilt langets, its honed belly facing <see cref="Swing"/>, and a
/// <see cref="Fluke"/> a back spike opposite it. Head and axe lie flat in the swing plane, so turn Swing across the view
/// to show them square. A blade bound along the shaft reads as an axe at board size, where one hung from a crook under a
/// crossbar reads as a ship's anchor; an axe in the body's own colour reads as a shield, so give it steel. The hand grips
/// it (<see cref="Hands.Grip"/>).
/// </summary>
public sealed record GearPolearm : IPart
{
    /// <summary>A spear's leaf point.</summary>
    public static Vector2[] Spear => [V(-0.45f, 0f), V(0.45f, 0f), V(1f, 0.3f), V(0f, 1f), V(-1f, 0.3f)];

    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(0f, 1f, 0f);

    /// <summary>The way the head's edge and the axe's belly face from the haft, in the unit's stance.</summary>
    public Vector3 Swing { get; init; } = new(-1f, 0f, 0.2f);

    /// <summary>The haft's length below the fist, and up to the gear.</summary>
    public float Below { get; init; } = 0.8f;

    public float Above { get; init; } = 0.8f;

    /// <summary>
    /// The head's outline as (across, along): across in half-widths, positive on the <see cref="Swing"/> side, and along
    /// as a share of the head's length from the gear. Run it round from the gear on one side to the gear on the other.
    /// </summary>
    public IReadOnlyList<Vector2> Outline { get; init; } = Spear;

    /// <summary>The head's length past the gear and its width.</summary>
    public Vector2 Head { get; init; } = new(0.16f, 0.08f);

    /// <summary>The head's metal.</summary>
    public MaterialSlot Point { get; init; } = MaterialSlot.Bone;

    /// <summary>The axe blade's height along the shaft and its reach out from it, or none.</summary>
    public Vector2? Axe { get; init; }

    public MaterialSlot Haft { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The butt cap, the langets and the gear.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    /// <summary>The axe blade and the fluke.</summary>
    public MaterialSlot Steel { get; init; } = MaterialSlot.Bone;

    /// <summary>The axe blade's honed belly.</summary>
    public MaterialSlot Edge { get; init; } = MaterialSlot.Bone;

    /// <summary>How far the haft sinks behind the axe blade's face, so the haft runs behind the blade instead of across it.</summary>
    public float HaftSink { get; init; }

    /// <summary>The reach of a back spike opposite the axe, hooked down at its tip; none by default.</summary>
    public float Fluke { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Haft, [new(0, -Below, 0), new(0, Above, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Cyl(Fittings, 0.026f, 0.036f, 8), At(0, -Below + 0.03f, 0) * fist);
        Vector3 reach = Vector3.Normalize(LimbFrame.InFrame(u, Hand, fist, Swing) with { Y = 0 });
        Vector3 side = Vector3.Cross(reach, Vector3.UnitY);
        Matrix4x4 plane = new Matrix4x4(reach.X, reach.Y, reach.Z, 0, 0, 1, 0, 0, side.X, side.Y, side.Z, 0, 0, 0, 0, 1) * fist;
        u.Rigid(Hand, Clockwork.Gear(Fittings, 0.05f, 8, 0.02f, 0.024f), At(0, Above, 0) * plane);
        float w = Head.Y / 2f;
        u.Rigid(Hand, Slab(Point, 0.022f, 0.007f, [.. Outline.Select(p => V(p.X * w, Above + 0.04f + (p.Y * Head.X)))]), plane);
        if (Axe is { } axe) AxeBlade(u, axe, At(0, Above - 0.05f - (axe.X / 2f), -HaftSink) * plane);
        if (Fluke > 0f) u.Rigid(Hand, Slab(Steel, 0.022f, 0.007f, V(0, 0.05f), V(-Fluke, 0.01f), V(-Fluke * 1.05f, -0.04f), V(-Fluke * 0.8f, -0.01f), V(0, -0.04f)), At(0, Above - 0.12f, 0) * plane);
    }

    /// <summary>
    /// The axe blade, <paramref name="size"/> high and wide, on its plane at <paramref name="place"/> (x out along the
    /// belly, y up the shaft): its back bound to the shaft, a beard hooking down at its foot, the belly swelling out below
    /// the middle and sweeping up to a point that rises toward the head; then its honed belly and its two langets.
    /// </summary>
    private void AxeBlade(UnitBuild u, Vector2 size, Matrix4x4 place)
    {
        float h = size.X / 2f, w = size.Y;
        Vector2[] belly = [V(0.3f * w, -h), V(0.62f * w, -0.86f * h), V(0.88f * w, -0.56f * h), V(w, -0.16f * h), V(0.96f * w, 0.24f * h), V(0.74f * w, 0.6f * h), V(0.42f * w, 0.86f * h), V(0.12f * w, h)];
        Vector2[] outline = [V(0, 0.82f * h), V(0, -0.7f * h), V(0.14f * w, -0.8f * h), .. belly];
        u.Rigid(Hand, Slab(Steel, 0.022f, 0.007f, outline), place);
        u.Rigid(Hand, Tube(Edge, [.. belly.Select(p => new Vector3(p.X, p.Y, 0))], 0.013f, 5, 0.6f, Vector3.UnitZ), place);
        foreach (float y in new[] { -0.5f * h, 0.5f * h }) u.Rigid(Hand, Cyl(Fittings, 0.026f, 0.04f, 8), At(0, y, 0) * place);
    }
}
