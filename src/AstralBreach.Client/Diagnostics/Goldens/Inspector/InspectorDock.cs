using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Scenes.UI.Battle;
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

        // BattleScreen adds the inspector to the dock in the tree, then binds the catalog once a battle comes.
        Inspector = new UnitInspectorPanel(art) { Name = "Inspector" };
        var logStandIn = new Control
        {
            Name = "CombatLogStandIn",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(296.0f, 175.0f),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 1.0f,
        };
        _dock = BattleLayout.BuildRightDock(Inspector, logStandIn);
        _dock.Name = "RightDock";
        app.AddChild(_dock);
        Rect2 place = BattleLayout.RightDock(MainRoot.WindowSize);
        _dock.Position = place.Position;
        _dock.Size = place.Size;
        Inspector.BindCatalog(catalog);
    }

    /// <summary>The inspector in the dock.</summary>
    public UnitInspectorPanel Inspector { get; }

    /// <summary>A viewport point left of the dock, over the board's place, where the pointer has left the inspector.</summary>
    public Vector2 Away => _dock.GlobalPosition + new Vector2(-60.0f, 40.0f);
}
