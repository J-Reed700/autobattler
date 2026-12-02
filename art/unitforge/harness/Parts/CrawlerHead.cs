using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A crawler's head: a low dark face from the neck to the snout, an eye pit either side on its upper flanks (pin
/// <see cref="Faces.Skitterer"/> to the same seat at <see cref="Eye"/>) and two hooked mandibles of bone hinged at the
/// mouth, flaring open, running on ahead and hooking back in to points that stop well short of each other, so the pair
/// reads as an open pincer and never closes into a ring round the face. Seat it under a shell's front edge, which outlines
/// the back of its crown against a dark ground: the dark face, kept broad, makes the jaws and lit eyes stand out, where a thin lit
/// shield on its crown jitters into a checker at board size and a band round the middle reads as a helmet. The mandibles
/// mirror each other about the head's midplane, or with <see cref="Roll"/> lie in it, one above the other, so seen from
/// the side they spread into a pincer instead of lining up into one pale bill. Drawn along the rig's "head" bone and
/// carried by its seat, so a second head reuses the drawing.
/// </summary>
public sealed record CrawlerHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The head's half-width.</summary>
    public float Width { get; init; } = 0.16f;

    /// <summary>The head's half-height.</summary>
    public float Height { get; init; } = 0.09f;

    /// <summary>Each mandible's length.</summary>
    public float Mandible { get; init; } = 0.22f;

    /// <summary>How far the mandibles flare open, in degrees out from straight ahead.</summary>
    public float Gape { get; init; } = 32f;

    /// <summary>
    /// How far the plane the mandibles open in turns about the head's length, in degrees: 0 opens them side to side, 90
    /// opens them up and down in the head's midplane. Seen from the side, jaws opening side to side line up into one pale
    /// bar or splay into a moustache, one hook forward and one back across the cheek; jaws opening up and down spread into
    /// an open pincer.
    /// </summary>
    public float Roll { get; init; }

    public MaterialSlot Shell { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Jaw { get; init; } = MaterialSlot.Bone;

    public void Attach(UnitBuild u)
    {
        (Vector3 mid, float half) = Body(u.Rig);
        Seat.Rigid(u, Ball(Shell, Width, Height, half, 14, 8), At(mid));
        Vector3 mouth = mid + new Vector3(0, -Height * 0.2f, half * 0.8f);
        Shape jaw = Tube(Jaw, Hook(mouth), [Mandible * 0.085f, Mandible * 0.08f, Mandible * 0.075f, Mandible * 0.06f, 0.004f], 6);
        Matrix4x4 roll = Matrix4x4.CreateRotationZ(Roll * MathF.PI / 180f, mouth);
        Seat.Rigid(u, jaw, roll);
        Seat.Rigid(u, jaw, Matrix4x4.CreateScale(-1f, 1f, 1f) * roll);
    }

    /// <summary>The left eye pit, high on the face's flank, and the way it looks; mirror it for the right.</summary>
    public (Vector3 At, Vector3 Normal) Eye(ISkeleton rig)
    {
        (Vector3 mid, float half) = Body(rig);
        Vector3 d = Vector3.Normalize(new Vector3(0.5f, 0.2f, 0.84f)), radii = new(Width, Height, half);
        return (mid + (d * radii), Vector3.Normalize(d / radii));
    }

    /// <summary>The middle of the head's shell and its half-length, from the rig's "head" bone running from the neck to the snout.</summary>
    private static (Vector3 Mid, float Half) Body(ISkeleton rig)
    {
        Vector3 neck = rig.Head[rig["head"]], snout = rig.Tail[rig["head"]];
        return (Vector3.Lerp(neck, snout, 0.5f), Vector3.Distance(neck, snout) * 0.55f);
    }

    /// <summary>
    /// The left mandible, hinged beside the <paramref name="mouth"/> on the head's midplane: it flares forward and out at
    /// <see cref="Gape"/>, runs on ahead, then hooks back in to a point that stays out from the midplane, so the two tips
    /// keep a gap between them.
    /// </summary>
    private Vector3[] Hook(Vector3 mouth)
    {
        float a = Gape * MathF.PI / 180f;
        Vector3 root = mouth + new Vector3(Width * 0.2f, 0f, 0f), flare = root + (new Vector3(MathF.Sin(a), 0f, MathF.Cos(a)) * Mandible * 0.5f);
        Vector3 ahead = flare + (Vector3.UnitZ * Mandible * 0.3f);
        return [root, Vector3.Lerp(root, flare, 0.5f), flare, ahead, ahead + (new Vector3(-0.64f, 0f, 0.77f) * Mandible * 0.2f)];
    }
}
