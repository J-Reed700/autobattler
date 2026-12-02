using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The arena's left trait synergy drawer: a row per synergy the player's side builds toward, a hint while it has none,
/// and the enemy's synergies in a section of their own.
/// </summary>
internal sealed class SynergyDock
{
    private readonly VBoxContainer _list;
    private readonly BattleScreenState _state;

    /// <summary>Builds the drawer at the end of <paramref name="arena"/>.</summary>
    public SynergyDock(HBoxContainer arena, BattleScreenState state)
    {
        _state = state;
        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(172, 0),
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

        _list = AddList(dock);
    }

    /// <summary>Shows the synergies of both sides of <paramref name="battlefield"/>.</summary>
    public void Show(BattlefieldSnapshot battlefield) => EnemySynergyDrawer.Rebuild(battlefield, _list, ShowTraits);

    // Rebuilds the list with a row per synergy in traits, or the hint when there is none.
    private void ShowTraits(IReadOnlyList<TraitSynergySnapshot>? traits)
    {
        NodeChildren.Clear(_list);
        if (traits is null || traits.Count == 0)
        {
            var hint = new Label
            {
                Text = "Deploy allies to activate 2/4 trait synergies.",
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleBodyLabel(hint, 11, AstralPalette.TextDim);
            _list.AddChild(hint);
            return;
        }

        foreach (TraitSynergySnapshot trait in traits)
        {
            TraitRow.AddTo(_list, TraitRowLook.For(trait), _state);
        }
    }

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
