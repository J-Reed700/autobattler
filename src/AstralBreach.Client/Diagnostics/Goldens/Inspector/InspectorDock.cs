using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.CombatLog;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Presentation;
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

    public InspectorDock(ArtLibrary art, Node scene, IContentCatalog catalog)
    {
        Control app = WidgetWindow.AddMain(scene);
        _dock = new VBoxContainer { Name = "RightDock", CustomMinimumSize = new Vector2(308.0f, 0.0f), SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        _dock.AddThemeConstantOverride("separation", 4);
        app.AddChild(_dock);
        _dock.Position = CombatLogDock.DockPosition;
        _dock.Size = CombatLogDock.DockSize;

        // BattleScreen adds the inspector to the dock in the tree, then binds the catalog once a battle comes.
        Inspector = NewInspector(art);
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
    public UnitInspectorPanel Inspector { get; }

    /// <summary>A viewport point left of the dock, over the board's place, where the pointer has left the inspector.</summary>
    public Vector2 Away => _dock.GlobalPosition + new Vector2(-60.0f, 40.0f);

    // Built the way BattleScreen builds it.
    private static UnitInspectorPanel NewInspector(ArtLibrary art) => new(art)
    {
        Name = "Inspector",
        CustomMinimumSize = new Vector2(304.0f, 0.0f),
        SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        SizeFlagsStretchRatio = 1.35f,
    };
}
