using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tall tower shield strapped to the off forearm and standing upright in the unit's stance, its face looking along
/// <see cref="Face"/>: a slab board inside a raised rim, faced with hex tiles over a glowing backplate so a lattice of
/// light burns between them. Its bottom edge can rest on the ground like a wall. A raised hex boss can stand at its
/// middle, and a plain board can carry a painted hex emblem. It can be broken off along a jagged line, the emblem left
/// off past it, a backing grown out past the break, cracks burning across its face and grime staining its foot. It
/// curls the hand round the grip, so give it the off hand.
/// </summary>
public sealed record TowerShield : IPart
{
    /// <summary>The backplate's thickness; the tiles and the rim stand proud of it.</summary>
    private const float Depth = 0.03f;

    private const float TileDepth = 0.014f;

    /// <summary>The gap between neighbouring tiles, where the lattice shows.</summary>
    private const float Seam = 0.034f;

    public string Hand { get; init; } = "hand.L";

    /// <summary>
    /// Where the face looks in the unit's stance. Keep it level: the board's long edges stay upright.
    /// </summary>
    public Vector3 Face { get; init; } = new(0.4f, 0f, 1f);

    public float Height { get; init; } = 1.7f;

    public float Width { get; init; } = 0.7f;

    /// <summary>The bottom edge's height above the ground; null centres the board on the fist instead.</summary>
    public float? Ground { get; init; } = 0.03f;

    /// <summary>How far the board stands out in front of the fist.</summary>
    public float Standoff { get; init; } = 0.07f;

    /// <summary>Slides the board across its face, toward its right edge, off the fist.</summary>
    public float Shift { get; init; }

