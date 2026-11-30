using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// The synergy drawer's two lists: the player's, and under it the enemy's, drawn with the same rows by the screen's
/// own tracker. The tracker draws into the player's list only, so the enemy's rows are drawn there first and then
/// moved into the enemy's list, before the tracker draws the player's. The enemy's list is placed at the foot of the
/// drawer the first time the lists are rebuilt, and hidden while no enemy unit has a trait.
/// </summary>
public static class EnemySynergyDrawer
{
    private const string SectionName = "EnemySynergies";

    /// <summary>Rebuilds both lists with <paramref name="rebuild"/>, the tracker that draws into <paramref name="playerList"/>.</summary>
    public static void Rebuild(
        BattlefieldSnapshot battlefield,
        VBoxContainer playerList,
        Action<IReadOnlyList<TraitSynergySnapshot>?> rebuild)
    {
        ArgumentNullException.ThrowIfNull(battlefield);
        ArgumentNullException.ThrowIfNull(rebuild);
        VBoxContainer section = SectionBeside(playerList);
        VBoxContainer enemyList = section.GetChild<VBoxContainer>(section.GetChildCount() - 1);
        NodeChildren.Clear(enemyList);
        section.Visible = battlefield.EnemyActiveTraits.Count > 0;
        if (section.Visible)
        {
            rebuild(battlefield.EnemyActiveTraits);
            foreach (Node row in playerList.GetChildren())
            {
                playerList.RemoveChild(row);
                enemyList.AddChild(row);
            }
        }

        rebuild(battlefield.ActiveTraits);
    }

    /// <exception cref="InvalidOperationException">The player's list is not inside the drawer's column.</exception>
    private static VBoxContainer SectionBeside(VBoxContainer playerList)
    {
        Node drawer = playerList.GetParent()?.GetParent() as VBoxContainer
            ?? throw new InvalidOperationException("The player's synergy list is not inside the synergy drawer's column.");
        if (drawer.GetNodeOrNull<VBoxContainer>(SectionName) is VBoxContainer section)
        {
            return section;
        }

        section = new VBoxContainer { Name = SectionName, Visible = false };
        section.AddThemeConstantOverride("separation", 5);
        var header = new Label { Text = "ENEMY SYNERGIES" };
        AstralUiKit.StyleEyebrowLabel(header, AstralPalette.EnemyAccent, fontSize: 10);
        section.AddChild(header);
        section.AddChild(new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            MouseFilter = Control.MouseFilterEnum.Ignore
        });
        section.AddChild(new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill });
        drawer.AddChild(section);
        return section;
    }
}
