using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Geometry;

/// <summary>Where each hex of the board sits in the 3D scene, and which hex a point of the scene lies on.</summary>
internal static class BoardGeometry
{
    public const float HexRadius = 0.92f;
    public const float SlabOuterRadius = 0.88f;
    public const float SlabTopRadius = 0.81f;
    public const float SlabHeight = 0.34f;

    // A slab is centred on y = 0, so its top face is half its height up.
    public const float HexTopY = SlabHeight * 0.5f;

    private static readonly float Sqrt3 = Mathf.Sqrt(3.0f);
    private static readonly float BoardOffsetX;
    private static readonly float BoardOffsetZ;

    // The scene is laid out once, before any battle exists, centred on the board the factory builds every battle on.
    static BoardGeometry()
    {
        IReadOnlyList<HexCoord> hexes = BattleFactory.Board.Hexes;
        BoardOffsetX = (hexes.Min(UncentredX) + hexes.Max(UncentredX)) * 0.5f;
        BoardOffsetZ = (hexes.Min(UncentredZ) + hexes.Max(UncentredZ)) * 0.5f;
    }

    /// <summary>Converts axial hex coordinates to centered 3D XZ world coordinates (y = 0).</summary>
    public static Vector3 HexToWorld3D(HexCoord hex) =>
        new(UncentredX(hex) - BoardOffsetX, 0.0f, UncentredZ(hex) - BoardOffsetZ);

    /// <summary>The point on the top face of <paramref name="hex"/>'s slab, where a unit standing on it stands.</summary>
    public static Vector3 FloorOf(HexCoord hex) => HexToWorld3D(hex) + new Vector3(0.0f, HexTopY, 0.0f);

    /// <summary>The point <paramref name="height"/> straight above <paramref name="position"/>.</summary>
    public static Vector3 Above(Vector3 position, float height) => position + new Vector3(0.0f, height, 0.0f);

    /// <summary>Inverse cube-rounding projection from 3D XZ plane to axial <see cref="HexCoord"/>.</summary>
    public static HexCoord World3DToHex(Vector3 worldPos)
    {
        float px = worldPos.X + BoardOffsetX;
        float pz = worldPos.Z + BoardOffsetZ;
        float fq = (((Sqrt3 / 3.0f) * px) - ((1.0f / 3.0f) * pz)) / HexRadius;
        float fr = ((2.0f / 3.0f) * pz) / HexRadius;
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

    private static float UncentredX(HexCoord hex) => HexRadius * Sqrt3 * (hex.Q + (hex.R * 0.5f));

    private static float UncentredZ(HexCoord hex) => HexRadius * 1.5f * hex.R;
}
