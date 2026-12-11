namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>Decides whether the encounter badge strip overflows its viewport and needs a horizontal scrollbar.</summary>
internal static class EncounterReadoutOverflow
{
    /// <summary>
    /// True once the strip has been laid out (<paramref name="availableWidth"/> positive) and its badges exceed the
    /// available width.
    /// </summary>
    public static bool Overflows(float contentWidth, float availableWidth) =>
        availableWidth > 0f && contentWidth > availableWidth;
}
