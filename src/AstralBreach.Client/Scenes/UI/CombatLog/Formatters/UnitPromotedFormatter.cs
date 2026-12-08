using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>A unit's promotion, with the tier it reached.</summary>
internal sealed class UnitPromotedFormatter : CombatLogFormatter<UnitPromotedEvent>
{
    public override LoggedEvent Format(UnitPromotedEvent ev, ICombatLogNames names)
    {
        string name = names.NameOf(ev.UnitId);
        return LoggedEvent.Line(
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [color={CombatLogInk.Brass}]{CombatLogText.PromoteTag}[/color] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(name)}[/color] [color={CombatLogInk.Secondary}]→ T{ev.NewTier}[/color]",
            isCommanderFocus: false,
            CombatLogCategory.Cast);
    }
}
