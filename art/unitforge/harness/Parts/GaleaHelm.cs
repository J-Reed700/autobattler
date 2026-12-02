using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A legionary's galea over a <see cref="HumanHead"/>: a rounded bowl from the brow over the crown, a gilded brow band
/// with a short peak, both set high enough to leave the face's eyes clear at board size, a skirt round the sides and
/// back of the head that flares into a neck guard kept behind the head (flared out to the side, its edge stands out past
/// the head as a stray line), and a cheek guard hanging down each side of the face, which stays open between them. The
/// Aegis batch owns the open plumed helm; this is the Forge's Roman one, made to carry a <see cref="TransverseCrest"/>.
/// </summary>
public sealed record GaleaHelm : IPart
{
    /// <summary>The bowl is deeper front to back than it is wide.</summary>
    private static readonly Vector2 Plan = new(1f, 1.08f);

    /// <summary>The bowl's profile as (radius, height), brow to crown, in the head's bind space.</summary>
    private static Vector2[] Bowl => [V(0.096f, 1.735f), V(0.097f, 1.77f), V(0.089f, 1.8f), V(0.068f, 1.828f), V(0.036f, 1.845f), V(0f, 1.85f)];

    /// <summary>A cheek guard's outline, as (back toward the ear, up), round its middle: the front edge cut in under the eye.</summary>
    private static Vector2[] Cheek =>
    [
        V(-0.03f, 0.056f), V(0.042f, 0.056f), V(0.042f, -0.04f), V(0.03f, -0.058f), V(0.008f, -0.066f), V(-0.016f, -0.06f),
        V(-0.03f, -0.044f), V(-0.034f, -0.012f), V(-0.022f, 0.016f), V(-0.026f, 0.04f),
    ];

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Metal { get; init; } = MaterialSlot.Armor;

    /// <summary>The brow band.</summary>
    public MaterialSlot Gilt { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Shape.Lathe(Metal, Bowl, 22, smoothProfile: true, radii: Plan), Id);
        Seat.Rigid(u, Shell(Metal, [V(0.097f, 1.74f), V(0.095f, 1.688f)], 0.012f, 220f, Plan, 270f, 16), Id);
        Seat.Rigid(u, Shell(Metal, [V(0.096f, 1.698f), V(0.122f, 1.656f)], 0.01f, 100f, Plan, 250f, 14), Id);
        Seat.Rigid(u, Shell(Gilt, [V(0.101f, 1.735f), V(0.101f, 1.753f)], 0.01f, 360f, Plan, 90f, 22), Id);
        Seat.Rigid(u, Shell(Metal, [V(0.101f, 1.74f), V(0.116f, 1.735f)], 0.008f, 110f, Plan, 90f, 12), Id);
        foreach (float side in new[] { 1f, -1f })
        {
            Vector2[] outline = [.. Cheek.Select(p => p with { X = p.X * side })];
            Matrix4x4 place = Matrix4x4.CreateRotationY(side * 50f * MathF.PI / 180f) * At(side * 0.07f, 1.668f, 0.046f);
            Seat.Rigid(u, Slab(Metal, 0.012f, 0.004f, outline), place);
        }
    }
}
