using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>
/// A death, which the commander filter always keeps. A commander's is the fatal blow: the recent commander events
/// remember it, and it claims the killing blow over any earlier claim. A death with no killer is a damage-over-time
/// one.
/// </summary>
internal sealed class UnitDiedFormatter : CombatLogFormatter<UnitDiedEvent>
{
    public override LoggedEvent Format(UnitDiedEvent ev, ICombatLogNames names)
    {
        string victim = names.NameOf(ev.UnitId);
        string killer = ev.KillerId.HasValue ? names.NameOf(ev.KillerId.Value) : "DoT";
        string timeTag = CombatLogMarkup.TimeTag(ev.Tick);
        if (names.IsCommander(ev.UnitId))
        {
            string summary = $"{CombatLogMarkup.Stamp(ev.Tick)} FATAL BLOW: {victim} was slain by {killer}!";
            var entry = new CombatLogEntry(
                $"{timeTag} [b][color={CombatLogInk.Damage}]{CombatLogText.FatalTag}[/color][/b] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(victim)}[/color] [color={CombatLogInk.Damage}]slain by[/color] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(killer)}[/color]",
                IsCommanderFocus: true,
                CombatLogCategory.Damage);
            return new LoggedEvent(entry, summary, new KillingBlow(summary, ReplacesEarlier: true), Sighting: null);
        }

        string killColor = ev.Faction == Faction.Player ? CombatLogInk.Damage : CombatLogInk.KillEnemy;
        return LoggedEvent.Line(
            $"{timeTag} [b][color={killColor}]{CombatLogText.KillTag}[/color][/b] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(victim)}[/color] [color={CombatLogInk.Dim}]by[/color] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(killer)}[/color]",
            isCommanderFocus: true,
            CombatLogCategory.Damage);
    }
}
