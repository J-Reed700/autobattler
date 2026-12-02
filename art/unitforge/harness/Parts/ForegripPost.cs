using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A front grip for a two-handed weapon: a short post that runs from the front fist to a clamp on the barrel's axis, so
/// the fist closes on the post wherever the arm has put it.
/// </summary>
public static class ForegripPost
{
    /// <summary>
    /// Closes the front fist on a <paramref name="post"/> that rises to a <paramref name="clamp"/> on the barrel.
    /// </summary>
    public static void Attach(UnitBuild u, HeldBarrel barrel, MaterialSlot post, MaterialSlot clamp)
    {
        Vector3 origin = StanceSpace.Posed(u, barrel.Bone, Vector3.Transform(Vector3.Zero, barrel.Frame)),
            line = Vector3.Normalize(barrel.Along);
        Matrix4x4 fist = Hands.Grip(u, barrel.Fore, Vector3.UnitY);
        Vector3 to = Reaching(u, barrel.Fore, fist, origin, line);
        fist = Hands.Grip(u, barrel.Fore, to);
        to = Reaching(u, barrel.Fore, fist, origin, line);
        float span = to.Length();
        u.Rigid(barrel.Fore, Tube(post, [new(0, -0.08f, 0), new(0, span, 0)], 0.015f, 8), fist);
        u.Rigid(barrel.Fore, Box(clamp, 0.07f, 0.06f, 0.07f, 0.01f), At(0, span, 0) * fist);
    }

    /// <summary>The way from the front fist, in the stance, to the nearest point on the barrel's line.</summary>
    private static Vector3 Reaching(UnitBuild u, string fore, Matrix4x4 fist, Vector3 origin, Vector3 line)
    {
        Vector3 held = StanceSpace.Posed(u, fore, Vector3.Transform(Vector3.Zero, fist)), off = held - origin;
        return origin + (Vector3.Dot(off, line) * line) - held;
    }
}
