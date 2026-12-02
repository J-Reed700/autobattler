using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A crest of clock hands fanned from a small gear on the crown: the longest stands in the middle and the rest lean out
/// to either side, the whole fan facing forward and swept back off the head. A champion's crowning shape for a hood or a
/// helm.
/// </summary>
public sealed record HandCrest : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>Where the hands meet, in the head's bind space.</summary>
    public Vector3 Hub { get; init; } = new(0, 1.8f, -0.05f);

    public int Count { get; init; } = 3;

    /// <summary>The middle hand's length; the others are a little shorter.</summary>
    public float Length { get; init; } = 0.3f;

    /// <summary>Degrees between neighbouring hands.</summary>
    public float Spread { get; init; } = 38f;

    /// <summary>Degrees the fan leans back from upright.</summary>
    public float Sweep { get; init; } = 40f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fan = Rot(-Sweep) * At(Hub);
        for (int k = 0; k < Count; k++)
        {
            float offset = k - ((Count - 1) / 2f), length = Length * (1f - (0.2f * MathF.Abs(offset)));
            Matrix4x4 hand = Matrix4x4.CreateRotationZ(-offset * Spread * MathF.PI / 180f) * fan;
            Seat.Rigid(u, Clockwork.Hand(Metal, length, length * 0.14f, 0.018f), hand);
        }
        Seat.Rigid(u, Clockwork.Gear(Metal, 0.045f, 8, 0.014f, 0.022f), fan);
    }
}
