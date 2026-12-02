namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>
/// Where the bark slots sit: the commander's upper-left of the battlefield and the boss's upper-right, each clear of
/// the side panels.
/// </summary>
internal static class BarkSlotLayout
{
    private const float ArenaLeftMargin = 196.0f;
    private const float ArenaRightMargin = 320.0f;
    private const float ArenaTopMargin = 64.0f;
    private const float ToastMaxWidth = 348.0f;
    private const float SlotHeight = 74.0f;

    /// <summary>The box of the right-aligned slot, or the left-aligned one.</summary>
    public static BarkSlotBox For(bool isRightAligned) => isRightAligned
        ? new BarkSlotBox(1.0f, -(ArenaRightMargin + ToastMaxWidth), -ArenaRightMargin, ArenaTopMargin, ArenaTopMargin + SlotHeight)
        : new BarkSlotBox(0.0f, ArenaLeftMargin, ArenaLeftMargin + ToastMaxWidth, ArenaTopMargin, ArenaTopMargin + SlotHeight);

    /// <summary>
    /// Where a toast <paramref name="panelWidth"/> wide rests in its slot <paramref name="slotWidth"/> wide: against the
    /// slot's right edge when right-aligned, else its left.
    /// </summary>
    public static float RestingX(float slotWidth, float panelWidth, bool isRightAligned) =>
        isRightAligned ? MathF.Max(0.0f, slotWidth - panelWidth) : 0.0f;
}
