using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.CombatLog;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The inspector's place in the game: GameApp's themed full-window Control, and in it BattleScreen's right dock, a
/// column holding the inspector over the combat log, built the way BattleScreen builds both. A stand-in takes the
/// log's place, so the inspector gets the share of the column's height it gets in the game.
/// </summary>
internal sealed class InspectorDock
{
    private readonly VBoxContainer _dock;
    private readonly IContentCatalog _catalog;

    public InspectorDock(Node scene, IContentCatalog catalog)
    {
        _catalog = catalog;

        Control app = WidgetWindow.AddMain(scene);
        _dock = new VBoxContainer { Name = "RightDock", CustomMinimumSize = new Vector2(308.0f, 0.0f), SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        _dock.AddThemeConstantOverride("separation", 4);
        app.AddChild(_dock);
        _dock.Position = CombatLogDock.DockPosition;
        _dock.Size = CombatLogDock.DockSize;

        // BattleScreen adds the inspector to the dock in the tree, then binds the catalog once a battle comes.
        Inspector = NewInspector();
        _dock.AddChild(Inspector);
        Inspector.BindCatalog(catalog);
        _dock.AddChild(new Control
        {
            Name = "CombatLogStandIn",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(296.0f, 175.0f),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 1.0f,
        });
    }

    /// <summary>The inspector in the dock.</summary>
    public UnitInspectorPanel Inspector { get; private set; }

    /// <summary>A viewport point left of the dock, over the board's place, where the pointer has left the inspector.</summary>
    public Vector2 Away => _dock.GlobalPosition + new Vector2(-60.0f, 40.0f);

    /// <summary>
    /// Puts a fresh inspector in the old one's place, bound to the catalog and given <paramref name="beforeReady"/>'s
    /// calls before it joins the dock, which no game path does: BattleScreen's inspector joins the tree when built.
    /// </summary>
    public void Replace(Action<UnitInspectorPanel> beforeReady)
    {
        _dock.RemoveChild(Inspector);
        Inspector.QueueFree();
        UnitInspectorPanel fresh = NewInspector();
        fresh.BindCatalog(_catalog);
        beforeReady(fresh);
        _dock.AddChild(fresh);
        _dock.MoveChild(fresh, 0);
        Inspector = fresh;
    }

    // Built the way BattleScreen builds it.
    private static UnitInspectorPanel NewInspector() => new()
    {
        Name = "Inspector",
        CustomMinimumSize = new Vector2(304.0f, 0.0f),
        SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        SizeFlagsStretchRatio = 1.35f,
    };
}
