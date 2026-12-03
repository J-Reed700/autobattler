using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Scenes.UI.Battle;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// BattleScreen's right dock around the log, built the same way: a column holding the log under a stand-in for the
/// unit inspector, which BattleScreen puts above the log and gives the larger share of the column's height.
/// </summary>
internal static class CombatLogDock
{
    public static VBoxContainer Around(CombatLogPanel log)
    {
        ArgumentNullException.ThrowIfNull(log);
        VBoxContainer dock = BattleLayout.BuildRightDock(new Control { Name = "InspectorStandIn", MouseFilter = Control.MouseFilterEnum.Ignore }, log);
        dock.Name = "RightDock";
        return dock;
    }
}
