using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>
/// The time a standee's idle motions keep: <paramref name="Time"/> seconds since it started animating, and
/// <paramref name="Seed"/>, its unit's phase, so standees side by side don't bob in step.
/// </summary>
internal readonly record struct StandeeBeat(float Time, float Seed)
{
    /// <summary>A wave from -1 to 1 at <paramref name="speed"/> radians a second, in the unit's phase.</summary>
    public float Wave(float speed) => Mathf.Sin((Time * speed) + Seed);

    /// <summary>A spin at <paramref name="degreesPerSecond"/>, in degrees within one turn.</summary>
    public float Spin(float degreesPerSecond) => (Time * degreesPerSecond) % 360.0f;
}
