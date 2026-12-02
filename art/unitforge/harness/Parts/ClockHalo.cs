using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A clock-face halo hung behind the head: a gilt ring with a bar standing out at each quarter, and two clock hands
/// reaching out from behind the head to the ring unless <see cref="Hands"/> leaves them off. It rides the head's bone like <see cref="Halo"/>, so it stays centred
/// on the face; a crowning shape for a time-keeper. It marks only the quarters: twelve hour bars on a ring this small
/// break into speckle at board size.
/// </summary>
public sealed record ClockHalo : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The ring and the hour bars.</summary>
    public MaterialSlot Material { get; init; } = MaterialSlot.Trim;

    /// <summary>The clock hands, or none: hands reaching out from behind the head beside a crest read as horns.</summary>
    public MaterialSlot? Hands { get; init; } = MaterialSlot.Trim;

    public Vector3 Centre { get; init; } = new(0, 1.7f, -0.2f);

    public float Radius { get; init; } = 0.22f;

    /// <summary>Bars at three, six and nine as well as twelve; off leaves the twelve o'clock bar alone, for a halo with a weapon or shield beside it, where side bars run into them.</summary>
    public bool Quarters { get; init; } = true;

    /// <summary>The hands' angles in degrees clockwise from twelve.</summary>
    public float Hour { get; init; } = 300f;

    public float Minute { get; init; } = 60f;

    public void Attach(UnitBuild u)
    {
        Vector3[] ring = Enumerable.Range(0, 37).Select(k => new Vector3(Radius * MathF.Cos(MathF.Tau * k / 36), Radius * MathF.Sin(MathF.Tau * k / 36), 0)).ToArray();
        Seat.Rigid(u, Tube(Material, ring, 0.016f, 6), At(Centre));
        const float Bar = 0.075f;
        for (int k = 0; k < (Quarters ? 4 : 1); k++)
        {
            Seat.Rigid(u, Box(Material, 0.032f, Bar, 0.014f, 0.003f), At(0, Radius + 0.008f + (Bar / 2), 0) * Turned(k * 90f));
        }
        if (Hands is not { } hands) return;
        Seat.Rigid(u, Clockwork.Hand(hands, Radius * 0.8f, Radius * 0.15f, 0.012f), Turned(Hour));
        Seat.Rigid(u, Clockwork.Hand(hands, Radius * 1.02f, Radius * 0.12f, 0.012f), At(0, 0, 0.012f) * Turned(Minute));
    }

    /// <summary>A turn clockwise from twelve about the halo's centre, by <paramref name="degrees"/>.</summary>
    private Matrix4x4 Turned(float degrees) => Matrix4x4.CreateRotationZ(-degrees * MathF.PI / 180f) * At(Centre);
}
