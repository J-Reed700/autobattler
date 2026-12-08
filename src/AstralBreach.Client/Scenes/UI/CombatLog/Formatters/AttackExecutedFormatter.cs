using AstralBreach.Client.Presentation;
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
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={CombatLogInk.BrassBright}]{CombatLogText.CritTag}[/color][/b] {CombatLogMarkup.Between(attacker, target)} [color={CombatLogInk.BrassBright}]({ev.Damage})[/color]",
            isCommanderFocus: names.IsCommander(ev.TargetId),
            CombatLogCategory.Damage);
    }
}
