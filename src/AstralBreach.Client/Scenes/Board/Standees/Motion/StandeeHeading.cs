using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>Which way along the board a standee moves to reach a point.</summary>
internal static class StandeeHeading
{
    /// <summary>
    /// The level unit vector along <paramref name="toward"/>. With no level distance to go by, an enemy's heading is
    /// left and any other standee's right.
    /// </summary>
    public static Vector3 Along(Vector3 toward, bool enemy)
    {
        toward.Y = 0.0f;
        if (toward.LengthSquared() > 0.001f)
        {
            return toward.Normalized();
        }

        return enemy ? Vector3.Left : Vector3.Right;
    }
}
