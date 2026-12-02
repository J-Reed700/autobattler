using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A brass drafting compass gripped in one fist: a circular hinge head, a short grip stem seated inside the
/// fist, two long tapered legs splayed apart to steel divider tips, and an optional graduated arc brace
/// between the legs.
/// </summary>
public sealed record DraftingCompass : IPart
{
    /// <summary>The hand bone gripping the compass.</summary>
    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction of the compass spine from the fist in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.55f, 0.8f, 0.2f);

    /// <summary>Total length from the hinge head to the divider tips.</summary>
    public float Length { get; init; } = 0.58f;

    /// <summary>Spread angle between the two legs in degrees.</summary>
    public float Spread { get; init; } = 36f;

    /// <summary>Adds a cross-arc brace between the legs when true.</summary>
    public bool ArcBrace { get; init; }

    /// <summary>Adds glowing calibration tips when set.</summary>
    public MaterialSlot? TipGlow { get; init; }

    /// <summary>The brass body, hinge ring, and upper legs.</summary>
    public MaterialSlot Brass { get; init; } = MaterialSlot.Trim;

    /// <summary>The dark grip and steel divider points.</summary>
    public MaterialSlot Steel { get; init; } = MaterialSlot.Plate;

    /// <summary>The handle sleeve inside the fist.</summary>
    public MaterialSlot Grip { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        Matrix4x4 frame = StanceSpace.TurnedToward(u, Hand, fist, ScreenPlane.Toward(u));
        u.Rigid(Hand, Tube(Grip, [new(0f, -0.09f, 0f), new(0f, 0.09f, 0f)], 0.015f, 8), frame);
        Matrix4x4 hinge = At(0f, 0.11f, 0f) * frame;
        u.Rigid(Hand, Torus.Of(Brass, 0.036f, 0.014f, 16, 6).Moved(Rot(90f)), hinge);
        u.Rigid(Hand, Cyl(Steel, 0.016f, 0.036f, 8).Moved(Rot(90f)), hinge);
        float half = Spread * 0.5f * MathF.PI / 180f;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 dir = new(side * MathF.Sin(half), MathF.Cos(half), 0f);
            Vector3 p0 = dir * 0.03f, pMid = dir * (Length * 0.78f), pTip = dir * Length;
            u.Rigid(Hand, Tube(Brass, [p0, pMid], [0.021f, 0.013f], 6), hinge);
            u.Rigid(Hand, Tube(TipGlow ?? Steel, [pMid, pTip], [0.01f, 0.003f], 6), hinge);
        }
        if (!ArcBrace) return;
        float rArc = Length * 0.44f;
        Vector3[] arc = [.. Enumerable.Range(0, 9).Select(k =>
        {
            float a = -half + (2f * half * k / 8f);
            return new Vector3(rArc * MathF.Sin(a), rArc * MathF.Cos(a), 0f);
        })];
        u.Rigid(Hand, Tube(Brass, arc, 0.011f, 6), hinge);
    }
}
