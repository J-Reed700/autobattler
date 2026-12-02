using Godot;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>
/// How a bark's toast moves: it slides in from the battlefield's edge as it fades up, holds, then drifts back out as
/// it fades away.
/// </summary>
internal static class BarkMotion
{
    /// <summary>The seconds a bark stays on screen.</summary>
    public const float DisplayDurationSeconds = 3.2f;

    private const float SlideInSeconds = 0.24f;
    private const float FadeOutSeconds = 0.40f;
    private const float SlideDistancePx = 28.0f;

    /// <summary>Where a toast starts before it slides in: outward, toward the side of the screen it sits on.</summary>
    public static float StartOffset(bool isRightAligned) => isRightAligned ? SlideDistancePx : -SlideDistancePx;

    /// <summary>The toast's pose <paramref name="elapsed"/> seconds after it showed.</summary>
    public static BarkPose At(float elapsed, bool isRightAligned)
    {
        float sign = isRightAligned ? 1.0f : -1.0f;
        if (elapsed < SlideInSeconds)
        {
            float u = Mathf.Clamp(elapsed / SlideInSeconds, 0.0f, 1.0f);
            float easeOut = 1.0f - MathF.Pow(1.0f - u, 3.0f);
            return new BarkPose(easeOut, sign * SlideDistancePx * (1.0f - easeOut));
        }

        if (elapsed > DisplayDurationSeconds - FadeOutSeconds)
        {
            float u = Mathf.Clamp((elapsed - (DisplayDurationSeconds - FadeOutSeconds)) / FadeOutSeconds, 0.0f, 1.0f);
            float easeIn = u * u;
            return new BarkPose(1.0f - easeIn, sign * (SlideDistancePx * 0.45f) * easeIn);
        }

        return new BarkPose(1.0f, 0.0f);
    }
}
