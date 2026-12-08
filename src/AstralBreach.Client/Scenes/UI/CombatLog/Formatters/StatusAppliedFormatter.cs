using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>A status that froze its target, as a stasis line. Other statuses show nothing.</summary>
internal sealed class StatusAppliedFormatter : CombatLogFormatter<StatusAppliedEvent>
{
    public override LoggedEvent Format(StatusAppliedEvent ev, ICombatLogNames names)
    {
        if (!ev.TriggeredFreeze)
        {
            return LoggedEvent.Nothing;
        }

        string victim = names.NameOf(ev.TargetId);
        return LoggedEvent.Line(
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [color={CombatLogInk.Shield}]{CombatLogText.StasisTag}[/color] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(victim)}[/color] [color={CombatLogInk.Shield}]frozen[/color]",
            isCommanderFocus: false,
            CombatLogCategory.Damage);
    }
}
