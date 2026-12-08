using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>A heal applied to a unit, showing both healer and target when distinct.</summary>
internal sealed class HealAppliedFormatter : CombatLogFormatter<HealAppliedEvent>
{
    public override LoggedEvent Format(HealAppliedEvent ev, ICombatLogNames names)
    {
        if (ev.Amount <= 0)
        {
            return LoggedEvent.Nothing;
        }

        string subject = CombatLogMarkup.Subject(names, ev.SourceId, ev.TargetId);
        return LoggedEvent.Line(
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={CombatLogInk.Heal}]{CombatLogText.HealTag}[/color][/b] {subject}: [b][color={CombatLogInk.Heal}]+{ev.Amount} HP[/color][/b]",
            isCommanderFocus: names.IsCommander(ev.TargetId),
            CombatLogCategory.Heal);
    }
}
