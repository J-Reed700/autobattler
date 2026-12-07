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

        string target = names.NameOf(ev.TargetId);
        string subject = ev.SourceId is { } sourceId && sourceId != ev.TargetId
            ? $"[color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(names.NameOf(sourceId))}[/color] [color={CombatLogInk.Dim}]→[/color] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(target)}[/color]"
            : $"[color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(target)}[/color]";
        return LoggedEvent.Line(
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={CombatLogInk.Shield}]SHD[/color][/b] {subject}: [b][color={CombatLogInk.Shield}]+{ev.Amount} SHD[/color][/b]",
            isCommanderFocus: names.IsCommander(ev.TargetId),
            CombatLogCategory.Heal);
    }
}
