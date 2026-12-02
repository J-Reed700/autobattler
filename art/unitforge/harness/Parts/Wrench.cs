using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A big open-ended wrench gripped in <see cref="Hand"/> just under its jaw and planted on the ground: the handle runs from
/// the fist down to the floor, so its length comes from where the stance puts the fist, and the jaw stands above the fist,
/// a round head on a flared throat with a square-tipped slot, its mouth turned a little off straight up. The wrench turns
/// its flat toward <see cref="Facing"/>, so the jaw's outline reads from the token's side of the board.
/// </summary>
public sealed record Wrench : IPart
{
    /// <summary>The slot's half-width, as a share of the jaw's radius.</summary>
    private const float SlotHalf = 0.4f;

    /// <summary>How high the jaw's square tips stand above its middle, as a share of its radius.</summary>
    private const float TipRise = 0.72f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>The handle's line in the stance, from the planted end up through the fist toward the jaw.</summary>
    public Vector3 Aim { get; init; } = new(0.15f, 1f, -0.1f);

    /// <summary>The jaw's outer radius.</summary>
    public float Jaw { get; init; } = 0.1f;

    /// <summary>
    /// Degrees the jaw's mouth turns from straight up, toward the viewer's left (negative turns it right): a mouth a little
    /// to the side reads as a wrench, one straight up as a crutch's fork, one well over as a hook.
    /// </summary>
    public float Mouth { get; init; } = 25f;

    /// <summary>The way the wrench's flat faces, in the stance: the viewer, by default.</summary>
    public Vector3 Facing { get; init; } = new(0.43f, 0.25f, 0.87f);

    public MaterialSlot Metal { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The band round the neck above the fist.</summary>
    public MaterialSlot Band { get; init; } = MaterialSlot.Trim;

    /// <summary>When set, a hammer poll of this metal stands out of the jaw's head on the side away from the mouth: a hammer-wrench.</summary>
    public MaterialSlot? Poll { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        Matrix4x4 flat = StanceSpace.TurnedToward(u, Hand, fist, Facing);
        float reach = Reach(u, fist);
        u.Rigid(Hand, Cyl(Metal, 0.016f, 0.15f, 8), At(0, 0.005f, 0) * fist);
        u.Rigid(Hand, Cyl(Band, 0.022f, 0.016f, 10), At(0, 0.072f, 0) * fist);
        u.Rigid(Hand, Box(Metal, 0.048f, reach - 0.065f, 0.024f, 0.006f), At(0, -(reach + 0.065f) / 2f, 0) * flat);
        u.Rigid(Hand, Slab(Metal, 0.03f, 0.006f, Outline()), At(0, 0.065f, 0) * flat);
        if (Poll is { } poll)
        {
            float away = Mouth < 0 ? -1f : 1f, r = Jaw;
            Matrix4x4 head = At(away * (r + 0.05f), 0.065f + r + 0.05f, 0) * flat;
            u.Rigid(Hand, Box(poll, 0.12f, r * 0.5f, 0.05f, 0.008f), head);
            u.Rigid(Hand, Box(poll, 0.04f, r * 1.05f, 0.06f, 0.008f), At(away * 0.06f, 0, 0) * head);
        }
    }

    /// <summary>
    /// The jaw's outline, its foot on the neck: a round head on a flared throat, with a square-tipped slot cut into its top
    /// as deep as it is wide, the slot turned <see cref="Mouth"/> degrees off straight up.
    /// </summary>
    private Vector2[] Outline()
    {
        float r = Jaw, turn = Mouth * MathF.PI / 180f, tip = MathF.Acos(MathF.Sqrt(1f - (TipRise * TipRise))), throat = MathF.Asin(0.45f);
        var centre = V(0, r + 0.05f);
        var outline = new List<Vector2>();
        Arc(outline, centre, r, tip + turn, (-MathF.PI / 2f) + throat);
        outline.AddRange([V(0.024f, 0), V(-0.024f, 0)]);
        Arc(outline, centre, r, (-MathF.PI / 2f) - throat, -MathF.PI - tip + turn);
        Matrix3x2 slot = Matrix3x2.CreateRotation(turn) * Matrix3x2.CreateTranslation(centre);
        outline.Add(Vector2.Transform(V(-SlotHalf * r, TipRise * r), slot));
        for (int k = 0; k <= 8; k++)
        {
            float a = MathF.PI + (k * MathF.PI / 8f);
            outline.Add(Vector2.Transform(V(SlotHalf * r * MathF.Cos(a), (0.1f * r) + (SlotHalf * r * MathF.Sin(a))), slot));
        }
        outline.Add(Vector2.Transform(V(SlotHalf * r, TipRise * r), slot));
        return [.. outline];
    }

    /// <summary>Adds points round a circle from one angle to another, in radians.</summary>
    private static void Arc(List<Vector2> outline, Vector2 centre, float r, float from, float to)
    {
        for (int k = 0; k <= 10; k++)
        {
            float a = from + ((to - from) * k / 10f);
            outline.Add(centre + V(r * MathF.Cos(a), r * MathF.Sin(a)));
        }
    }

    /// <summary>How far down the handle runs from the fist to the floor, in the fist's frame.</summary>
    private float Reach(UnitBuild u, Matrix4x4 fist)
    {
        Matrix4x4 posed = fist * StanceSpace.Of(u, Hand);
        Vector3 up = Vector3.TransformNormal(Vector3.UnitY, posed);
        return posed.Translation.Y / up.Y;
    }
}
