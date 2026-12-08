using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>
/// A unit arriving: the player's deploys and the enemy's breaches, by the name its definition gives it, which the log
/// then knows the unit by. An enemy arriving after the battle's first tick is one the commander filter keeps.
/// </summary>
internal sealed class UnitDeployedFormatter : CombatLogFormatter<UnitDeployedEvent>
{
    public override LoggedEvent Format(UnitDeployedEvent ev, ICombatLogNames names)
    {
        string unitName = names.UnitDefinitionName(ev.UnitDefId);
        var sighting = new UnitSighting(ev.UnitId, unitName, ev.Faction);
        string actor = $"[color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(unitName)}[/color]";
        if (ev.Faction == Faction.Enemy && ev.Tick > 0)
        {
            return LoggedEvent.Line($"{CombatLogMarkup.TimeTag(ev.Tick)} [color={CombatLogInk.Damage}]{CombatLogText.BreachTag}[/color] {actor}", isCommanderFocus: true, CombatLogCategory.System) with
            {
                Sighting = sighting,
            };
        }

        string tagColor = ev.Faction == Faction.Player ? CombatLogInk.Ally : CombatLogInk.Damage;
        string verb = ev.Faction == Faction.Player ? CombatLogText.DeployTag : CombatLogText.BreachTag;
        return LoggedEvent.Line($"{CombatLogMarkup.TimeTag(ev.Tick)} [color={tagColor}]{verb}[/color] {actor}", isCommanderFocus: false, CombatLogCategory.System) with
        {
            Sighting = sighting,
        };
    }
}
