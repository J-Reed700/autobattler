using AstralBreach.Client.Presentation;
using System.Globalization;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>A boss phase shift, noting the phase title, any surged reinforcement wave, and any squad focus order.</summary>
internal sealed class BossPhaseShiftedFormatter : CombatLogFormatter<BossPhaseShiftedEvent>
{
    public override LoggedEvent Format(BossPhaseShiftedEvent ev, ICombatLogNames names)
    {
        string boss = names.NameOf(ev.BossId);
        string surge = ev.SurgedWaveCount > 0
            ? string.Create(CultureInfo.InvariantCulture, $" [color={CombatLogInk.Dim}]· +{ev.SurgedWaveCount} wave[/color]")
            : string.Empty;
        string order = ev.OrderedTargetId is { } targetId
            ? $" [color={CombatLogInk.Dim}]· Focus {CombatLogMarkup.Escape(names.NameOf(targetId))}[/color]"
            : string.Empty;
        string phaseTag = CombatLogText.PhaseTag(ev.PhaseNumber);
        return LoggedEvent.Line(
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={CombatLogInk.Damage}]{phaseTag}[/color][/b] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(boss)}[/color] [color={CombatLogInk.Dim}]·[/color] [color={CombatLogInk.Secondary}]{CombatLogMarkup.Escape(ev.PhaseName)}[/color]{surge}{order}",
            isCommanderFocus: false,
            CombatLogCategory.Cast);
    }
}
