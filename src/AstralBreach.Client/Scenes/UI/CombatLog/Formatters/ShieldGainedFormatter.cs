using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>A shield granted to a unit, showing both source and target when distinct.</summary>
internal sealed class ShieldGainedFormatter : CombatLogFormatter<ShieldGainedEvent>
{
    public override LoggedEvent Format(ShieldGainedEvent ev, ICombatLogNames names)
    {
        if (ev.Amount <= 0)
        {
            return LoggedEvent.Nothing;
        }

        string subject = CombatLogMarkup.Subject(names, ev.SourceId, ev.TargetId);
        return LoggedEvent.Line(
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={CombatLogInk.Shield}]{CombatLogText.ShieldTag}[/color][/b] {subject}: [b][color={CombatLogInk.Shield}]+{ev.Amount} {CombatLogText.ShieldTag}[/color][/b]",
            isCommanderFocus: names.IsCommander(ev.TargetId),
            CombatLogCategory.Heal);
    }
}
