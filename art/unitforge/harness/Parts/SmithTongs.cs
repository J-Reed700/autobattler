using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A smith's long tongs gripped in <see cref="Hand"/> and held out along <see cref="Aim"/>, pinching the end of a glowing
/// bar of hot metal that runs on out of the jaws: two reins splayed apart below the fist, a rivet at the pivot, and two
/// jaws bowing open and closing on either side of the bar. The tongs
/// lie flat to <see cref="Facing"/>, the viewer by default, so both reins and both jaws show: seen edge-on they close into
/// one shaft and the bar reads as a paddle on a stick.
/// </summary>
public sealed record SmithTongs : IPart
{
    public string Hand { get; init; } = "hand.L";

    public Vector3 Aim { get; init; } = new(0.55f, -0.55f, 0.6f);

    /// <summary>The way the tongs' flat side faces, in the unit's stance.</summary>
    public Vector3 Facing { get; init; } = new(0.43f, 0.25f, 0.87f);

    /// <summary>From the fist to the jaws' bite on the end of the bar.</summary>
    public float Reach { get; init; } = 0.34f;

    /// <summary>The bar's length out of the jaws; its thickness is a third of that.</summary>
    public float Bar { get; init; } = 0.12f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The hot bar.</summary>
    public MaterialSlot Hot { get; init; } = MaterialSlot.Lava;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = StanceSpace.TurnedToward(u, Hand, Hands.Grip(u, Hand, Aim), Facing);
        float pivot = Reach * 0.5f, flank = (Bar / 6f) + 0.008f, gape = flank + 0.014f;
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3[] rein = [new(s * 0.03f, -0.12f, 0), new(s * 0.012f, -0.04f, 0), new(s * 0.008f, 0.06f, 0), new(s * 0.006f, pivot, 0)];
            u.Rigid(Hand, Tube(Metal, rein, [0.008f, 0.0075f, 0.007f, 0.007f], 6), fist);
            Vector3[] jaw = [new(s * 0.006f, pivot, 0), new(s * gape, float.Lerp(pivot, Reach, 0.6f), 0), new(s * flank, Reach, 0), new(s * flank, Reach + 0.03f, 0)];
            u.Rigid(Hand, Tube(Metal, jaw, [0.0085f, 0.008f, 0.0075f, 0.0075f], 6), fist);
        }
        u.Rigid(Hand, Ball(Metal, 0.015f, 0.015f, 0.015f, 8, 4), At(0, pivot, 0) * fist);
        u.Rigid(Hand, Box(Hot, Bar / 3f, Bar, Bar / 3f, 0.008f), At(0, Reach + (Bar / 2f) - 0.005f, 0) * fist);
    }
}
