using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A boxy furnace carried on the back: an iron firebox with a lid, a dark base and a gold band, a barred ember grate and a
/// row of glowing vents on the side the viewer sees, a straight chimney stack rising from the lid past the wearer's head to
/// a flared cap breathing a lick of flame, and a strap over each shoulder. A round pot with a stack read as a dark hooded
/// figure standing behind the wearer, and a plate jacket round its belly cut it in two; square edges, glowing vents and
/// a chimney are what say "furnace". It is laid out in the stance rather than the bind pose (see
/// <see cref="StanceSpace"/>), so the box stands nearly upright behind a stooped back. <see cref="Jacket"/> plates the
/// lid.
/// </summary>
public sealed record FurnacePack : IPart
{
    /// <summary>The flared cap on the stack, as (radius, height above the stack's top).</summary>
    private static Vector2[] Cap => [V(0.036f, -0.03f), V(0.04f, 0f), V(0.058f, 0.035f), V(0.054f, 0.04f), V(0.03f, 0.02f)];

    /// <summary>The firebox's half-depth from its middle to the back it rests against, and its half-width.</summary>
    private const float Belly = 0.188f;

    private const float HalfWide = 0.17f;

    /// <summary>How far the box reaches behind its middle, its depth, and where its middle sits front to back.</summary>
    private const float Depth = Belly + 0.14f, Middle = (Belly - 0.14f) / 2f;

    /// <summary>The firebox's height above its foot, and where its lid sits.</summary>
    private const float Height = 0.46f;

    /// <summary>Where the stack leaves the lid, in the stove's frame: on its shoulder toward the wearer's left.</summary>
    private static readonly Vector3 StackFoot = new(0.085f, Height, -0.04f);

    public string Bone { get; init; } = "spine.003";

    /// <summary>The point on the back the stove's belly rests against, in <see cref="Bone"/>'s bind space.</summary>
    public Vector3 Back { get; init; } = new(0, 1.4f, -0.17f);

    /// <summary>How high above its foot the stove meets the back (before <see cref="Size"/>): lower rides the stove higher.</summary>
    public float Rest { get; init; } = 0.3f;

    /// <summary>Degrees the stove's top leans forward from upright, in the stance.</summary>
    public float Lean { get; init; } = 10f;

    public float Size { get; init; } = 1f;

    /// <summary>How far the chimney stack rises from the lid to its cap (before <see cref="Size"/>).</summary>
    public float Stack { get; init; } = 0.26f;

    /// <summary>The door's height above the stove's foot (before <see cref="Size"/>).</summary>
    public float DoorHeight { get; init; } = 0.3f;

    /// <summary>The door's glowing opening, as (width, height) before <see cref="Size"/>.</summary>
    public Vector2 DoorSize { get; init; } = new(0.15f, 0.11f);

    public MaterialSlot Body { get; init; } = MaterialSlot.Plate;

    /// <summary>The foot ring, the stack's band and the door's frame.</summary>
    public MaterialSlot Hoops { get; init; } = MaterialSlot.Trim;

    /// <summary>The molten glow behind the door's bars and the flame from the stack.</summary>
    public MaterialSlot Embers { get; init; } = MaterialSlot.Lava;

