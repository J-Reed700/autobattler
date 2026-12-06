using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A blacksmith's anvil slung from a hook: a flat face over a narrow waist on a flared foot, a square heel at the back and
/// a round horn tapering out of the front, with a glowing weld seam along each side under the face, hung level from
/// <see cref="Hook"/> by a two-leg chain sling to the ends of its face. It is laid out in the stance: it hangs plumb with
/// its horn toward <see cref="Horn"/> and its side square to that, so its outline reads from the token's side of the
/// board. <see cref="Gilt"/> gilds the top of its face.
/// </summary>
public sealed record Anvil : IPart
{
    /// <summary>The body's side outline as (along, up), for an anvil one long, heel at +X: foot, waist, face and heel.</summary>
    private static Vector2[] Body =>
    [
        V(0.3f, 0f), V(-0.3f, 0f), V(-0.29f, 0.03f), V(-0.2f, 0.08f), V(-0.14f, 0.16f), V(-0.15f, 0.3f), V(-0.21f, 0.36f),
        V(-0.21f, 0.5f), V(0.41f, 0.5f), V(0.41f, 0.36f), V(0.22f, 0.355f), V(0.14f, 0.29f), V(0.14f, 0.16f), V(0.2f, 0.08f),
        V(0.29f, 0.03f),
    ];

    /// <summary>The horn's profile as (radius, distance out from its root), root to tip, for an anvil one long.</summary>
    private static Vector2[] HornProfile => [V(0f, 0f), V(0.075f, 0f), V(0.07f, 0.1f), V(0.05f, 0.24f), V(0.026f, 0.36f), V(0.008f, 0.42f), V(0f, 0.43f)];

    /// <summary>Where the sling's legs meet the face, along it, for an anvil one long: either side of its balance point.</summary>
    private static float[] Legs => [-0.12f, 0.3f];

    /// <summary>How wide the anvil is across its face, for an anvil one long.</summary>
    private const float Width = 0.3f;

    public string Bone { get; init; } = "spine.003";

    /// <summary>The hook the sling hangs from, in the stance.</summary>
    public Vector3 Hook { get; init; }

    /// <summary>How far the sling's legs drop from the hook to the face.</summary>
    public float Sling { get; init; } = 0.12f;

    /// <summary>The way the horn points, in the stance; only its level part counts. Screen left, by default.</summary>
    public Vector3 Horn { get; init; } = new(-0.894f, 0, 0.447f);

    /// <summary>From the heel to the tip of the horn.</summary>
    public float Length { get; init; } = 0.36f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Plate;

    public MaterialSlot? Seam { get; init; } = MaterialSlot.Lava;

    public MaterialSlot Chain { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>A gilded band along the top of the face, when set.</summary>
    public MaterialSlot? Gilt { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = Frame(), at = StanceSpace.Unposed(u, Bone, frame);
        u.Rigid(Bone, Slab(Metal, Width, 0.02f, Body), at);
        u.Rigid(Bone, Shape.Lathe(Metal, HornProfile, 12, smoothProfile: true).Moved(Rot(0, 0, 94f) * At(-0.17f, 0.43f, 0)), at);
        if (Seam is { } seam) u.Rigid(Bone, Box(seam, 0.56f, 0.1f, Width + 0.016f, 0.01f), At(0.1f, 0.415f, 0) * at);
        if (Gilt is { } gold) u.Rigid(Bone, Box(gold, 0.66f, 0.05f, Width + 0.03f, 0.01f), At(0.1f, 0.51f, 0) * at);
        foreach (float x in Legs)
        {
            Vector3 end = Vector3.Transform(new Vector3(x, 0.52f, 0), frame);
            u.Rigid(Bone, Tube(Chain, [Hook, end], 0.011f, 6), StanceSpace.Unposed(u, Bone, Matrix4x4.Identity));
        }
    }

    /// <summary>The anvil's frame in the stance, scaled to its length: +X toward the heel, +Y up, the face's balance point under the hook.</summary>
    private Matrix4x4 Frame()
    {
        Vector3 along = -Vector3.Normalize(Horn with { Y = 0 }), side = Vector3.Cross(along, Vector3.UnitY);
        float balance = (Legs[0] + Legs[1]) / 2f;
        Vector3 foot = Hook - (along * balance * Length) - new Vector3(0, Sling + (0.52f * Length), 0);
        var frame = new Matrix4x4(along.X, along.Y, along.Z, 0, 0, 1, 0, 0, side.X, side.Y, side.Z, 0, foot.X, foot.Y, foot.Z, 1);
        return Matrix4x4.CreateScale(Length) * frame;
    }
}
