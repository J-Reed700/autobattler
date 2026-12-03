using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>
/// Where the battle screen's bars and docks sit and how large they are, shared by the views that build them and by
/// anything that has to stand in for one of them.
/// </summary>
internal static class BattleLayout
{
    /// <summary>The faction hairline above the top bar.</summary>
    public const float AccentStripHeight = 2.0f;

    public const float TopBarHeight = 56.0f;

    public const float CommandDockHeight = 244.0f;

    /// <summary>The width the synergy drawer asks for, left of the board; its rows fit inside it.</summary>
    public const float SynergyDockWidth = 172.0f;

    /// <summary>The gap the screen leaves between its stacked bars and between the arena's views: none.</summary>
    public const int Separation = 0;

    /// <summary>The width of the dock right of the board, which holds the unit inspector over the combat log.</summary>
    public const float RightDockWidth = 308.0f;

    private const float InspectorWidth = 304.0f;
    private const float InspectorShare = 1.35f;
    private const int RightDockSeparation = 4;

    /// <summary>
    /// Where the right dock lies in a window of <paramref name="window"/>: right of the board, below the top bar, and
    /// above the command dock.
    /// </summary>
    public static Rect2 RightDock(Vector2 window)
    {
        float top = ArenaTop;
        return new Rect2(window.X - RightDockWidth, top, RightDockWidth, window.Y - top - CommandDockHeight - Separation);
    }

    /// <summary>Where the board lies in a window of <paramref name="window"/>: between the synergy drawer and the right dock.</summary>
    public static Rect2 Board(Vector2 window)
    {
        float left = SynergyDockWidth + Separation;
        float top = ArenaTop;
        return new Rect2(left, top, window.X - left - Separation - RightDockWidth, window.Y - top - CommandDockHeight - Separation);
    }

    /// <summary>Where the command dock lies in a window of <paramref name="window"/>: along the bottom edge.</summary>
    public static Rect2 CommandDock(Vector2 window) => new(0.0f, window.Y - CommandDockHeight, window.X, CommandDockHeight);

    // The arena starts below the accent strip and the top bar, and the gaps between them.
    private static float ArenaTop => AccentStripHeight + Separation + TopBarHeight + Separation;

    /// <summary>The right dock: <paramref name="inspector"/> over <paramref name="combatLog"/>, the inspector taking the larger share.</summary>
    public static VBoxContainer BuildRightDock(Control inspector, Control combatLog)
    {
        var dock = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(RightDockWidth, 0),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        dock.AddThemeConstantOverride("separation", RightDockSeparation);
        inspector.CustomMinimumSize = new Vector2(InspectorWidth, 0);
        inspector.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        inspector.SizeFlagsStretchRatio = InspectorShare;
        dock.AddChild(inspector);
        dock.AddChild(combatLog);
        return dock;
    }
}
