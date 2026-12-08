using AstralBreach.Client.Scenes.Board.Standees;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>Where on screen the 2D readouts of a unit's standee hang: the stars and chips over its head, the bars at its base.</summary>
internal static class UnitHudAnchors
{
    // How far above the standee's head anchor the stars and chips hang; raised when wearing a crown so HUD clears it.
    private const float HeadLift = 0.10f;
    private const float CrownHeadLift = 0.56f;

    // The bars sit just over the floor, this far toward the camera from the standee's middle.
    private const float BarsLift = 0.02f;
    private const float BarsForward = 0.62f;

    /// <summary>Finds where the stars and chips of <paramref name="standee"/> hang, in <paramref name="frame"/>'s pixels.</summary>
    public static bool TryProjectHead(OverlayFrame frame, UnitStandee3D standee, out Vector2 anchor) =>
        frame.TryProject(Above(standee.HeadWorldPosition, standee.HasCrown ? CrownHeadLift : HeadLift), out anchor);

    /// <summary>Finds where the bars of <paramref name="standee"/> are centred, in <paramref name="frame"/>'s pixels.</summary>
    public static bool TryProjectBars(OverlayFrame frame, UnitStandee3D standee, out Vector2 anchor) =>
        frame.TryProject(standee.GlobalPosition + new Vector3(0.0f, BarsLift, BarsForward), out anchor);
}
