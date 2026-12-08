using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>
/// The commander losing HP, with what is left, which the recent commander events remember. The loss that leaves the
/// commander with none claims the killing blow, unless something claimed it first.
/// </summary>
internal sealed class CommanderDamagedFormatter : CombatLogFormatter<CommanderDamagedEvent>
{
    public override LoggedEvent Format(CommanderDamagedEvent ev, ICombatLogNames names)
    {
        string commanderName = names.NameOf(ev.CommanderId);
        string summary = $"{CombatLogMarkup.Stamp(ev.Tick)} {commanderName} took {ev.HpDamage} HP damage (Remaining HP: {ev.RemainingHp})";
        var entry = new CombatLogEntry(
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={CombatLogInk.Damage}]{CombatLogText.CommanderTag} -{ev.HpDamage} HP[/color][/b] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(commanderName)}[/color] [color={CombatLogInk.Secondary}]({ev.RemainingHp} left)[/color]",
            IsCommanderFocus: true,
            CombatLogCategory.Damage);
        KillingBlow? killingBlow = ev.RemainingHp <= 0 ? new KillingBlow(summary, ReplacesEarlier: false) : null;
        return new LoggedEvent(entry, summary, killingBlow, Sighting: null);
    }
}
