namespace AstralBreach.Client.Scenes.UI.Battle.Callouts;

/// <summary>
/// The moment callout's motion over its <see cref="Duration"/>: a scale punch in that overshoots and settles, a hold,
/// then a fade that eases in while the banner swells slightly and rises.
/// </summary>
internal static class CalloutMotion
{
    /// <summary>The seconds a callout shows.</summary>
    public const float Duration = 1.15f;

    private const float PunchDuration = 0.18f;
    private const float FadeStart = 0.78f;

    /// <summary>The callout's pose <paramref name="elapsed"/> seconds after it was shown.</summary>
    public static CalloutPose At(float elapsed)
    {
        if (elapsed < PunchDuration)
        {
            float u = Math.Clamp(elapsed / PunchDuration, 0.0f, 1.0f);
            float scale = u < 0.55f
                ? Lerp(0.76f, 1.08f, u / 0.55f)
                : Lerp(1.08f, 1.00f, (u - 0.55f) / 0.45f);
            return new CalloutPose(scale, Math.Clamp(u * 2.2f, 0.0f, 1.0f), 0.0f);
        }

        if (elapsed > FadeStart)
        {
            float u = Math.Clamp((elapsed - FadeStart) / (Duration - FadeStart), 0.0f, 1.0f);
            float easeIn = u * u;
            return new CalloutPose(Lerp(1.00f, 1.03f, easeIn), 1.0f - easeIn, -10.0f * easeIn);
        }

        return new CalloutPose(1.0f, 1.0f, 0.0f);
    }

    // Godot's linear interpolation, step for step, so the motion's floats stay what they were.
    private static float Lerp(float from, float to, float weight) => from + ((to - from) * weight);
}
