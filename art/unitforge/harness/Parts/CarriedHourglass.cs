using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An hourglass carried in the off hand by its waist, the fist clasped round the glass: two glass bulbs in a gilt frame
/// between wide end caps, glowing sand heaped in the lower bulb and trickling through the waist. It stands upright facing
/// <see cref="Face"/> in the unit's stance, just behind the fist, so the fist shows closed over it. Size it well under
/// the torso: as big as the torso, held beside the arm, it reads as a shield that dwarfs the hand and leaves the hand
/// looking stuck to it.
/// </summary>
public sealed record CarriedHourglass : IPart
{
    /// <summary>How far the glass stands behind the fist's centre, in metres, so the fist covers its waist.</summary>
    private const float Behind = 0.05f;

    /// <summary>The right half of the glass bulbs from the top cap to the waist, (half-width, height) about the waist.</summary>
    private static Vector2[] Bulb => [V(0.25f, 0.5f), V(0.255f, 0.42f), V(0.235f, 0.31f), V(0.18f, 0.19f), V(0.105f, 0.09f), V(0.065f, 0.02f)];

    public string Hand { get; init; } = "hand.L";

    /// <summary>The way the hourglass's face turns, in the unit's stance.</summary>
    public Vector3 Face { get; init; } = new(0.55f, 0.05f, 0.83f);

    /// <summary>The way the top of the hourglass leans, in the unit's stance.</summary>
    public Vector3 Up { get; init; } = new(0f, 1f, -0.08f);

    public float Size { get; init; } = 1f;

    /// <summary>A heavier rim and a solid gilt band across the waist, either side of the fist. No side pillars: thin bars beside the rim read as stray parallel lines at board size.</summary>
    public bool Braced { get; init; }

    /// <summary>A gilt ball finial on a short stem above the top cap and below the bottom one, lengthening the glass's outline at both ends.</summary>
    public bool Finials { get; init; }

    /// <summary>The rim, the end caps and the waist band.</summary>
    public MaterialSlot Frame { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Glass { get; init; } = MaterialSlot.Crystal;

    public MaterialSlot Sand { get; init; } = MaterialSlot.Energy;

    /// <summary>The board behind the glass.</summary>
    public MaterialSlot Backing { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        Hands.Curl(u, Hand, 70f);
        Vector3 grip = Vector3.Lerp(u.Rig.Head[u.Rig[Hand]], u.Rig.Head[u.Rig[$"f_middle.01{Hand[^2..]}"]], 0.5f);
        Matrix4x4 face = Matrix4x4.CreateScale(Size) * At(0, 0, -Behind) * LimbFrame.Facing(u, Hand, grip, Face, Up);
        Vector2[] outline = Outline(1f);
        u.Rigid(Hand, Slab(Backing, 0.03f, 0.008f, outline), face);
        u.Rigid(Hand, Slab(Glass, 0.012f, 0.004f, Outline(0.84f)), At(0, 0, 0.016f) * face);
        Grains(u, face);
        float rim = Braced ? 0.024f : 0.017f;
        Vector3[] loop = [.. outline.Select(p => new Vector3(p.X, p.Y, 0.012f)), new(outline[0].X, outline[0].Y, 0.012f)];
        u.Rigid(Hand, Tube(Frame, loop, rim, 6, 0.7f, Vector3.UnitZ), face);
        foreach (float y in new[] { 0.52f, -0.52f }) u.Rigid(Hand, Box(Frame, 0.62f, 0.07f, 0.075f, 0.014f), At(0, y, 0.004f) * face);
        if (Braced) u.Rigid(Hand, Box(Frame, 0.3f, 0.1f, 0.06f, 0.014f), At(0, 0, 0.01f) * face);
        if (Finials) foreach (float y in new[] { 1f, -1f }) u.Rigid(Hand, Ball(Frame, 0.12f, 0.12f, 0.09f, 10, 6), At(0, 0.72f * y, 0.004f) * face);
    }

    /// <summary>The hourglass outline scaled toward its centre line by <paramref name="inset"/>, clockwise from the top right.</summary>
    private static Vector2[] Outline(float inset)
    {
        Vector2[] half = [.. Bulb.Select(p => V(p.X * inset, float.Min(p.Y, 0.5f - ((1f - inset) * 0.3f)))), .. Bulb.Reverse().Select(p => V(p.X * inset, -float.Min(p.Y, 0.5f - ((1f - inset) * 0.3f))))];
        return [.. half, .. half.Reverse().Select(p => V(-p.X, p.Y))];
    }

    /// <summary>A heap of sand in the lower bulb, a thinner layer still draining in the upper one, and the trickle between.</summary>
    private void Grains(UnitBuild u, Matrix4x4 face)
    {
        u.Rigid(Hand, Slab(Sand, 0.016f, 0.003f, V(-0.2f, -0.4f), V(0.2f, -0.4f), V(0.17f, -0.27f), V(0.05f, -0.19f), V(0, -0.17f), V(-0.05f, -0.19f), V(-0.17f, -0.27f)), At(0, 0, 0.02f) * face);
        u.Rigid(Hand, Slab(Sand, 0.016f, 0.003f, V(-0.13f, 0.17f), V(-0.07f, 0.09f), V(0, 0.05f), V(0.07f, 0.09f), V(0.13f, 0.17f), V(0, 0.15f)), At(0, 0, 0.02f) * face);
        u.Rigid(Hand, Box(Sand, 0.018f, 0.2f, 0.016f, 0.004f), At(0, -0.07f, 0.02f) * face);
    }
}
