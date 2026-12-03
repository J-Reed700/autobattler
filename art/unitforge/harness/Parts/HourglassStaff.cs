using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A gilt chronometer hourglass lantern-staff gripped in <see cref="Hand"/> along <see cref="Aim"/>: a dark gunmetal
/// shaft thinned inside the fist and shod with a gilt butt cap, crowned by a gilt lantern frame cradling a glowing
/// hourglass of sand. <see cref="DoubleRing"/> adds a concentric halo ring around the lantern for elite ranks;
/// <see cref="Sunburst"/> adds radiating gilt spikes for a champion.
/// </summary>
public sealed record HourglassStaff : IPart
{
    private const float HaftRadius = 0.015f;

    /// <summary>Hand bone gripping the staff.</summary>
    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction the shaft runs from butt to lantern head in stance space.</summary>
    public Vector3 Aim { get; init; } = new(-0.14f, 1f, 0.10f);

    /// <summary>Shaft reach below and above the fist.</summary>
    public float Below { get; init; } = 0.72f;

    public float Above { get; init; } = 0.68f;

    /// <summary>Scale multiplier for the hourglass lantern head.</summary>
    public float Scale { get; init; } = 1f;

    /// <summary>Adds an outer concentric gilt ring around the hourglass lantern (elite/champion).</summary>
    public bool DoubleRing { get; init; }

    /// <summary>Adds radiating gilt sunburst spikes around the lantern crown (champion).</summary>
    public bool Sunburst { get; init; }

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Gilt { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Sand { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        Vector3[] pts =
        [
            new(0f, -Below, 0f), new(0f, -0.07f, 0f), new(0f, -0.055f, 0f),
            new(0f, 0.055f, 0f), new(0f, 0.07f, 0f), new(0f, Above, 0f),
        ];
        u.Rigid(Hand, Tube(Shaft, pts, [0.022f, 0.022f, HaftRadius, HaftRadius, 0.022f, 0.024f], 8), fist);
        u.Rigid(Hand, Cyl(Gilt, 0.032f, 0.045f, 8), At(0f, -Below + 0.02f, 0f) * fist);

        Matrix4x4 head = StanceSpace.TurnedToward(u, Hand, fist, ScreenPlane.Toward(u));
        float s = Scale;
        float cy = Above + (0.14f * s);
        Matrix4x4 centre = At(0f, cy, 0f) * head;
        u.Rigid(Hand, Torus.Of(Gilt, 0.12f * s, 0.018f * s, 20, 7).Moved(Rot(90f)), centre);
        u.Rigid(Hand, Tube(Sand, [new(0f, -0.09f * s, 0f), new(0f, 0f, 0f), new(0f, 0.09f * s, 0f)],
            [0.048f * s, 0.014f * s, 0.048f * s], 8), centre);
        foreach (float sy in new[] { -1f, 1f })
        {
            u.Rigid(Hand, Cyl(Gilt, 0.058f * s, 0.022f * s, 10), At(0f, sy * 0.10f * s, 0f) * centre);
        }
        AttachUpgrades(u, centre, s);
    }

    private void AttachUpgrades(UnitBuild u, Matrix4x4 centre, float s)
    {
        if (DoubleRing)
        {
            u.Rigid(Hand, Torus.Of(Gilt, 0.165f * s, 0.016f * s, 24, 6).Moved(Rot(90f)), centre);
            u.Rigid(Hand, Spike(Gilt, 0.028f * s, 0.11f * s, 6), At(0f, 0.18f * s, 0f) * centre);
        }
        if (!Sunburst) return;
        for (int k = 0; k < 6; k++)
        {
            float a = MathF.Tau * k / 6f;
            float r = 0.165f * s;
            u.Rigid(Hand, Spike(Gilt, 0.018f * s, 0.085f * s, 4)
                .Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f)) * At(r * MathF.Cos(a), r * MathF.Sin(a), 0f)),
                centre);
        }
    }
}
