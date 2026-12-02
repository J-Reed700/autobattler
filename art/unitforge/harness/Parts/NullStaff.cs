using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tall null-clergy staff gripped in <see cref="Hand"/> along <see cref="Aim"/> and planted to the floor: a slender
/// shaft capped by an inverted (down-turned) crescent cradling a pitch-black orb ringed in a glowing halo turned toward
/// the viewer. <see cref="Banded"/> adds shaft rings and a collar sleeve; <see cref="Winged"/> enlarges the crescent
/// and adds outer spikes for champion rank.
/// </summary>
public sealed record NullStaff : IPart
{
    private const float Viewer = 26.565f, Haft = 0.016f, Thick = 0.023f, Fist = 0.055f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the shaft runs upward from the fist in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.08f, 1f, 0.14f);

    /// <summary>Staff height from the floor to the crescent crown.</summary>
    public float Length { get; init; } = 2.02f;

    /// <summary>Radius of the black orb cradled beneath the inverted crescent.</summary>
    public float OrbRadius { get; init; } = 0.095f;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Crescent { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Orb { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>Adds shaft bands and a collar sleeve under the head, for elite variants.</summary>
    public bool Banded { get; init; }

    /// <summary>Widens the crescent and adds flanking finial spikes, for champion variants.</summary>
    public bool Winged { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 aim = Vector3.Normalize(Aim);
        Matrix4x4 fist = Hands.Grip(u, Hand, aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, Hand, fist.Translation), foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, Hand, stance), toFist).Y;
        float below = Along(foot), top = Along(foot + (aim * (Length - (OrbRadius * 2.2f))));
        float[] along = [below, -Fist - 0.01f, -Fist, Fist, Fist + 0.01f, top];
        u.Rigid(Hand, Tube(Shaft, [.. along.Select(y => new Vector3(0, y, 0))],
            [Thick, Thick, Haft, Haft, Thick, Thick], 8), fist);
        if (Banded)
        {
            u.Rigid(Hand, Cyl(Crescent, Thick + 0.012f, 0.2f, 10), At(0, top - 0.16f, 0) * fist);
            u.Rigid(Hand, Cyl(Crescent, Thick + 0.01f, 0.045f, 10), At(0, below + 0.22f, 0) * fist);
        }
        AttachHead(u, LimbFrame.Square(u, Hand, Vector3.Transform(new Vector3(0, top, 0), fist),
            Vector3.UnitZ, aim));
    }

    private void AttachHead(UnitBuild u, Matrix4x4 top)
    {
        Matrix4x4 face = Rot(0, Viewer) * top;
        float r = OrbRadius, arcR = r * 2.1f, cy = r * 1.2f;
        u.Rigid(Hand, Cyl(Crescent, 0.036f, 0.055f, 10), face);
        u.Rigid(Hand, Cyl(Glow, r * 1.32f, 0.032f, 18).Moved(Rot(90f)), At(0, cy, -0.012f) * face);
        u.Rigid(Hand, Ball(Orb, r * 1.02f, 14), At(0, cy, 0.01f) * face);
        Vector3[] horn = [.. Enumerable.Range(0, 15).Select(k =>
        {
            float a = MathF.PI * (-0.18f + (1.36f * k / 14f));
            return new Vector3(arcR * MathF.Cos(a), cy + (arcR * MathF.Sin(a)), 0f);
        })];
        float[] radii = [.. Enumerable.Range(0, 15).Select(k =>
            0.014f + (0.026f * MathF.Sin(MathF.PI * k / 14f)))];
        u.Rigid(Hand, Tube(Crescent, horn, radii, 8), face);
        if (Winged)
        {
            u.Rigid(Hand, Spike(Crescent, 0.036f, r * 1.75f, 6), At(0, cy + arcR, 0) * face);
            foreach (float side in new[] { -1f, 1f })
            {
                u.Rigid(Hand, Spike(Crescent, 0.028f, r * 1.25f, 6),
                    Rot(0, 0, side * -54f) * At(side * arcR * 0.94f, cy + (arcR * 0.36f), 0) * face);
            }
        }
    }
}
