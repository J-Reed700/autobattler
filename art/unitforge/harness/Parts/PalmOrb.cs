using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>A small glowing orb held just off an open palm.</summary>
public sealed record PalmOrb : IPart
{
    public string Hand { get; init; } = "hand.R";

    public MaterialSlot Material { get; init; } = MaterialSlot.Energy;

    public float Radius { get; init; } = 0.035f;

    public void Attach(UnitBuild u) => u.Rigid(Hand, Ball(Material, Radius, 10), u.Rig.Place(Hand, 1.1f, new Vector3(0, 0, 0.05f)));
}
