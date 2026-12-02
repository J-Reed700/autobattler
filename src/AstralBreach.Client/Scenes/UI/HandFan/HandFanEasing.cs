using Godot;

namespace AstralBreach.Client.Scenes.UI.HandFan;

/// <summary>How far each card in the hand glides and turns toward its pose in one frame.</summary>
internal static class HandFanEasing
{
    private const float LongestStepSeconds = 0.05f;
    private const float LayoutInterpSpeed = 14.0f;
    private const float PositionSnapDistanceSquared = 0.25f;
    private const float RotationSnapRadians = 0.001f;

    /// <summary>The seconds a frame of <paramref name="delta"/> moves the hand on by, at most 0.05.</summary>
    public static float StepSeconds(double delta) => Mathf.Min((float)delta, LongestStepSeconds);

    /// <summary>The share of the way to its pose a card covers in a step of <paramref name="stepSeconds"/>.</summary>
    public static float Blend(float stepSeconds) => Mathf.Clamp(stepSeconds * LayoutInterpSpeed, 0.0f, 1.0f);

    /// <summary>
    /// A card's next position on its way from <paramref name="from"/> to <paramref name="to"/>, landing there once
    /// within half a pixel.
    /// </summary>
    public static Vector2 Toward(Vector2 from, Vector2 to, float blend) =>
        from.DistanceSquaredTo(to) > PositionSnapDistanceSquared ? from.Lerp(to, blend) : to;

    /// <summary>
    /// A card's next tilt on its way from <paramref name="from"/> to <paramref name="to"/>, the short way round,
    /// landing there once within a thousandth of a radian.
    /// </summary>
    public static float TurnToward(float from, float to, float blend) =>
        Mathf.Abs(from - to) > RotationSnapRadians ? Mathf.LerpAngle(from, to, blend) : to;
}