    public MaterialSlot Board { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Trim;

    public float RimWidth { get; init; } = 0.045f;

    /// <summary>The light between the hex tiles; null lays a plain board.</summary>
    public MaterialSlot? Lattice { get; init; } = MaterialSlot.Energy;

    /// <summary>The hex tiles' corner radius.</summary>
    public float Cell { get; init; } = 0.1f;

    /// <summary>
    /// A second, larger slab bolted behind the board, when set, so a doubled shield's thick edge shows past the rim.
    /// </summary>
    public MaterialSlot? Backing { get; init; }

    /// <summary>
    /// How far the <see cref="Backing"/> shows past the board's edge, or only past the break on a broken board.
    /// </summary>
    public float Overhang { get; init; } = 0.025f;

    /// <summary>
    /// A jagged line across the board in its own plane (+X to the face's right, +Y up) along which it is broken off:
    /// the board keeps what lies left of the line as it runs, and the rim and tiles stop at it. Null leaves the board
    /// whole.
    /// </summary>
    public Vector2[]? Break { get; init; }

    /// <summary>
    /// Cracks burning across the board's face, each a line in its plane (as <see cref="Break"/>) from its widest end.
    /// </summary>
    public Vector2[][] Cracks { get; init; } = [];

    /// <summary>What the cracks burn with.</summary>
    public MaterialSlot Burn { get; init; } = MaterialSlot.Energy;

    /// <summary>
    /// Grime staining the face from the bottom up to a ragged line a quarter of the way up, when set.
    /// </summary>
    public MaterialSlot? Stain { get; init; }

    /// <summary>A solid hex painted on a plain board, when set: a heraldic charge.</summary>
    public MaterialSlot? Emblem { get; init; }

    /// <summary>The emblem's centre in the board's plane (as <see cref="Break"/>).</summary>
    public Vector2 EmblemAt { get; init; }

    /// <summary>
    /// The emblem's lean: how far its right side is raised per unit across, countering a board seen at an angle.
    /// </summary>
    public float EmblemLean { get; init; }

    /// <summary>The emblem's corner radius.</summary>
    public float EmblemSize { get; init; } = 0.15f;

    /// <summary>
    /// Bulbs of this slot grown along the break's edge where it crosses the board, when set: a crust of spore growth.
    /// </summary>
    public MaterialSlot? Crust { get; init; }

    /// <summary>
    /// A rift split open down the face, in the board's plane (as <see cref="Break"/>): its outline burns with <see
    /// cref="Burn"/> inside a rim of <see cref="Crust"/> (or <see cref="Rim"/> without one), the glow bursting through
    /// the board.
    /// </summary>
    public Vector2[]? Rift { get; init; }

    /// <summary>A raised hex boss standing proud of the tiles at the board's middle, when set.</summary>
    public MaterialSlot? Boss { get; init; }

    /// <summary>The boss's corner radius.</summary>
    public float BossSize { get; init; } = 0.11f;

    public void Attach(UnitBuild u)
    {
        Hands.Curl(u, Hand, 70f);
        Matrix4x4 board = Frame(u);
        Vector2[] whole = Outline(), outline = whole;
        int intact = whole.Length;
        if (Break is { } line) outline = Polygons.Cut(whole, line, out intact);
        if (Backing is { } back) u.Rigid(Hand, Slab(back, Depth * 1.4f, 0.012f, Behind(whole, outline)), At(0, 0,
            -Depth * 1.1f) * board);
        if (Lattice is { } glow) Tiles(u, board, whole, outline, glow);
        else u.Rigid(Hand, Slab(Board, Depth, 0.008f, outline), board);
        if (Stain is { } grime) Stained(u, board, outline, grime);
        if (Emblem is { } paint) Painted(u, board, outline, paint);
        Rims(u, board, outline, intact);
        if (Boss is { } boss) u.Rigid(Hand, Slab(boss, 0.018f, 0.006f, Polygons.Regular(6, BossSize)), At(0, 0,
            Depth * 0.5f + TileDepth) * board);
        foreach (Vector2[] crack in Cracks) Burned(u, board, crack);
        if (Crust is { } growth && Break is { } edge) Grown(u, board, edge, growth, outline);
        if (Rift is { } split) Split(u, board, split);
    }

    /// <summary>
    /// The spore crust: a bulb on every vertex of the break that lies on the board and on every edge's middle, the
    /// bigger ones on the vertices.
    /// </summary>
    private void Grown(UnitBuild u, Matrix4x4 board, Vector2[] edge, MaterialSlot growth, Vector2[] outline)
    {
        for (int k = 0; k < edge.Length; k++)
        {
            Vector2 next = edge[Math.Min(k + 1, edge.Length - 1)], middle = (edge[k] + next) / 2;
            if (Polygons.Contains(outline, edge[k])) u.Rigid(Hand, Ball(growth, k % 2 == 0 ? 0.05f : 0.038f, 10),
                At(edge[k].X, edge[k].Y, Depth * 0.5f + 0.012f) * board);
            if (k + 1 < edge.Length && Polygons.Contains(outline, middle)) u.Rigid(Hand, Ball(growth, 0.03f, 8),
                At(middle.X, middle.Y, Depth * 0.5f + 0.01f) * board);
        }
    }

    /// <summary>
    /// The rift: a glowing slab in a slightly larger rim of crust, standing proud of the face so it draws over the
    /// tiles and cracks.
    /// </summary>
    private void Split(UnitBuild u, Matrix4x4 board, Vector2[] split)
    {
        u.Rigid(Hand, Slab(Crust ?? Rim, 0.014f, 0.004f, Polygons.Inset(split, -0.028f)), At(0, 0,
            Depth * 0.5f + 0.004f) * board);
        u.Rigid(Hand, Slab(Burn, 0.012f, 0.003f, split), At(0, 0, Depth * 0.5f + 0.012f) * board);
    }

    /// <summary>
    /// The board's frame in bind space, carried by the hand: its middle standing out in front of the fist, upright.
    /// </summary>
    private Matrix4x4 Frame(UnitBuild u)
    {
        Vector3 grip = Vector3.Lerp(u.Rig.Head[u.Rig[Hand]], u.Rig.Head[u.Rig[$"f_middle.01{Hand[^2..]}"]], 0.5f);
        Matrix4x4 strap = LimbFrame.Facing(u, Hand, grip, Face, Vector3.UnitY);
        float lift = Ground is { } ground ? ground + (Height / 2) - StanceSpace.Posed(u, Hand, grip).Y : 0f;
        return At(Shift, lift, Standoff) * strap;
    }

    /// <summary>
    /// The backing's outline: <see cref="Overhang"/> past the board's edge, or, behind a broken board, that far past
    /// the break, as if grown out from it, but tucked that far inside the board's whole edges: seen at an angle, a
    /// backing as big as the board would peek out along its far side as a stripe. The break is moved out across a board
    /// grown by as much, so the moved line still crosses it cleanly.
    /// </summary>
    private Vector2[] Behind(Vector2[] whole, Vector2[] outline)
    {
        if (Break is not { } line) return Polygons.Inset(outline, -Overhang);
        Vector2 run = Vector2.Normalize(line[^1] - line[0]), away = new(run.Y, -run.X);
        Vector2[] past = Polygons.Cut(Polygons.Inset(whole, -Overhang), [.. line.Select(p => p + (away * Overhang))],
            out _);
        return [.. Polygons.Clip(past, Polygons.Inset(whole, Overhang))];
    }

    /// <summary>A tall board with its corners cut, the top corners deeper.</summary>
    private Vector2[] Outline()
    {
        float w = Width / 2, h = Height / 2, low = Width * 0.08f, high = Width * 0.2f;
        return [V(-w + low, -h), V(w - low, -h), V(w, -h + low), V(w, h - high), V(w - high, h), V(-w + high, h), V(-w,
            h - high), V(-w, -h + low)];
    }

    /// <summary>
    /// The glowing backplate, then a hex tile in every cell of it, each cut to the whole board inside the rim and
    /// dropped where the board is broken away.
    /// </summary>
    private void Tiles(UnitBuild u, Matrix4x4 board, Vector2[] whole, Vector2[] outline, MaterialSlot glow)
    {
        u.Rigid(Hand, Slab(glow, Depth, 0.004f, Polygons.Inset(outline, RimWidth * 0.5f)), board);
        Matrix4x4 face = At(0, 0, Depth * 0.5f) * board;
        foreach (Vector2[] tile in Polygons.Honeycomb(Polygons.Inset(whole, RimWidth * 0.7f), Cell,
            Seam).Where(t => t.All(p => Polygons.Contains(outline, p))))
        {
            u.Rigid(Hand, Slab(Board, TileDepth, 0.0068f, tile), face);
        }
    }

    /// <summary>
    /// The rim as one mitred slab per edge, standing proud of the tiles, along the first <paramref name="intact"/>
    /// edges only. It reaches a little past the board's edge, so its outer wall never lies in the board's own: two
    /// walls in one plane fight for the same pixels and draw as a dashed line.
    /// </summary>
    private void Rims(UnitBuild u, Matrix4x4 board, Vector2[] outline, int intact)
    {
        const float past = 0.004f;
        float back = -Depth * 0.5f - 0.006f, front = (Depth * 0.5f) + (TileDepth * 0.5f) + 0.01f;
        Matrix4x4 place = At(0, 0, (back + front) / 2) * board;
        foreach (Vector2[] quad in Polygons.Band(Polygons.Inset(outline, -past),
            RimWidth + past).Take(intact)) u.Rigid(Hand, Slab(Rim, front - back, 0.007f, quad), place);
    }

    /// <summary>
    /// The emblem: a solid hex standing on a point, painted on the face, left off if any of it lies past the break.
    /// </summary>
    private void Painted(UnitBuild u, Matrix4x4 board, Vector2[] outline, MaterialSlot paint)
    {
        Vector2[] hex = [.. Polygons.Regular(6, EmblemSize).Select(p => p + new Vector2(0f, p.X * EmblemLean))];
        if (hex.All(p => Polygons.Contains(outline, p + EmblemAt))) u.Rigid(Hand, Slab(paint, 0.006f, 0.001f, hex),
            At(EmblemAt.X, EmblemAt.Y, Depth * 0.5f) * board);
    }

    /// <summary>
    /// The grime: a thin layer over the face inside the rim, below a low line an eighth of the way up, streaked upward
    /// in narrow runs.
    /// </summary>
    private void Stained(UnitBuild u, Matrix4x4 board, Vector2[] outline, MaterialSlot grime)
    {
        float w = Width, y = -Height * 0.38f;
        Vector2[] line =
        [
            V(w, y), V(w * 0.62f, y + 0.012f), V(w * 0.55f, y + 0.07f), V(w * 0.48f, y - 0.005f), V(w * 0.1f,
                y + 0.015f), V(0f, y + 0.09f),
            V(-w * 0.08f, y), V(-w * 0.45f, y + 0.02f), V(-w * 0.52f, y + 0.06f), V(-w * 0.6f, y - 0.01f), V(-w,
                y + 0.01f),
        ];
        u.Rigid(Hand, Slab(grime, 0.004f, 0.001f, Polygons.Cut(Polygons.Inset(outline, RimWidth * 0.6f), line, out _)),
            At(0, 0, Depth * 0.5f) * board);
    }

    /// <summary>
    /// One crack on the face, narrowing from its first point to its last but ending thick enough to stay one unbroken
    /// line at board size.
    /// </summary>
    private void Burned(UnitBuild u, Matrix4x4 board, Vector2[] crack)
    {
        Vector3[] line = [.. crack.Select(p => new Vector3(p, 0f))];
        u.Rigid(Hand, Tube(Burn, line, [.. line.Select((_, k) => 0.028f - (0.012f * k / (line.Length - 1f)))], 6, 0.5f,
            Vector3.UnitZ), At(0, 0, Depth * 0.5f) * board);
    }
}
