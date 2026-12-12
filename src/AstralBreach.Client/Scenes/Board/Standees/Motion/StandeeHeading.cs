using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>Which way along the board a standee moves to reach a point.</summary>
internal static class StandeeHeading
{
    /// <summary>
    /// The level unit vector along <paramref name="toward"/>. With no level distance to go by, a standee heads the way
    /// it faces, <paramref name="facing"/>.
    /// </summary>
    public static Vector3 Along(Vector3 toward, StandeeFacing facing)
    {
        toward.Y = 0.0f;
        if (toward.LengthSquared() > 0.001f)
        {
            return toward.Normalized();
        }

        return facing.Direction;
    }
}
