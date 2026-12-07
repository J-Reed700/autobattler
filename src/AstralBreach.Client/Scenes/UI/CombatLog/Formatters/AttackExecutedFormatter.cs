using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>
/// A critical hit, with its damage; the commander filter keeps one that lands on a commander. Other attacks show
/// nothing.
/// </summary>
internal sealed class AttackExecutedFormatter : CombatLogFormatter<AttackExecutedEvent>
{
    public override LoggedEvent Format(AttackExecutedEvent ev, ICombatLogNames names)
    {
        if (!ev.IsCritical)
        {
            return LoggedEvent.Nothing;
        }

        string attacker = names.NameOf(ev.AttackerId);
        string target = names.NameOf(ev.TargetId);
        return LoggedEvent.Line(
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={CombatLogInk.BrassBright}]CRIT[/color][/b] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(attacker)}[/color] [color={CombatLogInk.Dim}]→[/color] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(target)}[/color] [color={CombatLogInk.BrassBright}]({ev.Damage})[/color]",
            isCommanderFocus: names.IsCommander(ev.TargetId),
            CombatLogCategory.Damage);
    }
}
