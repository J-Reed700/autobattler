using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The arena's left trait synergy drawer: a row per synergy the player's side builds toward, a hint while it has none,
/// and the enemy's synergies in a section of their own.
/// </summary>
internal sealed class SynergyDock
{
    private readonly SynergyList _player;
    private readonly EnemySynergyDrawer _enemy;

    /// <summary>Builds the drawer at the end of <paramref name="arena"/>.</summary>
    public SynergyDock(HBoxContainer arena, BattleScreenState state)
    {
        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(BattleLayout.SynergyDockWidth, 0),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(BattleScreenPalette.SynergyDock, AstralPalette.Hairline, cornerRadius: 0, borderWidth: 1, shadowSize: 8));
        arena.AddChild(panel);

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 10);
        margin.AddThemeConstantOverride("margin_right", 10);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        panel.AddChild(margin);

        var dock = new VBoxContainer();
        dock.AddThemeConstantOverride("separation", 8);
        margin.AddChild(dock);

        var header = new Label { Text = "SYNERGIES" };
        AstralUiKit.StyleEyebrowLabel(header, AstralPalette.TextDim, fontSize: 10);
        dock.AddChild(header);
        dock.AddChild(new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            MouseFilter = Control.MouseFilterEnum.Ignore
        });

        _player = new SynergyList(AddList(dock), state);
        _enemy = new EnemySynergyDrawer(dock, state);
    }

    /// <summary>Shows the synergies of both sides of <paramref name="battlefield"/>.</summary>
    public void Show(BattlefieldSnapshot battlefield)
    {
        _player.Show(battlefield.ActiveTraits);
        _enemy.Show(battlefield);
    }

    /// <summary>Clears both synergy lists back to the empty hint state.</summary>
    public void Clear() => Show(new BattlefieldSnapshot([], [], [], new Dictionary<UnitId, UnitCombatSnapshot>()));

    private static VBoxContainer AddList(VBoxContainer dock)
    {
        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        dock.AddChild(scroll);

        var list = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        list.AddThemeConstantOverride("separation", 5);
        scroll.AddChild(list);
        return list;
    }
}
