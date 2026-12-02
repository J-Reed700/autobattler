using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// Where a part sits: the bone it rides and a move applied to it in bind space. Parts are drawn where they belong on the
/// standard rig, so the identity move leaves them there; <see cref="Resized"/> scales a part about a pivot and shifts it,
/// and <see cref="Then"/> adds any other move, so a bigger skull, a hunched head or a beast's second head reuses one drawing.
/// </summary>
public sealed record Seat(string Bone, Matrix4x4 Move)
{
    private static readonly Vector3 Flip = new(-1, 1, 1);

    public static Seat On(string bone) => new(bone, Matrix4x4.Identity);

    /// <summary>This seat scaled by <paramref name="size"/> about <paramref name="pivot"/>, then shifted by <paramref name="shift"/>.</summary>
    public Seat Resized(Vector3 pivot, float size, Vector3 shift = default) =>
        Then(Matrix4x4.CreateScale(size, pivot) * Matrix4x4.CreateTranslation(shift));

    /// <summary>This seat followed by <paramref name="move"/>.</summary>
    public Seat Then(Matrix4x4 move) => this with { Move = Move * move };

    /// <summary>The same move on another bone: a jaw riding beside its skull.</summary>
    public Seat Beside(string bone) => this with { Bone = bone };

    public void Rigid(UnitBuild u, Shape shape, Matrix4x4 place) => u.Rigid(Bone, shape, place * Move);

    /// <summary>
    /// A shape and its mirror image. The mirror is taken in the part's own frame, before the move, so both halves follow a
    /// turned or shifted seat; a left-side bone hands the mirror image to its right-side partner.
    /// </summary>
    public void Pair(UnitBuild u, Shape shape, Matrix4x4 place)
    {
        u.Rigid(Bone, shape, place * Move);
        u.Rigid(Partner, shape, place * Kit.Mirror * Move);
    }

    public void Face(UnitBuild u, FaceMark m) =>
        u.Face(Bone, Vector3.Transform(m.At, Move), Vector3.TransformNormal(m.Normal, Move), m.Draw);

    /// <summary>A face mark and its mirror image with every stamp flipped, mirrored like <see cref="Pair"/>.</summary>
    public void FacePair(UnitBuild u, FaceMark m)
    {
        Face(u, m);
        u.Face(Partner, Vector3.Transform(m.At * Flip, Move), Vector3.TransformNormal(m.Normal * Flip, Move), m.Draw.Flipped());
    }

    private string Partner => Bone.Replace(".L", ".R", StringComparison.Ordinal);
}
