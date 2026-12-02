using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A guillotine cleaver held in <see cref="Hand"/>: a wrapped handle running along <see cref="Aim"/>, then the guillotine's
/// weighted bar carrying straight on as the blade's back, and a long blade standing off the bar toward <see cref="Rise"/>,
/// its honed edge slanting from a narrow heel by the handle to a broad tip and glowing along the bevel, a gilt-ringed port
/// cut through it near the tip. The bar stays plain: rivets along it break into specks at board size. The blade's plane
/// holds both directions, so with the default rise it stands edge-up whatever the grip.
/// </summary>
public sealed record GuillotineCleaver : IPart
{
    public string Hand { get; init; } = "hand.L";

    /// <summary>The way the handle runs from the fist toward the blade, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(0.25f, -0.28f, -0.93f);

    /// <summary>The way the blade stands off its bar, edge first, in the unit's stance.</summary>
    public Vector3 Rise { get; init; } = Vector3.UnitY;

    /// <summary>The handle's length from the fist to the blade's heel.</summary>
    public float Handle { get; init; } = 0.26f;

    /// <summary>The blade's length along the bar.</summary>
    public float Length { get; init; } = 1.15f;

    /// <summary>The blade's depth off the bar at the heel, by the handle.</summary>
    public float Heel { get; init; } = 0.14f;

    /// <summary>The blade's depth off the bar at the tip; the edge slants from the heel's depth to this.</summary>
    public float Tip { get; init; } = 0.4f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    /// <summary>The weighted bar, the pommel and the ferrule.</summary>
    public MaterialSlot Bar { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>The honed bevel along the slant.</summary>
    public MaterialSlot Edge { get; init; } = MaterialSlot.Energy;

    /// <summary>The honed band below the edge.</summary>
    public MaterialSlot Bevel { get; init; } = MaterialSlot.Bone;

    /// <summary>The radius of the round port cut through the blade near its tip; none leaves the blade whole.</summary>
    public float? Port { get; init; } = 0.055f;

    /// <summary>The dark seen through the port.</summary>
    public MaterialSlot Hole { get; init; } = MaterialSlot.Abyss;

    /// <summary>The port's ring.</summary>
    public MaterialSlot Ring { get; init; } = MaterialSlot.Trim;

    /// <summary>Square teeth cut along the bar's underside, a gear rack: their count, none by default.</summary>
    public int Rack { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.07f, 0), new(0, Handle, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Ball(Bar, 0.026f, 8), At(0, -0.08f, 0) * fist);
        u.Rigid(Hand, Cyl(Bar, 0.024f, 0.04f, 8), At(0, Handle - 0.03f, 0) * fist);
        Vector3 up = Vector3.Normalize(LimbFrame.InFrame(u, Hand, fist, Rise) with { Y = 0 });
        Vector3 flat = Vector3.Cross(up, Vector3.UnitY);
        Matrix4x4 blade = new Matrix4x4(up.X, up.Y, up.Z, 0, 0, 1, 0, 0, flat.X, flat.Y, flat.Z, 0, 0, 0, 0, 1) * fist;
        float heel = Handle, tip = Handle + Length;
        u.Rigid(Hand, Slab(Blade, 0.022f, 0.006f, V(0.02f, heel), V(0.02f, tip), V(Tip, tip), V(Heel, heel)), blade);
        u.Rigid(Hand, Box(Bar, 0.07f, Length + 0.05f, 0.056f, 0.012f), At(0.02f, heel + (Length / 2f), 0) * blade);
        u.Rigid(Hand, Slab(Bevel, 0.024f, 0.004f, V(Heel - 0.05f, heel), V(Tip - 0.05f, tip), V(Tip, tip), V(Heel, heel)), blade);
        u.Rigid(Hand, Tube(Edge, [new(Heel + 0.004f, heel + 0.004f, 0), new(Tip + 0.004f, tip - 0.004f, 0)], 0.019f, 6, 0.55f, Vector3.UnitZ), blade);
        for (int k = 0; k < Rack; k++) u.Rigid(Hand, Box(Bar, 0.05f, 0.05f, 0.05f, 0.006f), At(-0.03f, heel + ((k + 0.5f) * Length / Rack), 0) * blade);
        if (Port is { } port) Bore(u, blade, new Vector3(0.04f + ((Tip - 0.09f) * 0.5f), tip - 0.16f, 0), port);
    }

    /// <summary>The ringed port at <paramref name="at"/> in the blade's frame.</summary>
    private void Bore(UnitBuild u, Matrix4x4 blade, Vector3 at, float radius)
    {
        Vector2[] round = Enumerable.Range(0, 24).Select(k => k * MathF.Tau / 24f).Select(a => V(at.X + (radius * MathF.Cos(a)), at.Y + (radius * MathF.Sin(a)))).ToArray();
        u.Rigid(Hand, Slab(Hole, 0.028f, 0.002f, round), blade);
        u.Rigid(Hand, Tube(Ring, [.. round.Select(p => new Vector3(p.X, p.Y, 0)), new(round[0].X, round[0].Y, 0)], 0.014f, 6), blade);
    }
}
