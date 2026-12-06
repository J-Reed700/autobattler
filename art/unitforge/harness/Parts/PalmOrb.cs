using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>A small glowing orb held just off an open palm.</summary>
public sealed record PalmOrb : IPart
{
    public string Hand { get; init; } = "hand.R";

    public MaterialSlot Material { get; init; } = MaterialSlot.Energy;

    public float Radius { get; init; } = 0.035f;

    /// <summary>Offset in hand-local space; raise above the palm so fingers cradle underneath cleanly.</summary>
    public Vector3 Offset { get; init; } = new(0, 0, 0.05f);

    /// <summary>Optional metallic ring circling the floating orb.</summary>
    public MaterialSlot? Ring { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 at = u.Rig.Place(Hand, 1.1f, Offset);
        u.Rigid(Hand, Ball(Material, Radius, 12), at);
        if (Ring is { } ringSlot)
        {
            float r = Radius * 1.38f;
            Vector3[] pts = [.. Enumerable.Range(0, 21).Select(k =>
            {
                float a = MathF.Tau * k / 20f;
                return new Vector3(r * MathF.Cos(a), r * MathF.Sin(a) * 0.35f, r * MathF.Sin(a) * 0.94f);
            })];
            u.Rigid(Hand, Tube(ringSlot, pts, 0.010f, 6), at);
        }
    }
}
