using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>A pulse's start, as a brass divider the commander filter keeps.</summary>
internal sealed class PulseStartedFormatter : CombatLogFormatter<PulseStartedEvent>
{
    public override LoggedEvent Format(PulseStartedEvent ev, ICombatLogNames names) => LoggedEvent.Line(
        $"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={CombatLogInk.Brass}]{CombatLogText.PulseDivider(ev.PulseNumber)}[/color][/b]",
        isCommanderFocus: true,
        CombatLogCategory.System);
}
