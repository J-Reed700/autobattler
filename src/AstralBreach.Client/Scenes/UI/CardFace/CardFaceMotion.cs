using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>
/// How a card standing on its own grows and rises toward its hovered or selected look, frame by frame. A card in the
/// hand is moved by the hand instead.
/// </summary>
internal static class CardFaceMotion
{
    private const float HoverScale = 1.07f;
    private const float SelectedScale = 1.10f;
    private const float HoverLiftY = -12.0f;
    private const float SelectedLiftY = -20.0f;
    private const float InterpSpeed = 14.0f;
    private const float ScaleSnap = 0.001f;
    private const float LiftSnapPx = 0.1f;

    /// <summary>The share of the way to its look a card covers in a frame of <paramref name="delta"/> seconds.</summary>
    public static float Blend(double delta) => Mathf.Clamp((float)delta * InterpSpeed, 0.0f, 1.0f);

    /// <summary>The scale a card grows to: larger when hovered, larger still when selected.</summary>
    public static float TargetScale(bool isSelected, bool isHovered) => isSelected
        ? SelectedScale
        : isHovered
            ? HoverScale
            : 1.0f;

    /// <summary>A card's next scale on its way from <paramref name="scale"/> to <paramref name="target"/>, landing there once close.</summary>
    public static float ScaleToward(float scale, float target, float blend) =>
        Mathf.Abs(scale - target) > ScaleSnap ? Mathf.Lerp(scale, target, blend) : target;

    /// <summary>How far above its place a card rises, in pixels down: higher when selected than when hovered.</summary>
    public static float TargetLift(bool isSelected, bool isHovered) => isSelected
        ? SelectedLiftY
        : isHovered
            ? HoverLiftY
            : 0.0f;

    /// <summary>A card's next lift on its way from <paramref name="lift"/> to <paramref name="target"/>, landing there within a tenth of a pixel.</summary>
    public static float LiftToward(float lift, float target, float blend) =>
        Mathf.Abs(lift - target) > LiftSnapPx ? Mathf.Lerp(lift, target, blend) : target;
}
