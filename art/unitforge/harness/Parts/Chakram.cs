using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A hollow ring chakram gripped cleanly in <see cref="Hand"/> along <see cref="Aim"/>, with its flat turned toward
/// <see cref="Face"/>. A wrapped crossbar grip sits inside one chord of the ring so the closed fist holds the weapon
/// without clipping the ring, while the hollow blade ring projects outward on the knuckle side.
/// </summary>
public sealed record Chakram : IPart
{
    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = new(0f, 1f, 0f);

    public Vector3 Face { get; init; } = new(0f, 0f, 1f);

    /// <summary>Outer radius of the chakram ring.</summary>
    public float Radius { get; init; } = 0.24f;

    /// <summary>Radial width of the outer blade band.</summary>
    public float BladeWidth { get; init; } = 0.042f;

    /// <summary>Tube radius of the inner neon ring.</summary>
    public float RimTube { get; init; } = 0.014f;

    /// <summary>Number of outer crescent teeth/fins around the perimeter (0 for a smooth ring).</summary>
    public int Teeth { get; init; }

    /// <summary>Length of each outer tooth/blade fin beyond the ring.</summary>
    public float ToothLength { get; init; } = 0.062f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    /// <summary>Material for the outer teeth/crescent blades (defaults to <see cref="Blade"/>).</summary>
    public MaterialSlot? ToothMaterial { get; init; }

    public MaterialSlot Rim { get; init; } = MaterialSlot.Energy;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hold(u);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.085f, 0), new(0, 0.085f, 0)], 0.015f, 7), fist);
        float innerR = Radius - BladeWidth;
        Matrix4x4 ringAt = Rot(90) * At(innerR + 0.008f, 0, 0) * fist;
        Vector2[] profile = [V(innerR, -0.009f), V(Radius, 0f), V(innerR, 0.009f), V(innerR - 0.014f, 0.007f),
            V(innerR - 0.014f, -0.007f), V(innerR, -0.009f)];
        u.Rigid(Hand, Shape.Lathe(Blade, profile, 22, radii: null), ringAt);
        u.Rigid(Hand, Torus.Of(Rim, innerR - 0.016f, RimTube, 22, 8), ringAt);
        // Struts joining the gripped bar to the ring cleanly above and below the fist.
        foreach (float s in new[] { 1f, -1f })
        {
            u.Rigid(Hand, Tube(Grip, [new(0, s * 0.075f, 0), new(0.065f, s * 0.125f, 0)], 0.012f, 6), fist);
        }
        if (Teeth > 0) AttachTeeth(u, fist, innerR + 0.008f);
    }

    private void AttachTeeth(UnitBuild u, Matrix4x4 fist, float cx)
    {
        Matrix4x4 centre = At(cx, 0, 0) * fist;
        MaterialSlot slot = ToothMaterial ?? Blade;
        float len = ToothLength;
        for (int k = 0; k < Teeth; k++)
        {
            float a = MathF.Tau * k / Teeth;
            // Skip the tooth that would collide with the gripped hand on the -X side.
            if (MathF.Cos(a) < -0.78f) continue;
            Shape fin = Slab(slot, 0.012f, 0.003f, V(-0.032f, -0.01f), V(0.032f, -0.01f), V(0.012f, len),
                V(-0.022f, len * 0.75f));
            u.Rigid(Hand, fin, Rot(0, 0, (a * 180f / MathF.PI) - 90f) * At(Radius * MathF.Cos(a),
                Radius * MathF.Sin(a), 0) * centre);
        }
    }

    private Matrix4x4 Hold(UnitBuild u)
    {
        Vector3 face = LimbFrame.InFrame(u, Hand, Hands.Grip(u, Hand, Aim), Face);
        float roll = face.Z == 0f ? 90f : MathF.Atan(face.X / face.Z) * 180f / MathF.PI;
        return Hands.Grip(u, Hand, Aim, roll);
    }
}
