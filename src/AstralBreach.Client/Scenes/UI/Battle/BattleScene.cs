using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI.Battle.Callouts;
using AstralBreach.Client.Scenes.UI.Battle.Commands;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>
/// The battle screen's views, built top to bottom: the top telemetry bar; the arena of the synergy drawer, the board
/// and the dock of the unit inspector over the combat log; the command dock; then, over everything, the commander's
/// barks, the moment callout and the reward modal.
/// </summary>
internal sealed class BattleScene
{
    /// <summary>Builds the views into <paramref name="screen"/>.</summary>
    /// <param name="art">The art the views draw.</param>
    /// <param name="screen">The battle screen, which fills its parent.</param>
    /// <param name="state">What the screen keeps; the views that play a click take its sounds.</param>
    /// <param name="combatLog">The combat log, which the screen made before it was built.</param>
    /// <param name="newBoard">Builds the board.</param>
    public BattleScene(ArtLibrary art, Control screen, BattleScreenState state, CombatLogPanel combatLog, Func<HexBoard3DView> newBoard)
    {
        screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        var root = new VBoxContainer();
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddThemeConstantOverride("separation", 0);
        screen.AddChild(root);

        TopBar = new TopBar(art, root, state);
        (Synergies, Board, Inspector) = AddArena(art, root, state, combatLog, newBoard);
        CombatLog = combatLog;
        Commands = new CommandDock(art, root);

        Barks = new CommanderBarkOverlay(art);
        screen.AddChild(Barks);
        Callout = new MomentCallout(screen);
        Reward = new RewardModal(screen);
    }

    public TopBar TopBar { get; }

    public SynergyDock Synergies { get; }

    public HexBoard3DView Board { get; }

    public UnitInspectorPanel Inspector { get; }

    public CombatLogPanel CombatLog { get; }

    public CommandDock Commands { get; }

    public CommanderBarkOverlay Barks { get; }

    public MomentCallout Callout { get; }

    public RewardModal Reward { get; }

    private static (SynergyDock Synergies, HexBoard3DView Board, UnitInspectorPanel Inspector) AddArena(
        ArtLibrary art,
        VBoxContainer root,
        BattleScreenState state,
        CombatLogPanel combatLog,
        Func<HexBoard3DView> newBoard)
    {
        var arena = new HBoxContainer
        {
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        arena.AddThemeConstantOverride("separation", 0);
        root.AddChild(arena);

        var synergies = new SynergyDock(arena, state);

        HexBoard3DView board = newBoard();
        board.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        board.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        arena.AddChild(board);

        var dock = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(308, 0),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        dock.AddThemeConstantOverride("separation", 4);
        arena.AddChild(dock);

        var inspector = new UnitInspectorPanel(art)
        {
            CustomMinimumSize = new Vector2(304, 0),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 1.35f
        };
        dock.AddChild(inspector);
        dock.AddChild(combatLog);
        return (synergies, board, inspector);
    }
}