    /// <summary>The chimney stack, the collar under it and the door's bars.</summary>
    public MaterialSlot Pipe { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Straps { get; init; } = MaterialSlot.Hide;

    /// <summary>The lid.</summary>
    public MaterialSlot Lid { get; init; } = MaterialSlot.Plate;

    /// <summary>A veteran's plating on the lid in place of <see cref="Lid"/>, when set.</summary>
    public MaterialSlot? Jacket { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 at = StanceSpace.Unposed(u, Bone, Frame(u));
        MaterialSlot lid = Jacket ?? Lid;
        u.Rigid(Bone, Box(Body, 2f * HalfWide, Height, Depth, 0.03f), At(0, Height / 2f, Middle) * at);
        u.Rigid(Bone, Box(lid, (2f * HalfWide) + 0.02f, 0.05f, Depth + 0.02f, 0.014f), At(0, Height, Middle) * at);
        u.Rigid(Bone, Box(Pipe, (2f * HalfWide) + 0.02f, 0.06f, Depth + 0.02f, 0.014f), At(0, 0.02f, Middle) * at);
        u.Rigid(Bone, Box(Hoops, (2f * HalfWide) + 0.016f, 0.026f, Depth + 0.016f, 0.008f), At(0, Height * 0.36f, Middle) * at);
        DoorOn(u, at);
        StackOn(u, at);
        StrapsOn(u, at);
    }

    /// <summary>The stove's frame in the stance: nearly upright, its front toward the chest's front, its belly on the back.</summary>
    private Matrix4x4 Frame(UnitBuild u)
    {
        Matrix4x4 chest = StanceSpace.Of(u, Bone);
        Vector3 ahead = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, chest) with { Y = 0 });
        float lean = Lean * MathF.PI / 180f;
        Vector3 up = (Vector3.UnitY * MathF.Cos(lean)) + (ahead * MathF.Sin(lean));
        Vector3 front = Vector3.Normalize(ahead - (up * Vector3.Dot(ahead, up)));
        Vector3 side = Vector3.Cross(up, front);
        Vector3 foot = Vector3.Transform(Back, chest) - (front * Belly * Size) - (up * Rest * Size);
        var frame = new Matrix4x4(side.X, side.Y, side.Z, 0, up.X, up.Y, up.Z, 0, front.X, front.Y, front.Z, 0, foot.X, foot.Y, foot.Z, 1);
        return Matrix4x4.CreateScale(Size) * frame;
    }

    /// <summary>
    /// A barred ember grate in a gold frame on the box's side, with a row of narrow glowing vents above it: a glowing,
    /// barred opening reads as a stove at token size.
    /// </summary>
    private void DoorOn(UnitBuild u, Matrix4x4 at)
    {
        float w = DoorSize.X, h = DoorSize.Y;
        Matrix4x4 face = Matrix4x4.CreateRotationY(MathF.PI / 2f) * At(HalfWide, DoorHeight, Middle) * at;
        u.Rigid(Bone, Box(Hoops, w + 0.03f, h + 0.03f, 0.024f, 0.006f), face);
        u.Rigid(Bone, Box(Embers, w, h, 0.03f, 0.004f), face);
        foreach (float x in new[] { -w / 4f, w / 4f })
        {
            u.Rigid(Bone, Box(Pipe, 0.016f, h, 0.036f, 0.004f), At(x, 0, 0) * face);
        }
    }

    /// <summary>The chimney: a straight iron stack from the lid's shoulder, a flared cap, and a lick of flame from its mouth.</summary>
    private void StackOn(UnitBuild u, Matrix4x4 at)
    {
        Vector3 top = StackFoot + new Vector3(0, Stack, 0);
        u.Rigid(Bone, Tube(Pipe, [StackFoot, top], [0.036f, 0.032f], 12), at);
        u.Rigid(Bone, Shell(Hoops, [V(0.04f, -0.12f), V(0.04f, -0.095f)], 0.008f, 360f, null, 90f, 12), At(top) * at);
        u.Rigid(Bone, Shape.Lathe(Pipe, Cap, 14, smoothProfile: true), At(top) * at);
        u.Rigid(Bone, Cyl(Embers, 0.034f, 0.01f, 12), At(top + new Vector3(0, 0.03f, 0)) * at);
        u.Rigid(Bone, Flame(Embers, top + new Vector3(0, 0.03f, 0), Vector3.UnitY, new Vector3(0, 0, -0.3f), 0.13f, 0.032f), at);
    }

    /// <summary>A strap over each shoulder from the stove's upper front, over the shoulder, down the chest.</summary>
    private void StrapsOn(UnitBuild u, Matrix4x4 at)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3[] strap = [Vector3.Transform(new Vector3(s * 0.1f, 0.46f, 0.11f), at), new(s * 0.112f, 1.535f, -0.1f), new(s * 0.115f, 1.53f, -0.03f), new(s * 0.115f, 1.47f, 0.08f), new(s * 0.1f, 1.33f, 0.135f), new(s * 0.1f, 1.18f, 0.12f)];
            u.Rigid(Bone, Tube(Straps, strap, 0.016f, 6, 0.4f), Id);
        }
    }
}
