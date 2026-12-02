using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A floater's four oral arms: two mirrored pairs of pointed straps hanging from the mouth under its bell, each tip curled
/// outward. The inner pair hangs almost straight down with a gap between them, and the outer pair roots just behind it and
/// leans well out, so the four fan apart like a squid's arms: two arms hanging alone read as legs, arms fused into one
/// column read as a robe, and arms all at one slant read as a comb of parallel lines. Each is a flat strap lying broad
/// across the seat's forward axis, so a seat squared to the viewer shows them broadside, tapering from three pixels to
/// one with a smooth edge: a frilled edge catches the rim light as a row of loose specks. A jellyfish's oral arms, a
/// polyp's feeding fronds, a drifting horror's grasping lappets.
/// </summary>
public sealed record OralArms : IPart
{
    /// <summary>How far each arm narrows before its point, as a share of its root width: thinner than a pixel, it breaks into dashes.</summary>
    private const float Taper = 0.6f;

    /// <summary>
    /// How far each tip curls outward past the arm's line, as a share of <see cref="Reach"/>: arms hanging straight, or
    /// swaying in an S, close up into two clumps under the bell at board size.
    /// </summary>
    private const float Curl = 0.15f;

    /// <summary>
    /// Each pair: where its right arm roots, as (out, back) shares of <see cref="Width"/> from the middle of the mouth, and
    /// how far it leans out from straight down, in degrees. The inner arms hang a gap apart, the outer ones root just behind
    /// them and lean well out: leaning less, the pairs merge.
    /// </summary>
    private static readonly (Vector2 Root, float Lean)[] Pairs = [(V(1.6f, 0f), 6f), (V(2.2f, 1f), 25f)];

    /// <summary>The bone they ride, turned so the arms' midplane faces where the design wants; the identity seat faces +Z.</summary>
    public Seat Seat { get; init; } = Seat.On("body");

    /// <summary>
    /// The middle of the mouth; the arms hang either side of it. Set it a little up inside the bell, so the roots hide behind
    /// the rim: rooted at the rim's front, the arms climb over whatever is lit there once the bell leans to the viewer.
    /// </summary>
    public required Vector3 Mouth { get; init; }

    /// <summary>Each arm's length from its root.</summary>
    public required float Reach { get; init; }

    /// <summary>Each arm's half-width at its root.</summary>
    public float Width { get; init; } = 0.06f;

    public MaterialSlot Slot { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        foreach ((Vector2 root, float lean) in Pairs) Seat.Pair(u, Arm(Mouth + new Vector3(root.X * Width, 0, -root.Y * Width), lean * MathF.PI / 180f), Id);
    }

    /// <summary>The right arm of a pair, from <paramref name="root"/> leaning out by <paramref name="lean"/> radians to a tip curled outward.</summary>
    private Shape Arm(Vector3 root, float lean)
    {
        const int points = 9;
        Vector3 down = new(MathF.Sin(lean), -MathF.Cos(lean), 0), outward = new(MathF.Cos(lean), MathF.Sin(lean), 0);
        Vector3[] path = new Curve(root, root + (down * Reach * 0.5f), root + (down * Reach * 0.9f), root + (down * Reach) + (outward * Reach * Curl)).Path(points);
        float[] radii = [.. Enumerable.Range(0, points).Select(i => i == points - 1 ? 0.004f : Width * (1f - (Taper * i / (points - 2f))))];
        return Tube(Slot, path, radii, 6, flatten: 0.4f, up: Vector3.UnitZ);
    }
}
