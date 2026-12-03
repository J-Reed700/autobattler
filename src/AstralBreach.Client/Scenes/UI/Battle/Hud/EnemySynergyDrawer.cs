using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The enemy's synergies, in a section of their own at the foot of the synergy drawer with a list and a tracker of its
/// own. The section is hidden while no enemy unit has a trait.
/// </summary>
internal sealed class EnemySynergyDrawer
{
    private readonly VBoxContainer _section;
    private readonly SynergyList _synergies;

    /// <summary>Builds the section, hidden, at the end of <paramref name="dock"/>.</summary>
    public EnemySynergyDrawer(VBoxContainer dock, BattleScreenState state)
    {
        _section = new VBoxContainer { Name = "EnemySynergies", Visible = false };
        _section.AddThemeConstantOverride("separation", 5);
        var header = new Label { Text = "ENEMY SYNERGIES" };
        AstralUiKit.StyleEyebrowLabel(header, AstralPalette.EnemyAccent, fontSize: 10);
        _section.AddChild(header);
        _section.AddChild(new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            MouseFilter = Control.MouseFilterEnum.Ignore
        });
        var list = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _section.AddChild(list);
        dock.AddChild(_section);
        _synergies = new SynergyList(list, state);
    }

    /// <summary>Shows the synergies of <paramref name="battlefield"/>'s enemy units, or hides the section when they have none.</summary>
    public void Show(BattlefieldSnapshot battlefield)
    {
        _section.Visible = battlefield.EnemyActiveTraits.Count > 0;
        if (_section.Visible)
        {
            _synergies.Show(battlefield.EnemyActiveTraits);
            return;
        }

        _synergies.Clear();
    }
}
