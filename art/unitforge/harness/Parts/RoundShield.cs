using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A round shield gripped behind its boss and turned along <see cref="Aim"/> in the unit's stance: a board of planks, a metal
/// rim and a domed boss. It curls the hand's fingers round the grip, so give it the off hand.
/// </summary>
public sealed record RoundShield : IPart
{
    public string Hand { get; init; } = "hand.L";

    public Vector3 Aim { get; init; } = new(0.9f, 0.1f, 0.4f);

    public float Radius { get; init; } = 0.23f;

    public MaterialSlot Board { get; init; } = MaterialSlot.Wood;

    /// <summary>The rim and the boss.</summary>
    public MaterialSlot Metal { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The dark joins between the planks.</summary>
    public MaterialSlot Seams { get; init; } = MaterialSlot.Hide;

    public void Attach(UnitBuild u)
    {
        Hands.Curl(u, Hand, 70f);
        Vector3 grip = Vector3.Lerp(u.Rig.Head[u.Rig[Hand]], u.Rig.Head[u.Rig[$"f_middle.01{Hand[^2..]}"]], 0.5f);
        Matrix4x4 face = At(0, 0.075f, 0) * Aimed(u, Hand, At(grip), Aim);
        u.Rigid(Hand, Cyl(Board, Radius, 0.022f, 24), face);
        foreach (float x in new[] { -0.36f, 0.36f })
        {
            float chord = 2f * Radius * MathF.Sqrt(1f - (x * x));
            u.Rigid(Hand, Box(Seams, 0.008f, 0.025f, chord - 0.01f, 0.001f), At(x * Radius, 0, 0) * face);
        }
        u.Rigid(Hand, Shell(Metal, [V(Radius - 0.002f, -0.013f), V(Radius + 0.004f, 0.017f)], 0.016f, 360f, null, 90f, 24), face);
        u.Rigid(Hand, Dome(Metal, 0.06f, 0.038f, seg: 12), At(0, 0.011f, 0) * face);
    }
}
