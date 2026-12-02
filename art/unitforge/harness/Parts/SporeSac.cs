using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A swollen sac of light bulging from a crawler's back: one unbroken glowing dome sunk in a cup of dark membrane with a
/// thick lip, so the light reads as something alive and full rather than a lamp or a balloon. Keep the dome whole: dark
/// veins across a glow this small cut it into separate pieces at board size. A spore sac, a brood sac, a venom bladder.
/// </summary>
public sealed record SporeSac : IPart
{
    private const string Bone = "abdomen";

    /// <summary>The radius of the lip round the cup's rim.</summary>
    private const float Lip = 0.038f;

    public required Vector3 Centre { get; init; }

    /// <summary>The sac's half-width, half-height and half-length.</summary>
    public required Vector3 Radii { get; init; }

    /// <summary>How far up the sac the membrane cup reaches, as a share of its height.</summary>
    public float Cup { get; init; } = 0.4f;

    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    public MaterialSlot Membrane { get; init; } = MaterialSlot.Hide;

    public void Attach(UnitBuild u)
    {
        u.Rigid(Bone, Shape.Ellipsoid(Core, Radii, 16, 10), At(Centre));
        float rim = MathF.Asin((2f * Cup) - 1f), h = Radii.Y * 1.04f;
        Vector2[] cup = [.. Enumerable.Range(0, 7).Select(i => -MathF.PI / 2f + ((rim + (MathF.PI / 2f)) * i / 6f)).Select(a => V(MathF.Cos(a), h * MathF.Sin(a))), V(0, h * MathF.Sin(rim))];
        u.Rigid(Bone, Shape.Lathe(Membrane, cup, 16, smoothProfile: true, radii: new Vector2(Radii.X, Radii.Z) * 1.04f), At(Centre));
        Vector3[] lip = [.. Enumerable.Range(0, 25).Select(i => MathF.Tau * i / 24f).Select(a => Centre + new Vector3(Radii.X * 1.04f * MathF.Cos(rim) * MathF.Cos(a), h * MathF.Sin(rim), Radii.Z * 1.04f * MathF.Cos(rim) * MathF.Sin(a)))];
        u.Rigid(Bone, Tube(Membrane, lip, Lip, 6), Id);
    }
}
