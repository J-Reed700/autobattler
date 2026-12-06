using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Geometry;

/// <summary>
/// Slab dimensions and the standard 7x6 <see cref="BoardSpace"/>. Live battles that use another layout (such as 9x7
/// Colossal) project through their own <see cref="BoardSpace"/> instance.
/// </summary>
internal static class BoardGeometry
{
    public const float HexRadius = 0.92f;
    public const float SlabOuterRadius = 0.88f;
    public const float SlabTopRadius = 0.81f;
    public const float SlabHeight = 0.34f;

    // A slab is centred on y = 0, so its top face is half its height up.
    public const float HexTopY = SlabHeight * 0.5f;

    /// <summary>The centered coordinate space of the standard 7x6 board.</summary>
    public static BoardSpace Standard { get; } = new(BattleFactory.Board);

    /// <summary>Converts axial hex coordinates to centered 3D XZ world coordinates (y = 0) on the standard board.</summary>
    public static Vector3 HexToWorld3D(HexCoord hex) => Standard.HexToWorld3D(hex);

    /// <summary>The point on the top face of <paramref name="hex"/>'s slab on the standard board.</summary>
    public static Vector3 FloorOf(HexCoord hex) => Standard.FloorOf(hex);

    /// <summary>The point <paramref name="height"/> straight above <paramref name="position"/>.</summary>
    public static Vector3 Above(Vector3 position, float height) => position + new Vector3(0.0f, height, 0.0f);

    /// <summary>Inverse cube-rounding projection from 3D XZ plane to axial <see cref="HexCoord"/> on the standard board.</summary>
    public static HexCoord World3DToHex(Vector3 worldPos) => Standard.World3DToHex(worldPos);
}
