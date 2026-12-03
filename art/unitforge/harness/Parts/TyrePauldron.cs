using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A salvaged rubber tyre arched over one shoulder as a heavy pauldron, bound by an iron strap band. Seated on the
/// clavicle bone (<see cref="Seat"/>) so it stays level and clear of the head even when the arm is raised.
/// </summary>
public sealed record TyrePauldron : IPart
{
    public Seat Seat { get; init; } = Seat.On("shoulder.L");

    /// <summary>The rubber tyre body.</summary>
    public MaterialSlot Rubber { get; init; } = MaterialSlot.Hide;

    /// <summary>The metal binding strap and optional tread armour.</summary>
    public MaterialSlot Strap { get; init; } = MaterialSlot.Armor;

    /// <summary>Scales the tyre arch.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Adds a bolted metal tread guard along the top of the tyre for an elite rank.</summary>
    public bool Armoured { get; init; }

    public void Attach(UnitBuild u)
    {
        float r = 0.115f * Size, tube = 0.044f * Size;
        Matrix4x4 seat = Rot(-66f, 14f, -34f) * At(0.225f, 1.485f, -0.055f);
        Seat.Rigid(u, Torus.Of(Rubber, r, tube, 16, 10), seat);
        Seat.Rigid(u, Torus.Of(Strap, r + 0.004f, tube * 0.42f, 16, 8), At(0, 0.022f * Size, 0) * seat);
        if (Armoured)
        {
            Seat.Rigid(u, Dome(Strap, r * 0.95f, tube * 1.45f, seg: 14, lip: 0.01f), At(0, 0.018f * Size, 0) * seat);
        }
    }
}
