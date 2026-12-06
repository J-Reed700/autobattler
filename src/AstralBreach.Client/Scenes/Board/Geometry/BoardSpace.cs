using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Geometry;

/// <summary>
/// Centered 3D coordinate space for one <see cref="BattleBoardSnapshot"/> layout (such as 7x6 Standard or 9x7 Colossal),
/// converting between axial <see cref="HexCoord"/> and world XZ positions without mutable static state.
/// </summary>
internal sealed class BoardSpace
{
    private static readonly float Sqrt3 = Mathf.Sqrt(3.0f);

    private readonly float _offsetX;
    private readonly float _offsetZ;

    public BoardSpace(BattleBoardSnapshot board)
    {
        ArgumentNullException.ThrowIfNull(board);
        Board = board;
        _offsetX = (board.Hexes.Min(UncentredX) + board.Hexes.Max(UncentredX)) * 0.5f;
        _offsetZ = (board.Hexes.Min(UncentredZ) + board.Hexes.Max(UncentredZ)) * 0.5f;
    }

    public BattleBoardSnapshot Board { get; }

    /// <summary>Whether <paramref name="other"/> has the same grid shape as this space's board.</summary>
    public bool Matches(BattleBoardSnapshot other) =>
        other is not null &&
        Board.Columns == other.Columns &&
        Board.Rows == other.Rows &&
        Board.Hexes.Count == other.Hexes.Count;

    /// <summary>Converts axial hex coordinates to centered 3D XZ world coordinates (y = 0).</summary>
    public Vector3 HexToWorld3D(HexCoord hex) =>
        new(UncentredX(hex) - _offsetX, 0.0f, UncentredZ(hex) - _offsetZ);

    /// <summary>The point on the top face of <paramref name="hex"/>'s slab, where a unit standing on it stands.</summary>
    public Vector3 FloorOf(HexCoord hex) => HexToWorld3D(hex) + new Vector3(0.0f, BoardGeometry.HexTopY, 0.0f);

    /// <summary>Inverse cube-rounding projection from 3D XZ plane to axial <see cref="HexCoord"/>.</summary>
    public HexCoord World3DToHex(Vector3 worldPos)
    {
        float px = worldPos.X + _offsetX;
        float pz = worldPos.Z + _offsetZ;
        float fq = (((Sqrt3 / 3.0f) * px) - ((1.0f / 3.0f) * pz)) / BoardGeometry.HexRadius;
        float fr = ((2.0f / 3.0f) * pz) / BoardGeometry.HexRadius;
        float fs = -fq - fr;

        int q = Mathf.RoundToInt(fq);
        int r = Mathf.RoundToInt(fr);
        int s = Mathf.RoundToInt(fs);

        float dq = Mathf.Abs(q - fq);
        float dr = Mathf.Abs(r - fr);
        float ds = Mathf.Abs(s - fs);

        if (dq > dr && dq > ds)
        {
            q = -r - s;
        }
        else if (dr > ds)
        {
            r = -q - s;
        }

        return new HexCoord(q, r);
    }

    private static float UncentredX(HexCoord hex) => BoardGeometry.HexRadius * Sqrt3 * (hex.Q + (hex.R * 0.5f));

    private static float UncentredZ(HexCoord hex) => BoardGeometry.HexRadius * 1.5f * hex.R;
}
