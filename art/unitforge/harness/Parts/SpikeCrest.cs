using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A jagged crest of rebar spikes fanned across the crown of a helm or welding mask. Fans laterally in the head's
/// transverse plane so all spikes separate cleanly in silhouette when the head faces square to the camera.
/// </summary>
public sealed record SpikeCrest : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>Base centre on the crown of the head or mask.</summary>
    public Vector3 Crown { get; init; } = new(0, 1.79f, -0.004f);

    /// <summary>Height of the tallest middle spike.</summary>
    public float Height { get; init; } = 0.25f;

    /// <summary>Number of spikes along the fan.</summary>
    public int Count { get; init; } = 5;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Plate;

    /// <summary>Base weld bar and alternating spikes.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Gold;

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Box(Trim, 0.17f, 0.036f, 0.044f, 0.01f), At(Crown));
        for (int k = 0; k < Count; k++)
        {
            float t = Count > 1 ? (2f * k / (Count - 1)) - 1f : 0f;
            float roll = -t * 48f, h = Height * (1f - (0.22f * MathF.Abs(t)));
            float x = t * 0.072f, y = -0.018f * t * t;
            Matrix4x4 place = Rot(0, 0, roll) * At(Crown + new Vector3(x, y, 0));
            Seat.Rigid(u, Spike(k % 2 == 0 ? Metal : Trim, 0.025f, h, 6), place);
        }
    }
}
